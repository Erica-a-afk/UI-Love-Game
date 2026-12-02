using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Info E", menuName = "Eric/Skill/Info E", order = 4)]
        public class InfoE : SkillActionSO
        {
                public string buffName = "Info E";

                public override bool CanExecute()
                {
                        return !IsCooldown;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        
                        Debug.Log("Info E skill used");

                        IsUsing = true;

                        PlayerManager.Heal(12);

                        Debug.Log("Info E skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;

                        PlayerManager.RemoveBuff(buffName);
                }
        }
}