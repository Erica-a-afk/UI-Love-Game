using System;
using _Members.All._GameModule;
using _Members.LYG.Scripts.Weaks;
using _Members.LYG.Scripts.Agent.Module;
using DevLib.ModuleSystem;
using DevLib.ServiceLocator;
using DevLib.SoundSystem.Runtime;
using Unity.Collections;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        public class PlayerHealthModule : MonoModule
        {
                [SerializeField]private int _health;
                [field: SerializeField] public int MaxHealth { get; private set; }

                [SerializeField]private SoundClipSO _parrySoundClip;
                [SerializeField] private float _parryCooldown;

                private float _paCooldown;
                private bool _isInvincible;
                private bool _parrySucceeded;

                public bool IsInvincible => _isInvincible || InvincibleTime > 0f;

                public float InvincibleTime { get; set; }
                public bool IsParry { get; private set; }
                public bool CanParry => !IsParry && _paCooldown <= 0f;
                public bool IsDead => Health <= 0;
                
                public event Action<bool> OnHealthChanged;
                private bool _wasDead;
                public event Action OnHealthZero;

                private PlayerRenderer re;
                private PlayerEffectModule _effects;

                public DamageData LastDamageData { get; private set; }
                public DamageData TrierDamageData { get; private set; }
                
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
                                
                                if(_health <= 0 && !_wasDead)
                                {
                                        _wasDead = true;
                                        OnHealthZero?.Invoke();
                                }
                                        
                        }
                }

                public float NormalizedHealth => Mathf.Clamp01((float)Health / (float)MaxHealth);

                private void Update()
                {
                        InvincibleTime = Mathf.Max(InvincibleTime - Time.deltaTime, 0f);
                        _paCooldown = Mathf.Max(_paCooldown - Time.deltaTime, 0f);
                }


                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        MaxHealth = Mathf.RoundToInt(PlayerManager.GetStat(StatType.Health));
                        Health = MaxHealth;
                        re = Owner.GetModule<PlayerRenderer>();
                        _effects = Owner.GetModule<PlayerEffectModule>();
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
                        if (value && !IsParry)
                                _parrySucceeded = false;
                        if (CanParry)
                        {
                                _paCooldown = _parryCooldown;
                        }
                        IsParry = value;
                }


                public bool CanDamage(DamageData damageData)
                {
                        TrierDamageData = damageData;
                        if (IsParry)
                        {
                                // 같은 패링 동작의 중복 충돌은 성공 보상을 한 번만 지급합니다.
                                if (_parrySucceeded)
                                        return false;
                                _parrySucceeded = true;
                                ServiceLocator.Get<StackManager>()?.AddStack(damageData.Attacker ? damageData.Attacker.transform : null, 1);
                                InvincibleTime = 0.1f;
                                ServiceLocator.Get<IAudioService>().PlaySfx(_parrySoundClip);
                                Owner.GetModule<IEffectModule>().Execute(PlayerEffectType.Parry);
                                return false;
                                /*switch ((attacker.transform.position - transform.position).x)
                                {
                                        case > 0f when Owner.transform.localScale.x < 0f:
                                        case < 0f when Owner.transform.localScale.x > 0f:
                                                return true;
                                        default:
                                                Owner.GetModule<IEffectModule>().Execute(PlayerEffectType.Parry);
                                                return false;
                                }*/
                        }

                        if (IsInvincible)
                                return false;

                        return true;
                }

                public void GetDamage(DamageData damageData)
                {
                        int previousHealth = Health;
                        float damageReduction = Mathf.Clamp01(PlayerManager.GetStat(StatType.DamageReduction));
                        Health -= Mathf.RoundToInt(damageData.Damage * (1f - damageReduction));
                        LastDamageData = damageData;
                }

                public void Heal(int healAmount)
                {
                        Health += healAmount;
                }
        }
}