using System;
using System.Collections;
using _Members.All._Agent;
using _Members.All._Interface;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerMover: AbstractMover, IJump, IDash, IAfterInitModule
        {
                [Header("Jump Settings")]
                [Min(0)] [field:SerializeField] public float JumpStrength { get; private set; }
                [Min(0)] [field:SerializeField] public int MaxJumpCount { get; private set; }
                [SerializeField] private AnimationCurve gravityCurve = new();
                private bool _canResetJump;
                
                [Header("Dash Settings")]
                [Min(0)] [field:SerializeField] public float DashSpeed { get; private set; }
                [Min(0)] [field:SerializeField] public float DashCooldown { get; private set; }
                [Min(0)] [field:SerializeField] public float DashDuration { get; private set; }
                [SerializeField]private AnimationCurve dashCurve = new();    
                
                [Header("ForceSetting")]
                [SerializeField]private float kbDuration;    
                [SerializeField]private AnimationCurve kbCurve = new();

                public bool  InvincibleTimeLeft { get; set; }
                
                private int _leftJumpCount;
                private float _originGravityScale;
                private float _gravityTime;
                
                private float _dashCooldown;
                private float _dashDuration;
                private bool _canDash;
                private Vector2 _dashDir;
                private float _currentDashSpeed;

                private float _kbForce;
                private float _kbTime;
                private bool _isKb;
                
                public Action OnDashEnd { get; set; }
                public bool CanDash
                {
                       get => _dashCooldown <= 0f && !IsDashing && _canDash;
                       private set => _canDash = value;
                }
                public bool IsDashing { get; private set; }

                private IRenderer Renderer { get; set; }
                

                public void AfterInit()
                {
                        _originGravityScale = Rigidbody.gravityScale;
                        Renderer = Owner.GetModule<IRenderer>();
                }

                private void Update()
                {
                        _kbTime = Mathf.Min(_kbTime + Time.deltaTime, kbDuration);
                                
                        SetDashSpeed();
                        SetGravity();
                        
                        DashCooldown = PlayerStatManager.GetStat(StatType.DashCooldown);
                        DashSpeed = PlayerStatManager.GetStat(StatType.DashStrength);
                        JumpStrength = PlayerStatManager.GetStat(StatType.JumpStrength);
                        Speed = PlayerStatManager.GetStat(StatType.Speed);
                        Renderer.SetParam("MoveY", Rigidbody.linearVelocityY);

                        
                        Debug.Log($"{DashCooldown}, {DashSpeed}, {JumpStrength}, {Speed}");
                        
                        if (_isKb)
                        {
                                Rigidbody.linearVelocityX = kbCurve.Evaluate(_kbTime) * _kbForce;
                                if (_kbTime >= kbDuration)
                                {
                                        _isKb = false;
                                }
                        }
                        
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
                        if (_isKb && Mathf.Approximately(MoveDir.x, 0f))
                                return;
                        
                        if (!CanMove || IsDashing) return;
                        
                        if (Mathf.Approximately(MoveDir.x, 0f))
                        {
                                Rigidbody.linearVelocityX = 0f;
                                return;
                        }

                        Renderer.SetParam("MoveX", Rigidbody.linearVelocityX);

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
                        if(!canReset || !_canResetJump) return;

                        _leftJumpCount = MaxJumpCount;
                }
                
                #endregion
                
                #region Dash

                public void Dash(Vector2 dashDir)
                {
                        if (!CanDash || DashDuration <= 0f)
                        {
                                return;
                        }

                        StartCoroutine(DashCoroutine(dashDir));
                }

                private float GetSpeed(AnimationCurve curve, float time, float speed)
                {
                        float nSpeed = curve.Evaluate(time);
                        return nSpeed  * speed;
                }
                
                private IEnumerator DashCoroutine(Vector2 dashDir)
                {
                        float gravityScale = Rigidbody.gravityScale;
                        Rigidbody.gravityScale = 0f;

                        _dashDir = dashDir;

                        _dashCooldown = DashCooldown;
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

                                float nTime = Mathf.Clamp01(1f - _dashDuration / DashDuration);

                                _currentDashSpeed = GetSpeed(dashCurve, nTime, DashSpeed);
                                Rigidbody.linearVelocityX = _dashDir.x * _currentDashSpeed;
                                
                                Rigidbody.linearVelocityY = 0f;
                        }
                        else
                        {
                                _dashCooldown = Mathf.Max(_dashCooldown - Time.deltaTime, 0f);
                        }
                }

                public void SetCanDash(bool canDash)
                {
                        CanDash = canDash;
                }
                
                #endregion
        }
}