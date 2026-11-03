using System;
using System.Collections.Generic;
using System.Linq;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        [Serializable]
        public struct StatData: IEquatable<StatData>
        {
                public StatType name;
                public float value;

                public StatData(StatType n, float v)
                {
                        name = n;
                        value = v;
                }
                
                public bool Equals(StatData other)
                {
                        return name == other.name;
                }

                public override bool Equals(object obj)
                {
                        return obj is StatData other && Equals(other);
                }

                public override int GetHashCode()
                {
                        return name.GetHashCode();
                }
        } 
        [Serializable]
        public struct BuffStatData : IEquatable<BuffStatData>
        {
                public string name;
                public float cooldown;
                public StatData[] statDatas;
                
                public BuffStatData(string n,  float c, StatData[] s)
                {
                        name = n;
                        cooldown = c;
                        statDatas = s;
                }

                public void SetCooldown(float value)
                {
                        cooldown = value;
                }

                public bool Equals(BuffStatData other)
                {
                        return name == other.name;
                }

                public override bool Equals(object obj)
                {
                        return obj is BuffStatData other && Equals(other);
                }

                public override int GetHashCode()
                {
                        return (name != null ? name.GetHashCode() : 0);
                }
        }
        
        public class AgentStatModule : MonoModule
        {
                [field: SerializeField] private List<StatData> stats;
                private List<BuffStatData> _buffStats = new();

                private void Update()
                {
                        for (int i = _buffStats.Count - 1; i >= 0; i--)
                        {
                                BuffStatData buff = _buffStats[i];
                                buff.SetCooldown(buff.cooldown - Time.deltaTime);
                                _buffStats[i] = buff;

                                if (buff.cooldown <= 0f)
                                {
                                        _buffStats.RemoveAt(i);
                                }
                        }
                }

                public void Reset()
                {
                        _buffStats.Clear();
                }
                
                public float GetStat(StatType statName)
                {
                        float basedStat = stats.Find(x => x.name == statName).value;
                        
                        return GetBuffedStat(basedStat, statName);
                }

                private float GetBuffedStat(float baseStat, StatType statName)
                {
                        float result = baseStat;

                        float buffed = 0;
                        
                        foreach (var buff in _buffStats)
                        {
                                foreach (var statData in buff.statDatas)
                                {
                                        if (statData.name != statName)
                                                continue;

                                        buffed += statData.value;
                                }
                        }

                        result += baseStat * buffed;

                        return result;
                }

                public void RemoveBuff(string name)
                {
                        foreach (var buff in _buffStats.ToList())
                        {
                                if (buff.name == name)
                                        _buffStats.Remove(buff);
                        }
                }

                public void AddBuff(BuffStatData stat)
                {
                        _buffStats.Add(stat);
                }
        }
}