using _Members.LYG.Scripts.Agent.Module;
using _Members.LYG.Scripts.Agent.Player.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        [DefaultExecutionOrder(-300)]
        public class PlayerManager : MonoBehaviour
        {
                public static AgentStatModule Stat { get; private set; }
                public static PlayerHealthModule HealthModule { get; private set; }
                public static PlayerController Player { get; private set; }

                private void Awake()
                {
                        Stat = FindAnyObjectByType<AgentStatModule>();
                        HealthModule = FindAnyObjectByType<PlayerHealthModule>();
                        Player = FindAnyObjectByType<PlayerController>();
                }

                public void StopPlayer()
                {
                        Player.Stop();
                }

                public void MovePlayer()
                {
                        Player.Play();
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