using System;
using DevLib.ModuleSystem;
using Unity.Collections;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        public class PlayerHealthModule : MonoModule
        {
                [SerializeField] [ReadOnly] private int _health;

                [field: SerializeField] public int MaxHealth { get; private set; }


                private bool _isInvincible;

                public bool IsInvincible => _isInvincible || InvincibleTime > 0f;

                public float InvincibleTime { get; set; }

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

                private void Update()
                {
                        InvincibleTime = Mathf.Max(InvincibleTime - Time.deltaTime, 0f);
                }

                public event Action<bool> OnHealthChanged;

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