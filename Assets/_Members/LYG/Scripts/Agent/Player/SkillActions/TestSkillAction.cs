using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "TestSkillAction", menuName = "Eric/Skill/TestSkillAction", order = 0)]
        public class TestSkillAction: SkillActionSO
        {
                
                
                public override bool CanExecute()
                {
                        return true;
                }

                public override void Execute()
                {
                        Debug.Log($"{this.name} skill used");
                }

                public override void StopImmediately()
                {
                }
        }
}