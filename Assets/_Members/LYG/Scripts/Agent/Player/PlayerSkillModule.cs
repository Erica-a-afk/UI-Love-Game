using System.Collections.Generic;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerSkillModule : MonoModule
        {
                [field:SerializeField] public List<SkillSetSO> SkillSets { get; private set; }
                public SkillSetSO CurrentSkillSet { get; private set; }

                private int _skillIndex;

                public void ResetSkill()
                {
                        _skillIndex = 0;
                        CurrentSkillSet = SkillSets[0];
                }

                public void ChangeSkill()
                {
                        CurrentSkillSet.StopSkill();
                        
                        CurrentSkillSet = SkillSets[_skillIndex++];
                        
                        if (_skillIndex >= SkillSets.Count)
                                _skillIndex = 0;
                }

                public void UseQSkill()
                {
                        CurrentSkillSet?.UseSkill(InputType.Q);
                }

                public void UseESkill()
                {
                        CurrentSkillSet?.UseSkill(InputType.E);
                }
        }
}