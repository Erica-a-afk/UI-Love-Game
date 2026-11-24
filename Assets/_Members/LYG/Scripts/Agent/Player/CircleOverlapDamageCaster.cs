using System;
using System.Collections.Generic;
using _Members.All._GameModule;
using _Members.All._Interface;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class CircleOverlapDamageCaster : MonoModule
        {
                [SerializeField] private float circleRadius;
                [SerializeField] private LayerMask targetLayer;
                [SerializeField] private int damage;

                private List<Collider2D> _hitTargets = new();
                
                private void Update()
                {
                        if (Owner == null)
                                return;
                        
                        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, circleRadius, targetLayer);

                        if (hits == null)
                                return;

                        DamageData damageData = new DamageData(Owner.gameObject, damage + Mathf.RoundToInt(PlayerStatManager.GetStat(StatType.Damage)));

                        foreach (var hit in hits)
                        {
                                if (_hitTargets.Contains(hit))
                                        continue;
                                
                                if(hit.TryGetComponent(out IDamageable damageable))
                                        damageable.ApplyDamage(damageData);
                                
                                _hitTargets.Add(hit);
                        }
                }

                private void OnDrawGizmos()
                {
                        Gizmos.color = Color.red;
                        Gizmos.DrawWireSphere(transform.position, circleRadius);
                }
        }
}