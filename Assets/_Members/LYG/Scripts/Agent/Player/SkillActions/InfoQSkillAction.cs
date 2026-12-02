using System;
using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Info Q", menuName = "Eric/Skill/Info Q", order = 3)]
        public class InfoQ : SkillActionSO
        {
                public string buffName = "Info Q";

                public override bool CanExecute()
                {
                        return !IsCooldown;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        Debug.Log("Info Q skill used");

                        IsUsing = true;

                        var ran = Random.Range(0, 3);

                        var buffStatData = ran switch
                        {
                                0 => new StatData[] { new(StatType.Damage, 0.2f) },
                                1 => new StatData[] { new(StatType.DamageReduction, 0.2f) },
                                2 => new StatData[] { new(StatType.DashCooldown, 0.2f) },
                                _ => throw new ArgumentOutOfRangeException()
                        };

                        PlayerManager.AddBuff(new BuffStatData(buffName, 7, buffStatData));
                        Debug.Log("Info Q skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;

                        PlayerManager.RemoveBuff(buffName);
                }
        }
}