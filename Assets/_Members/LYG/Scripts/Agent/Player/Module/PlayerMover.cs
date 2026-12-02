using System;
using System.Collections;
using _Members.All._Agent;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Module;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        public class PlayerMover : AbstractMover, IJump, IDash, IAfterInitModule
        {
                [SerializeField] private AnimationCurve gravityCurve = new();
                [SerializeField] private AnimationCurve dashCurve = new();

                [Header("ForceSetting")] 
                [SerializeField] private float kbDuration;
                [SerializeField] private AnimationCurve kbCurve = new();
                private bool _canDash;
                private bool _canResetJump;
                private float _currentDashSpeed;

                public float DashCooldownRemaining { get; private set; }
                private Vector2 _dashDir;
                private float _dashDuration;
                private float _gravityTime;
                private bool _isKb;

                private float _kbForce;
                private float _kbTime;

                private int _leftJumpCount;
                private float _originGravityScale;

                public bool InvincibleTimeLeft { get; set; }

                private IRenderer Renderer { get; set; }
                private IEffectModule Effect { get; set; }
                private PlayerEffectModule _playerEffects; 

                [Header("Dash Settings")]
                [Min(0)] [field: SerializeField] public float DashSpeed { get; private set; }
                [Min(0)] [field: SerializeField] public float DashCooldown { get; private set; }
                [Min(0)] [field: SerializeField] public float DashDuration { get; private set; }

                public Action OnDashEnd { get; set; }

                public bool CanDash
                {
                        get => DashCooldownRemaining <= 0f && !IsDashing && _canDash;
                        private set => _canDash = value;
                }

                public bool IsDashing { get; private set; }

                [Header("Jump Settings")] 
                [Min(0)] [field: SerializeField] public float JumpStrength { get; private set; }
                [Min(0)] [field: SerializeField] public int MaxJumpCount { get; private set; }

                private void Update()
                {
                        Renderer.SetParam("MoveY", Rigidbody.linearVelocityY);
                        _kbTime = Mathf.Min(_kbTime + Time.deltaTime, kbDuration);
                        DashCooldown = PlayerManager.GetStat(StatType.DashCooldown);
                        DashCooldownRemaining = DashCooldown > 0f
                                ? Mathf.MoveTowards(DashCooldownRemaining, 0f, Time.deltaTime / DashCooldown)
                                : 0f;

                        SetDashSpeed();
                        SetGravity();

                        DashSpeed = PlayerManager.GetStat(StatType.DashStrength);
                        JumpStrength = PlayerManager.GetStat(StatType.JumpStrength);
                        Speed = PlayerManager.GetStat(StatType.Speed);
                        
                        if (_isKb)
                        {
                                Rigidbody.linearVelocityX = kbCurve.Evaluate(_kbTime) * _kbForce;
                                if (_kbTime >= kbDuration) _isKb = false;
                        }
                }


                public void AfterInit()
                {
                        _originGravityScale = Rigidbody.gravityScale;
                        Renderer = Owner.GetModule<IRenderer>();
                        Effect = Owner.GetModule<IEffectModule>();
                        _playerEffects = Owner.GetModule<PlayerEffectModule>();
                }

                #region Move

                protected override IEnumerator AddForceCoroutine(Vector2 forceDIr, float power, float cantMoveTime)
                {
                        _kbTime = 0f;
                        _kbForce = power;
                        _isKb = true;

                        CanMove = false;

                        yield return new WaitForSeconds(cantMoveTime);

                        CanMove = true;
                }

                public override void Move()
                {
                        if ((_isKb && Mathf.Approximately(MoveDir.x, 0f)) || !CanMove || IsDashing ||
                            (!Mathf.Approximately(Rigidbody.linearVelocityY, 0f)) ||   (Mathf.Approximately(Rigidbody.linearVelocityX, 0f)))
                        {
                                Effect.EndEffect(PlayerEffectType.Walk);
                        }
                        
                        if (_isKb && Mathf.Approximately(MoveDir.x, 0f))
                                return;

                        if (!CanMove || IsDashing) return;

                        if (Mathf.Approximately(MoveDir.x, 0f))
                        {
                                Rigidbody.linearVelocityX = 0f;
                                return;
                        }
                        Effect.Execute(PlayerEffectType.Walk);  

                        Rigidbody.linearVelocityX = Speed * MoveDir.x;
                }

                #endregion

                #region Jump

                public void Jump()
                {
                        if (_leftJumpCount <= 0) return;

                        _leftJumpCount--;
                        Rigidbody.linearVelocityY = 0;
                        Rigidbody.AddForce(Vector2.up * JumpStrength, ForceMode2D.Impulse);
                }

                private void SetGravity()
                {
                        if (Rigidbody.linearVelocityY < -0.0001f)
                        {
                                _gravityTime += Time.deltaTime;
                                Rigidbody.gravityScale = gravityCurve.Evaluate(_gravityTime);
                        }
                        else
                        {
                                _gravityTime = 0f;
                                Rigidbody.gravityScale = _originGravityScale;
                        }
                }

                public void SetMaxJumpCount(int value)
                {
                        MaxJumpCount = value;
                }

                public void SetCanJump(bool canReset)
                {
                        if (canReset)
                                _canResetJump = true;
                }

                public void TryResetJumpCount(bool canReset)
                {
                        if (!canReset || !_canResetJump) return;

                        _leftJumpCount = MaxJumpCount;
                        _canResetJump = false;
                }

                #endregion

                #region Dash

                public void Dash(Vector2 dashDir)
                {
                        if (!CanDash || DashDuration <= 0f) return;

                        StartCoroutine(DashCoroutine(dashDir));
                }

                private float GetSpeed(AnimationCurve curve, float time, float speed)
                {
                        var nSpeed = curve.Evaluate(time);
                        return nSpeed * speed;
                }

                private IEnumerator DashCoroutine(Vector2 dashDir)
                {
                        var gravityScale = Rigidbody.gravityScale;
                        Rigidbody.gravityScale = 0f;

                        _dashDir = dashDir;
                        _dashDir.x = Mathf.Abs(dashDir.x) > 0.0001f
                                ? Mathf.Sign(dashDir.x)
                                : (Renderer.Dir < 0 ? -1f : 1f);

                        DashCooldownRemaining = DashCooldown > 0f ? 1f : 0f;
                        _dashDuration = DashDuration;
                        IsDashing = true;

                        _currentDashSpeed = GetSpeed(dashCurve, 0f, DashSpeed);
                        Rigidbody.linearVelocityX = _dashDir.x * _currentDashSpeed;

                        yield return new WaitForSeconds(DashDuration);

                        _dashDuration = 0f;
                        _currentDashSpeed = 0f;

                        Rigidbody.gravityScale = gravityScale;
                        IsDashing = false;

                        OnDashEnd?.Invoke();
                }

                private void SetDashSpeed()
                {
                        if (IsDashing)
                        {
                                _dashDuration = Mathf.Max(_dashDuration - Time.deltaTime, 0f);

                                var nTime = Mathf.Clamp01(1f - _dashDuration / DashDuration);

                                _currentDashSpeed = GetSpeed(dashCurve, nTime, DashSpeed);
                                Rigidbody.linearVelocityX = _dashDir.x * _currentDashSpeed;

                                Rigidbody.linearVelocityY = 0f;
                        }

                }

                public void SetCanDash(bool canDash)
                {
                        CanDash = canDash;
                }

                #endregion
        }
}