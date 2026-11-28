using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class ActionablePlayerState : AbstractPlayerState
        {
                public ActionablePlayerState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        Player.Input.OnDashHandled += HandleDash;
                        Player.Input.OnJumpHandled += HandleJump;

                        Player.Input.StartOnQSkillHandled += HandleQSkill;
                        Player.Input.StartOnESkillHandled += HandleESkill;
                        Player.Input.OnRotateHandled += HandleRotateSkill;
                        Player.Input.OnAttackHandled += HandleAttack;
                }

                private void HandleAttack()
                {
                        Player.ChangeState(PlayerState.ATTACK);
                }

                public void HandleQSkill()
                {
                        Player.ChangeState(PlayerState.QSKILL);
                }

                public void HandleESkill()
                {
                        Player.ChangeState(PlayerState.ESKILL);
                }

                public void HandleRotateSkill()
                {
                        Player.Skill.ChangeSkill();
                }

                public void HandleDash()
                {
                        Player.ChangeState(PlayerState.PARRY);
                        
                        /*if (!Player.Dash.CanDash)return;
                        Player.ChangeState(PlayerState.DASH);*/
                }

                public void HandleJump()
                {
                        Player.ChangeState(PlayerState.JUMP);
                }

                public override void Exit()
                {
                        base.Exit();
                        Player.Input.OnDashHandled -= HandleDash;
                        Player.Input.OnJumpHandled -= HandleJump;

                        Player.Input.StartOnQSkillHandled -= HandleQSkill;
                        Player.Input.StartOnESkillHandled -= HandleESkill;
                        Player.Input.OnRotateHandled -= HandleRotateSkill;
                        Player.Input.OnAttackHandled -= HandleAttack;
                }
        }
}