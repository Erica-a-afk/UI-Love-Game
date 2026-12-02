using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Setting E", menuName = "Eric/Skill/Setting E", order = 2)]
        public class SettingE : SkillActionSO
        {
                public string buffName = "Setting E";

                public override bool CanExecute()
                {
                        return !IsCooldown;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        Debug.Log("Setting E skill used");

                        IsUsing = true;

                        StatData[] buffStatData = { new(StatType.AttackSpeed, 0.1f) };
                        PlayerManager.AddBuff(new BuffStatData(buffName, 5, buffStatData));
                        Debug.Log("Setting E skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;

                        PlayerManager.RemoveBuff(buffName);
                }
        }
}