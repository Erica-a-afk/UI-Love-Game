using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Setting Q", menuName = "Eric/Skill/Setting Q", order = 1)]
        public class SettingQ : SkillActionSO
        {
                public string buffName = "Setting Q";

                public override bool CanExecute()
                {
                        return !IsCooldown;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        Debug.Log("Setting Q skill used");

                        IsUsing = true;

                        StatData[] buffStatData = { new(StatType.Speed, 0.2f) };
                        PlayerManager.AddBuff(new BuffStatData(buffName, 5, buffStatData));
                        Debug.Log("Setting Q skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;

                        PlayerManager.RemoveBuff(buffName);
                }
        }
}