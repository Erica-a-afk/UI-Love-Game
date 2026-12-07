using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Info E", menuName = "Eric/Skill/Info E", order = 4)]
        public class InfoE : SkillActionSO
        {
                public string buffName = "Info E";
                public float effectTime = 3;
                public GameObject healEffect;
                
                private GameObject _go;
                private float _timer;
                
                public override bool CanExecute()
                {
                        return !IsCooldown && !IsUsing;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        
                        Debug.Log("Info E skill used");

                        IsUsing = true;
                        _timer = effectTime;
                        _go = Instantiate(healEffect, owner.transform);
                        
                        PlayerManager.Heal(12);

                        Debug.Log("Info E skill used safely");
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
                        IsUsing = false;

                        PlayerManager.RemoveBuff(buffName);
                }
        }
}