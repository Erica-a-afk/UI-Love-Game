using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Main Q", menuName = "Eric/Skill/Main Q", order = 5)]
        public class MainQSkillAction : SkillActionSO
        {
                public string buffName = "Main Q";

                public override bool CanExecute()
                {
                        return !IsCooldown;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        Debug.Log("Main Q skill used");

                        IsUsing = true;
                        StatData[] buffStatData = { new(StatType.Shield, 1) };

                        PlayerManager.AddBuff(new BuffStatData(buffName, 3, buffStatData));
                        Debug.Log("Main Q skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;

                        PlayerManager.RemoveBuff(buffName);
                }
        }
}