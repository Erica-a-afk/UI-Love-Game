using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerQSkillState : ActionablePlayerState
        {
                public PlayerQSkillState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        Player.Skill.UseQSkill();
                }

                public override void Exit()
                {
                        base.Exit();
                }
        }
}