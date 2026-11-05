using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Info E", menuName = "Eric/Skill/Info E", order = 4)]
        public class InfoE: SkillActionSO
        {
                public string buffName = "Info E";
                public override bool CanExecute()
                {
                        return true;
                }

                public override void Execute()
                {
                        Debug.Log($"Info E skill used");
                        
                        IsUsing = true;

                        PlayerStatManager.Heal(12);
                        
                        Debug.Log($"Info E skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;
                        
                        PlayerStatManager.RemoveBuff(buffName);
                }
        }
}