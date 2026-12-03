using System;
using System.Collections.Generic;
using _Members.LYG.Scripts.Agent.Player.SkillData;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        public class PlayerSkillModule : MonoModule
        {
                [field: SerializeField] public List<SkillSetSO> SkillSets { get; private set; }

                private int _skillIndex;
                public SkillSetSO CurrentSkillSet { get; private set; }
                public event Action SkillSetChanged;
                public event Action<int> UINumChanged;
                public event Action OnSkillUsed;
                public int CurrentUINum => SkillSets.IndexOf(CurrentSkillSet) + 1;

                public void ResetSkill()
                {
                        _skillIndex = 0;
                        CurrentSkillSet = SkillSets.Count > 0 ? SkillSets[0] : null;
                        SkillSetChanged?.Invoke();
                        UINumChanged?.Invoke(1);
                }

                private void Update()
                {
                        foreach (var skillSet in SkillSets)
                        {
                                skillSet.OnUpdate();
                        }
                        
                        Debug.Log($"CurrentUINum: {CurrentUINum}");
                        Debug.Log($"SkillIndex: {_skillIndex}");
                }

                public void ChangeSkill()
                {
                        if (SkillSets.Count == 0)
                                return;

                        CurrentSkillSet?.StopSkill();
                        _skillIndex = (_skillIndex + 1) % SkillSets.Count;
                        CurrentSkillSet = SkillSets[_skillIndex];
                        SkillSetChanged?.Invoke();
                        UINumChanged?.Invoke(CurrentUINum);
                }

                public void UseQSkill()
                {
                        if (CurrentSkillSet?.TryUseSkill(InputType.Q, Owner.gameObject) ?? false) 
                                OnSkillUsed?.Invoke();
                }

                public void UseESkill()
                {
                        if (CurrentSkillSet?.TryUseSkill(InputType.E, Owner.gameObject) ?? false)
                                OnSkillUsed?.Invoke();
                }
        }
}
