using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerESkillState : ActionablePlayerState
        {
                public PlayerESkillState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        Player.Skill.UseESkill();
                }

                public override void Exit()
                {
                        base.Exit();
                }
        }
}