using System;
using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Info Q", menuName = "Eric/Skill/Info Q", order = 3)]
        public class InfoQ : SkillActionSO
        {
                public string buffName = "Info Q";
                
                public float effectTime = 3;
                public GameObject _damageEffect;
                public GameObject _damageReductionEffect;
                public GameObject _parryCooldownEffect;
                
                private GameObject _go;
                private float _timer;

                public override bool CanExecute()
                {
                        return !IsCooldown && !IsUsing;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        Debug.Log("Info Q skill used");

                        IsUsing = true;

                        var ran = Random.Range(0, 3);

                        var buffStatData = ran switch
                        {
                                0 => new StatData[] { new(StatType.Damage, 0.2f) },
                                1 => new StatData[] { new(StatType.DamageReduction, 0.2f) },
                                2 => new StatData[] { new(StatType.DashCooldown, -0.2f) },
                                _ => throw new ArgumentOutOfRangeException()
                        };
                        
                        _timer = effectTime;
                        _go = ran switch
                        {
                                0 => Instantiate(_damageEffect, owner.transform),
                                1 => Instantiate(_damageReductionEffect, owner.transform),
                                2 => Instantiate(_parryCooldownEffect, owner.transform),
                                _ => throw new ArgumentOutOfRangeException()
                        };

                        PlayerManager.AddBuff(new BuffStatData(buffName, 7, buffStatData));
                        Debug.Log("Info Q skill used safely");
                }

                public override void OnUpdate()
                {
                        base.OnUpdate();
                        
                        _timer -= Time.deltaTime;

                        if (_timer <= 0f && IsUsing)
                        {
                                if(_go != null)
                                        Destroy(_go);
                                _go = null;
                                SkillEnd();
                        }
                }

                public override void StopImmediately()
                {
                        if(_go != null)
                                Destroy(_go);
                        IsUsing = false;

                        PlayerManager.RemoveBuff(buffName);
                }
        }
}