using System;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerStatManager: MonoBehaviour
        {
                [field: SerializeField] public static AgentStatModule Stat { get; private set; }
                [field: SerializeField] public static PlayerHealthModule HealthModule { get; private set; }

                private void Awake()
                {
                        Stat = FindAnyObjectByType<AgentStatModule>();
                        HealthModule = FindAnyObjectByType<PlayerHealthModule>();
                }

                public static float GetStat(StatType statType)
                        => Stat.GetStat(statType);

                public static void RemoveBuff(string name)
                        => Stat.RemoveBuff(name);

                public static void AddBuff(BuffStatData buffData)
                        => Stat.AddBuff(buffData);

                public static void Heal(float amount)
                        => HealthModule.Heal(amount);
        }
}