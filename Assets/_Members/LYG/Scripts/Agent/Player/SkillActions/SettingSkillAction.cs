using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Setting Q", menuName = "Eric/Skill/Setting Q", order = 1)]
        public class SettingQ: SkillActionSO
        {
                public string buffName = "Setting Q";
                public override bool CanExecute()
                {
                        return true;
                }

                public override void Execute()
                {
                        Debug.Log($"Setting Q skill used");
                        
                        IsUsing = true;

                        StatData[] buffStatData = { new(StatType.Speed, 0.2f) };
                        PlayerStatManager.AddBuff(new BuffStatData(buffName, 5, buffStatData));
                        Debug.Log($"Setting Q skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;
                        
                        PlayerStatManager.RemoveBuff(buffName);
                }

        }
        
        [CreateAssetMenu(fileName = "Setting E", menuName = "Eric/Skill/Setting E", order = 2)]
        public class SettingE: SkillActionSO
        {
                public string buffName = "Setting E";
                public override bool CanExecute()
                {
                        return true;
                }

                public override void Execute()
                {
                        Debug.Log($"Setting E skill used");
                        
                        IsUsing = true;

                        StatData[] buffStatData = { new(StatType.AttackSpeed, 0.1f) };
                        PlayerStatManager.AddBuff(new BuffStatData(buffName, 5, buffStatData));
                        Debug.Log($"Setting E skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;
                        
                        PlayerStatManager.RemoveBuff(buffName);
                }
        }
}