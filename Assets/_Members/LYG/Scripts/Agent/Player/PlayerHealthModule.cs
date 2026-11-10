using System;
using DevLib.ModuleSystem;
using Unity.Collections;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerHealthModule: MonoModule
        {
                [SerializeField, ReadOnly]  private int _health;


                private bool _isInvincible;

                public bool IsInvincible => _isInvincible || _invincibleTime > 0f;
                private float _invincibleTime;

                public float InvincibleTime
                {
                        get => _invincibleTime;
                        set => _invincibleTime = value;
                }

                public event Action<bool> OnHealthChanged;
                
                [field: SerializeField] public int MaxHealth { get; private set; }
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

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        MaxHealth = Mathf.RoundToInt(PlayerStatManager.GetStat(StatType.Health));
                        Health = MaxHealth;
                }
                public void SetInvincible(bool value)
                {
                        _isInvincible = value;
                }

                private void Update()
                {
                        InvincibleTime = Mathf.Max(InvincibleTime - Time.deltaTime, 0f);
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