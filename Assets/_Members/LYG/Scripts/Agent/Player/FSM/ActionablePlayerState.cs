using DevLib.FsmSystem.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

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
                        Player.Input.OnAttackHandled += HandleAttack;
                }

                private void HandleAttack()
                {
                        if (Player.Attack.CanAttack())
                                Player.ChangeState(PlayerState.ATTACK);
                }

                public void HandleQSkill()
                {
                        var skill = Player.Skill.CurrentSkillSet.QSkill;
                        if (skill.IsUsing)
                                Player.ChangeState(PlayerState.QSKILL);
                }

                public void HandleESkill()
                {
                        var skill = Player.Skill.CurrentSkillSet.ESkill;
                        if (skill.IsUsing)
                                Player.ChangeState(PlayerState.ESKILL);
                }

                public void HandleDash()
                {
                        var keyboard = Keyboard.current;
                        if (keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed))
                        {
                                if (Player.Dash.CanDash && Player.Dash.DashDuration > 0f)
                                        Player.ChangeState(PlayerState.DASH);
                                return;
                        }

                        Player.ChangeState(PlayerState.PARRY);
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
                        Player.Input.OnAttackHandled -= HandleAttack;
                }
        }
}