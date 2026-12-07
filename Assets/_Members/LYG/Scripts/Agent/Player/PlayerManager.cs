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

                private static bool dialoguePlaying;

                private void Awake()
                {
                        dialoguePlaying = false;
                        Stat = FindAnyObjectByType<AgentStatModule>();
                        HealthModule = FindAnyObjectByType<PlayerHealthModule>();
                        Player = FindAnyObjectByType<PlayerController>();
                }

                public static void StopPlayer()
                {
                        if (Player) Player.StopInput();
                }

                public static void MovePlayer()
                {
                        if (dialoguePlaying || !Player || Player.Health == null || Player.Health.IsDead) return;
                        Player.PlayInput();
                }

                public static void SetDialoguePlaying(bool value)
                {
                        dialoguePlaying = value;
                        if (Player == null) return;

                        if (value) StopPlayer();
                        else MovePlayer();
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