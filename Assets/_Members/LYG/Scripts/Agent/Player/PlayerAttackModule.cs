using System.Collections;
using _Members.All._GameModule;
using _Members.All._Interface;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerAttackModule: MonoModule
        {
                [SerializeField] private Vector2 attackSize;
                [SerializeField] private Vector2 attackOffset;
                [SerializeField] private float attackDelay;
                [SerializeField] private float attackTime;
                [SerializeField] private float attackCooldown;
                [SerializeField] private LayerMask whatIsTarget;

                private bool _isAttack;
                private bool _canAttack;
                private float _cooldown;
                private Coroutine _co;

                private int _curAttackNum;

                public bool IsEnd { get; set; }

                public AgentRenderer Renderer { get; set; }

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        Renderer = Owner.GetModule<AgentRenderer>();
                }

                private void Update()
                {
                        _cooldown = Mathf.Max(_cooldown - Time.deltaTime, 0f);
                        
                        if (_canAttack)
                        {
                                var targets = Physics2D.OverlapBoxAll((Vector2)transform.position + attackOffset, attackSize, whatIsTarget);
                                if (targets != null)
                                {
                                        foreach (var target in targets)
                                        {
                                                if (target.TryGetComponent(out IDamageable damage))
                                                {
                                                        damage.ApplyDamage(new DamageData(
                                                                Owner.gameObject,
                                                                10));
                                                }
                                        }
                                        _canAttack = false;
                                }
                        }
                }

                public void Attack()
                {
                        if (_isAttack)
                                return;
                        
                        if ( _cooldown > 0f)
                        {
                                IsEnd = true;
                                return;
                        }

                        StopAttack();
                        _co = StartCoroutine(AttackCoroutine());
                }

                private IEnumerator AttackCoroutine()
                {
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

                private void OnDrawGizmosSelected()
                {
                        Gizmos.color = Color.red;
                        Gizmos.DrawWireCube((Vector2)transform.position + attackOffset, attackSize);
                }
        }
}