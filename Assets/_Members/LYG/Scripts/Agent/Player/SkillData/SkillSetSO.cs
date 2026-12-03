using System;
using _Members.LYG.Scripts.Agent.Player.SkillActions;
using JetBrains.Annotations;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillData
{
        [CreateAssetMenu(fileName = "Skill Action SO", menuName = "Eric/Skill/Skill Action", order = 0)]
        public class SkillSetSO : ScriptableObject
        {
                [SerializeField] private Sprite uiIcon;
                [field: SerializeField] public SkillActionSO QSkill { get; private set; }
                [field: SerializeField] public SkillActionSO ESkill { get; private set; }
                private SkillActionSO _lastestUsedSkill;

                public bool TryUseSkill(InputType inputType, GameObject owner)
                {
                        var skill = inputType switch
                        {
                                InputType.Q => QSkill,
                                InputType.E => ESkill,
                                _ => throw new ArgumentOutOfRangeException(nameof(inputType), inputType, null)
                        };

                        if (!skill.CanExecute())
                        {
                                Debug.Log($":::::::::::::IsCooldown = {skill.IsCooldown}:::::::::::::");
                                return false;
                        }

                        _lastestUsedSkill = skill;
                        skill.Execute(owner);
                        return true;
                }

                [CanBeNull]
                public Sprite GetUIIcon()
                {
                        return uiIcon;
                }

                public (Sprite, Sprite) GetSkillIcons()
                {
                        return (QSkill.Icon, ESkill.Icon);
                }

                public string GetSkillName()
                {
                        return _lastestUsedSkill.Name;
                }
                
                public void StopSkill()
                {
                        QSkill?.StopImmediately();
                        ESkill?.StopImmediately();
                }

                public void OnUpdate()
                {
                        QSkill.OnUpdate();
                        ESkill.OnUpdate();
                }

                public (float, float) GetNormalizedCooldowns()
                {
                        return (QSkill.NormalizedCooldown, ESkill.NormalizedCooldown);
                }
        }
}