using _Members.LYG.Scripts.Agent.Module;
using _Members.LYG.Scripts.Agent.Player.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        [DefaultExecutionOrder(-300)]
        public class PlayerStatManager : MonoBehaviour
        {
                private static AgentStatModule Stat { get; set; }
                private static PlayerHealthModule HealthModule { get; set; }

                private void Awake()
                {
                        Stat = FindAnyObjectByType<AgentStatModule>();
                        HealthModule = FindAnyObjectByType<PlayerHealthModule>();
                }

                public static float GetStat(StatType statType)
                {
                        return Stat.GetStat(statType);
                }

                public static void RemoveBuff(string name)
                {
                        Stat.RemoveBuff(name);
                }

                public static void AddBuff(BuffStatData buffData)
                {
                        Stat.AddBuff(buffData);
                }

                public static void Heal(int amount)
                {
                        HealthModule.Heal(amount);
                }
        }
}