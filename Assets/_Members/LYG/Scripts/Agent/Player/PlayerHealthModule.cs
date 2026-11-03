using System;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerHealthModule: MonoModule
        {
                private float _health;

                public event Action<bool> OnHealthChanged;
                
                [field: SerializeField] public float MaxHealth { get; private set; }

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        MaxHealth = PlayerStatManager.GetStat(StatType.Health);
                }

                public float Health
                {
                        get => _health;
                        private set
                        {
                                float before = _health;
                                _health = Mathf.Clamp(value, 0f, MaxHealth);
                                float after = _health;
                                
                                if (Mathf.Approximately(before, after))
                                        OnHealthChanged?.Invoke(before - after > 0);
                        }
                }

                public float NormalizedHealth => Mathf.Clamp01(Health / MaxHealth);

                public void GetDamage(float damage)
                {
                        Health -= damage;
                }

                public void Heal(float healAmount)
                {
                        Health += healAmount;
                }
        }
}