using System;
using System.Collections;
using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Module;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        public class PlayerAttackModule : MonoModule
        {
                [SerializeField] private Vector2 attackSize;
                [SerializeField] private Vector2 attackOffset;
                [SerializeField] private float attackDelay;
                [SerializeField] private float attackTime;
                [SerializeField] private float attackCooldown;
                [SerializeField] private float attackNumResetTime;
                [SerializeField] private LayerMask whatIsTarget;
                private bool _canAttack;
                private Coroutine _co;
                private PlayerEffectModule _effects;
                private float _cooldown;
                private float _attackNumResetTime;

                private int _curAttackNum;

                private bool _isAttack;

                public bool IsEnd { get; set; }

                public IRenderer Renderer { get; set; }

                private void Update()
                {
                        _cooldown = Mathf.Max(_cooldown - Time.deltaTime, 0f);
                        _attackNumResetTime = Mathf.Max(_attackNumResetTime - Time.deltaTime, 0f);
                        if (_attackNumResetTime <= 0f)
                        {
                                _curAttackNum = 0;
                        }
                        if (_canAttack)
                        {
                                int direction = Renderer?.Dir ?? 1;
                                Vector2 hitboxCenter = (Vector2)transform.position + new Vector2(attackOffset.x * direction, attackOffset.y);
                                var targets = Physics2D.OverlapBoxAll(hitboxCenter, attackSize, 0, whatIsTarget);
                                if (targets is { Length: > 0 })
                                {
                                        var damageData = new DamageData(Owner.gameObject, Mathf.RoundToInt(PlayerManager.GetStat(StatType.Damage)));
                                        foreach (var target in targets)
                                        {
                                                if (!target.TryGetComponent(out IDamageable damage))
                                                        continue;

                                                damage.ApplyDamage(damageData);
                                        }
                                        _canAttack = false;
                                }
                        }
                }

                private void OnDrawGizmosSelected()
                {
                        Gizmos.color = Color.red;
                        Gizmos.DrawWireCube((Vector2)transform.position + new Vector2(attackOffset.x * (Renderer?.Dir ?? 1), attackOffset.y), attackSize);
                }

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        Renderer = Owner.GetModule<IRenderer>();
                        _effects = Owner.GetModule<PlayerEffectModule>();
                }

                public bool CanAttack()
                {
                        if (_isAttack)
                                return false;

                        if (_cooldown > 0f)
                        {
                                // IsEnd = true;
                                return false;
                        }

                        return true;
                }

                public void Attack()
                {
                        if (_isAttack)
                                return;

                        if (_cooldown > 0f)
                        {
                               // IsEnd = true;
                                return;
                        }

                        StopAttack();
                        _co = StartCoroutine(AttackCoroutine());
                }

                private IEnumerator AttackCoroutine()
                {
                        Renderer.SetParam("AttackNum", _curAttackNum + 1); 
                        _attackNumResetTime = attackNumResetTime;
                        IsEnd = false;
                        _isAttack = true;
                        yield return new WaitForSeconds(attackDelay);
                        _canAttack = true;
                        yield return new WaitForSeconds(attackTime);
                        if(_curAttackNum + 1 == 2)
                        {
                                _cooldown = attackCooldown;
                        }
                        _curAttackNum = ((_curAttackNum + 1) % 2);
                        _canAttack = false;
                        _isAttack = false;
                        IsEnd = true;
                }

                private IEnumerator WeaknessSlashCoroutine()
                {
                        Owner.GetModule<IEffectModule>().Execute(PlayerEffectType.WeaknessSlash);
                        yield return new WaitForSeconds(1f);
                }

                public void StopAttack()
                {
                        if (_co != null)
                                StopCoroutine(_co);
                        _canAttack = false;
                        _isAttack = false;
                        IsEnd = true;
                }
        }
}