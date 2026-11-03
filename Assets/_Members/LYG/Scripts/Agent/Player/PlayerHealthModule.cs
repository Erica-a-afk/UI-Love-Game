using System;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerHealthModule: MonoModule
        {
                private int _health;

                public event Action<bool> OnHealthChanged;
                
                [field: SerializeField] public int MaxHealth { get; private set; }

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        MaxHealth = Mathf.RoundToInt(PlayerStatManager.GetStat(StatType.Health));
                }

                public int Health
                {
                        get => _health;
                        private set
                        {
                                float before = _health;
                                _health = Mathf.Clamp(value, 0, MaxHealth);
                                float after = _health;
                                
                                if (Mathf.Approximately(before, after))
                                        OnHealthChanged?.Invoke(before - after > 0);
                        }
                }

                public float NormalizedHealth => Mathf.Clamp01((float)Health / MaxHealth);

                public void GetDamage(int damage)
                {
                        Health -= damage;
                }

                public void Heal(int healAmount)
                {
                        Health += healAmount;
                }
        }
}