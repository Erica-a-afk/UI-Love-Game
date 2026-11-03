using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Info Q", menuName = "Eric/Skill/Info Q", order = 3)]
        public class InfoQ: SkillActionSO
        {
                public string buffName = "Info Q";
                public override bool CanExecute()
                {
                        return true;
                }

                public override void Execute()
                {
                        Debug.Log($"Info Q skill used");
                        
                        IsUsing = true;

                        int ran = Random.Range(0, 3);

                        StatData[] buffStatData = ran switch
                        {
                                0 => new StatData[] { new(StatType.Damage, 0.2f) },
                                1 => new StatData[] { new(StatType.DamageReduction, 0.2f) },
                                2 => new StatData[] { new(StatType.DashCooldown, 0.2f) },
                                _ => throw new ArgumentOutOfRangeException()
                        };

                        PlayerStatManager.AddBuff(new BuffStatData(buffName, 7, buffStatData));
                        Debug.Log($"Info Q skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;
                        
                        PlayerStatManager.RemoveBuff(buffName);
                }

        }
        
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