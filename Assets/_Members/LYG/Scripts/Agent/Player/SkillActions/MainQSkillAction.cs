using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Main Q", menuName = "Eric/Skill/Main Q", order = 5)]
        public class MainQSkillAction : SkillActionSO
        {
                public string buffName = "Main Q";
                
                public float effectTime = 3;
                public GameObject shieldEffect;
                
                private GameObject _go;
                private float _timer;

                public override bool CanExecute()
                {
                        return !IsCooldown && !IsUsing;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        Debug.Log("Main Q skill used");

                        IsUsing = true;
                        StatData[] buffStatData = { new(StatType.Shield, 1) };

                        _timer = effectTime;
                        _go = Instantiate(shieldEffect, owner.transform);
                        
                        PlayerManager.AddBuff(new BuffStatData(buffName, 3, buffStatData));
                        Debug.Log("Main Q skill used safely");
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