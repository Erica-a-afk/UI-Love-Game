using System;
using _Members.LYG.Scripts.Agent.Player.SkillActions;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillData
{
        [CreateAssetMenu(fileName = "Skill Action SO", menuName = "Eric/Skill/Skill Action", order = 0)]
        public class SkillSetSO : ScriptableObject
        {
                [field: SerializeField] public SkillActionSO QSkill { get; private set; }
                [field: SerializeField] public SkillActionSO ESkill { get; private set; }

                public void UseSkill(InputType inputType, GameObject owner)
                {
                        var skill = inputType switch
                        {
                                InputType.Q => QSkill,
                                InputType.E => ESkill,
                                _ => throw new ArgumentOutOfRangeException(nameof(inputType), inputType, null)
                        };

                        if (!skill.CanExecute())
                                return;

                        skill.Execute(owner);
                }

                public void StopSkill()
                {
                        QSkill?.StopImmediately();
                        ESkill?.StopImmediately();
                }

                public void OnUpdate()
                {
                        QSkill?.OnUpdate();
                        ESkill?.OnUpdate();
                }
        }
}