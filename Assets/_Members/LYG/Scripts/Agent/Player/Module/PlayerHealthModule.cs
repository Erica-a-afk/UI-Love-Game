using System;
using _Members.LYG.Scripts.Agent.Module;
using DevLib.ModuleSystem;
using Unity.Collections;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        public class PlayerHealthModule : MonoModule
        {
                [SerializeField]private int _health;
                [SerializeField]private float _parryTime;

                [field: SerializeField] public int MaxHealth { get; private set; }
                private float _dashCooldown;

                private bool _isInvincible;

                public bool IsInvincible => _isInvincible || InvincibleTime > 0f;

                public float InvincibleTime { get; set; }
                public bool IsParry { get; private set; }
                
                public event Action<bool> OnHealthChanged;
                public event Action OnHealthZero;

                private PlayerRenderer re;

                public int Health
                {
                        get => _health;
                        private set
                        {
                                float before = _health;
                                _health = Mathf.Clamp(value, 0, MaxHealth);
                                float after = _health;

                                if (!Mathf.Approximately(before, after))
                                        OnHealthChanged?.Invoke(before - after > 0);
                                
                                if(_health == 0)
                                        OnHealthZero?.Invoke();
                                        
                        }
                }

                public float NormalizedHealth => Mathf.Clamp01((float)Health / (float)MaxHealth);

                private void Update()
                {
                        InvincibleTime = Mathf.Max(InvincibleTime - Time.deltaTime, 0f);
                }


                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        MaxHealth = Mathf.RoundToInt(PlayerStatManager.GetStat(StatType.Health));
                        Health = MaxHealth;
                        re = Owner.GetModule<PlayerRenderer>();
                        re.ParryHandled -= SetParryTime;
                        re.ParryHandled += SetParryTime;
                }

                private void OnDestroy()
                {
                        re.ParryHandled -= SetParryTime;
                }

                public void SetInvincible(bool value)
                {
                        _isInvincible = value;
                }

                public void SetParryTime(bool value)
                {
                        IsParry = value;
                }


                public bool CanDamage()
                {
                        if (IsParry)
                        {
                                Owner.GetModule<IEffectModule>().Execute(PlayerEffectType.Parry);
                                return false;
                        }

                        if (IsInvincible)
                                return false;

                        return true;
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