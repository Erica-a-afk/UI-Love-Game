using System;
using System.Collections.Generic;
using System.Linq;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Module
{
        [Serializable]
        public struct StatData : IEquatable<StatData>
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

                public BuffStatData(string n, float c, StatData[] s)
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
                        return name != null ? name.GetHashCode() : 0;
                }
        }

        public class AgentStatModule : MonoModule
        {
                [field: SerializeField] private List<StatData> stats;
                private readonly List<BuffStatData> _buffStats = new();

                private IReadOnlyList<BuffStatData> _readOnlyBuffs;
                public IReadOnlyList<BuffStatData> Buffs => _readOnlyBuffs ??= _buffStats.AsReadOnly();
                public event Action OnBuffsChanged;

                public void Reset()
                {
                        if (_buffStats.Count == 0) return;
                        _buffStats.Clear();
                        OnBuffsChanged?.Invoke();
                }

                private void Update()
                {
                        bool changed = false;
                        for (var i = _buffStats.Count - 1; i >= 0; i--)
                        {
                                var buff = _buffStats[i];
                                buff.SetCooldown(buff.cooldown - Time.deltaTime);
                                _buffStats[i] = buff;

                                if (buff.cooldown <= 0f)
                                {
                                        _buffStats.RemoveAt(i);
                                        changed = true;
                                }
                        }
                        if (changed) OnBuffsChanged?.Invoke();
                }

                public float GetStat(StatType statName)
                {
                        var basedStat = stats.Find(x => x.name == statName).value;

                        return GetBuffedStat(basedStat, statName);
                }

                private float GetBuffedStat(float baseStat, StatType statName)
                {
                        float buffed = 0f;
                        foreach (var buff in _buffStats)
                        {
                                foreach (var statData in buff.statDatas)
                                {
                                        if (statData.name == statName)
                                                buffed += statData.value;
                                }
                        }

                        return statName switch
                        {
                                StatType.Shield => buffed,
                                StatType.DamageReduction => baseStat + buffed,
                                _ => baseStat + baseStat * buffed
                        };
                }

                public bool HasBuff(string name)
                {
                        foreach (var buff in _buffStats)
                        {
                                if (buff.name == name && buff.cooldown > 0f)
                                        return true;
                        }

                        return false;
                }

                public void RemoveBuff(string name)
                {
                        if (_buffStats.RemoveAll(buff => buff.name == name) > 0)
                                OnBuffsChanged?.Invoke();
                }

                public void AddBuff(BuffStatData stat)
                {
                        _buffStats.Add(stat);
                        OnBuffsChanged?.Invoke();
                }
        }
}