using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Setting Q", menuName = "Eric/Skill/Setting Q", order = 1)]
        public class SettingQ : SkillActionSO
        {
                public string buffName = "Setting Q";
                
                public float effectTime = 3;
                public GameObject attackSpeedEffect;
                
                private GameObject _go;
                private float _timer;

                public override bool CanExecute()
                {
                        return !IsCooldown && !IsUsing;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        Debug.Log("Setting Q skill used");

                        IsUsing = true;
                        
                        _timer = effectTime;
                        _go = Instantiate(attackSpeedEffect, owner.transform);

                        StatData[] buffStatData = { new(StatType.Speed, 0.2f) };
                        PlayerManager.AddBuff(new BuffStatData(buffName, 5, buffStatData));
                        Debug.Log("Setting Q skill used safely");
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