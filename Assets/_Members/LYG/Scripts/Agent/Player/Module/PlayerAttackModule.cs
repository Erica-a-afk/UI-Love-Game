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
                                var targets = Physics2D.OverlapBoxAll((Vector2)transform.position + new Vector2(attackOffset.x * (Renderer?.Dir ?? 1), attackOffset.y), attackSize, 0, whatIsTarget);
                                if (targets != null)
                                {
                                        foreach (var target in targets)
                                                if (target.TryGetComponent(out IDamageable damage))
                                                        damage.ApplyDamage(new DamageData(Owner.gameObject, Mathf.RoundToInt(PlayerStatManager.GetStat(StatType.Damage))));
                                        _canAttack = false;
                                }
                        }
                }

                private void OnDrawGizmosSelected()
                {
                        Gizmos.color = Color.red;
                        Gizmos.DrawWireCube((Vector2)transform.position + attackOffset * (Renderer?.Dir ?? 1), attackSize);
                }

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        Renderer = Owner.GetModule<IRenderer>();
                }

                public void Attack()
                {
                        if (_isAttack)
                                return;

                        if (_cooldown > 0f)
                        {
                                IsEnd = true;
                                return;
                        }

                        StopAttack();
                        _co = StartCoroutine(AttackCoroutine());
                }

                private IEnumerator AttackCoroutine()
                {
                        Renderer.SetParam("AttackNum", _curAttackNum + 1);
                        _attackNumResetTime = attackNumResetTime;
                        _isAttack = true;
                        yield return new WaitForSeconds(attackDelay);
                        _canAttack = true;
                        yield return new WaitForSeconds(attackTime);
                        _curAttackNum = ((_curAttackNum + 1) % 3);
                        _canAttack = false;
                        _cooldown = attackCooldown;
                        _isAttack = false;
                        IsEnd = true;
                }

                private IEnumerator WeaknessSlashCoroutine()
                {
                        Owner.GetModule<IEffectModule>().Execute(PlayerEffectType.WeaknessSlash);
                        Renderer.SetParam("AttackNum", _curAttackNum);
                        _isAttack = true;
                        yield return new WaitForSeconds(attackDelay);
                        _canAttack = true;
                        yield return new WaitForSeconds(attackTime);
                        _curAttackNum = (_curAttackNum + 1) % 3;
                        _canAttack = false;
                        _cooldown = attackCooldown;
                        _isAttack = false;
                        IsEnd = true;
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