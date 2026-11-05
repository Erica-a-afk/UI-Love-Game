using System;
using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYW._01.Scripts.Utility;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYW._01.Scripts
{
    [RequireComponent(typeof(Collider2D))]
    public class AgentHealth : MonoModule, IDamageable
    {
        public ComparableNotifyBeforeAfterValue<int> health { get; private set; } = new(100);

        void Awake()
        {
            health.OnValueDeZero += Death;
        }
        
        public void ApplyDamage(DamageData damageData)
        {
            health.Value -= (int)damageData.Damage;
        }
        
        public void Heal(int amount)
        {
            health.Value += amount;
        }

        private void Death(int before, int value)
        {
            Destroy(gameObject);
        }
    }
}