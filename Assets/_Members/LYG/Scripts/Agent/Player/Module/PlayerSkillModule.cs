using System;
using System.Collections.Generic;
using _Members.ENA.Like_System;
using _Members.LYG.Scripts.Agent.Player.SkillData;
using _Members.LYG.Scripts.Agent.Player.SkillActions;
using _Members.LYG.Scripts.SaveSystem;
using _Members.LYG.Scripts.UISELECT;
using DevLib.ModuleSystem;
using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        [Serializable]
        public struct SkillStruct : IEquatable<UIType>
        {
                public UIType ui;
                public SkillSetSO skillSet;

                public bool Equals(UIType other)
                {
                        return ui.Equals(other);
                }
        }
        
        public class PlayerSkillModule : MonoModule, ISavable, IAfterInitModule
        {
                [field: SerializeField] public List<SkillStruct> SavesData { get; private set; }
                [field: SerializeField] public List<SkillSetSO> SkillSets { get; private set; }

                private int _skillIndex;
                private int _qSkillUsedFrame = -1;
                private int _eSkillUsedFrame = -1;
                public bool QSkillUsedThisFrame => _qSkillUsedFrame == Time.frameCount;
                public bool ESkillUsedThisFrame => _eSkillUsedFrame == Time.frameCount;
                public SkillSetSO CurrentSkillSet { get; private set; }
                public event Action SkillSetChanged;
                public event Action<int> UINumChanged;
                public event Action OnSkillUsed;
                public int CurrentUINum => SkillSets.IndexOf(CurrentSkillSet) + 1;

                private void Start()
                {
                        Load();
                }

                public void AfterInit()
                {
                        var skillSets = new HashSet<SkillSetSO>();
                        if (SkillSets != null)
                                skillSets.UnionWith(SkillSets);
                        if (SavesData != null)
                                foreach (var entry in SavesData)
                                        skillSets.Add(entry.skillSet);

                        var actions = new HashSet<SkillActionSO>();
                        foreach (var set in skillSets)
                        {
                                if (!set) continue;
                                if (set.QSkill) actions.Add(set.QSkill);
                                if (set.ESkill) actions.Add(set.ESkill);
                        }
                        foreach (var action in actions)
                                action.ResetRuntimeState();
                }

                public void ResetSkill()
                {
                        _skillIndex = SkillSets.FindIndex(skillSet => skillSet != null);
                        CurrentSkillSet = _skillIndex >= 0 ? SkillSets[_skillIndex] : null;
                        if (_skillIndex < 0)
                                _skillIndex = 0;
                        SkillSetChanged?.Invoke();
                        UINumChanged?.Invoke(CurrentUINum);
                }

                private void Update()
                {
                        foreach (var skillSet in SkillSets)
                        {
                                skillSet?.OnUpdate();
                        }
                        
                }

                public void ChangeSkill()
                {
                        if (SkillSets.Count == 0)
                                return;

                        for (int i = 0; i < SkillSets.Count; i++)
                        {
                                _skillIndex = (_skillIndex + 1) % SkillSets.Count;
                                if (SkillSets[_skillIndex] != null)
                                        break;
                        }
                        CurrentSkillSet = SkillSets[_skillIndex];
                        SkillSetChanged?.Invoke();
                        UINumChanged?.Invoke(CurrentUINum);
                }

                public void UseQSkill()
                {
                        _qSkillUsedFrame = -1;
                        if (Owner is PlayerController player && player.Health.IsDead) return;
                        if (CurrentSkillSet?.TryUseSkill(InputType.Q, Owner.gameObject) ?? false)
                        {
                                _qSkillUsedFrame = Time.frameCount;
                                OnSkillUsed?.Invoke();
                        }
                }

                public void UseESkill()
                {
                        _eSkillUsedFrame = -1;
                        if (Owner is PlayerController player && player.Health.IsDead) return;
                        if (CurrentSkillSet?.TryUseSkill(InputType.E, Owner.gameObject) ?? false)
                        {
                                _eSkillUsedFrame = Time.frameCount;
                                OnSkillUsed?.Invoke();
                        }
                }

                public void Save() { }

                public void Load()
                {
                        var manager = ServiceLocator.Get<UISelectManager>();
                        if (!manager)
                                return;

                        // Start 및 LoadAll 호출 순서와 관계없이 최신 저장 데이터를 적용합니다.
                        manager.Load();
                        UISelectManager.UIStruct data = manager.data;
                        if (string.IsNullOrWhiteSpace(data.firstName) && string.IsNullOrWhiteSpace(data.secondName))
                                return;

                        var loadedSets = GetSkillSet(data);
                        if (loadedSets.TrueForAll(set => !set))
                        {
                                Debug.LogError("저장된 UI 선택에 연결된 SkillSetSO가 없습니다. SavesData를 확인하세요.", this);
                                return;
                        }

                        SkillSets = loadedSets;
                        if (_skillIndex < 0 || _skillIndex >= SkillSets.Count || SkillSets[_skillIndex] == null)
                        {
                                ResetSkill();
                                return;
                        }

                        CurrentSkillSet = SkillSets[_skillIndex];
                        SkillSetChanged?.Invoke();
                        UINumChanged?.Invoke(CurrentUINum);
                }

                public List<SkillSetSO> GetSkillSet(UISelectManager.UIStruct data)
                {
                        // 슬롯 위치를 유지하도록 실제 요소 두 개를 생성한다.
                        List<SkillSetSO> temp = new(2) { null, null };
                        bool hasFirst = Enum.TryParse(data.firstName, out UIType type1) && type1 != UIType.None;
                        bool hasSecond = Enum.TryParse(data.secondName, out UIType type2) && type2 != UIType.None;

                        if (SavesData == null)
                                return temp;

                        foreach (var save in SavesData)
                        {
                                if (hasFirst && save.Equals(type1))
                                        temp[0] = save.skillSet;

                                if (hasSecond && save.Equals(type2))
                                        temp[1] = save.skillSet;
                        }

                        return temp;
                }
        }
}
