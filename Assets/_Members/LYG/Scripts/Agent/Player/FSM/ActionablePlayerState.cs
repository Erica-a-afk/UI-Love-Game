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

                protected virtual bool CanChargeSeeing => false;

                public override void Enter()
                {
                        base.Enter();
                        Player.Input.OnDashHandled += HandleDash;
                        Player.Input.OnJumpHandled += HandleJump;

                        Player.Input.StartOnQSkillHandled += HandleQSkill;
                        Player.Input.StartOnESkillHandled += HandleESkill;
                        Player.Input.OnAttackHandled += HandleAttack;
                        if (CanChargeSeeing && Player.Seeing)
                        {
                                Player.Input.StartOnLookHandled += HandleLookStart;
                                Player.Seeing.OnMovementLockRequested += HandleMovementLock;
                                Player.Input.EndOnLookHandled += HandleLookEnd;
                                if (Player.Input.IsLookHeld)
                                        HandleLookStart();
                                Player.Seeing.SetCanCharge(true);
                                Player.Seeing.OnSeeingReady += HandleSeeing;
                        }
                }

                private void HandleLookStart()
                {
                        Player.Seeing.RefreshFocusTarget();
                        Player.Mover.SetCanMove(!Player.Seeing.ShouldStopMoving);
                }

                private void HandleMovementLock(bool locked)
                {
                        Player.Mover.SetCanMove(!locked);
                }

                private void HandleLookEnd()
                {
                        Player.Mover.SetCanMove(true);
                }

                private void HandleSeeing()
                {
                        if (Player.Seeing.CanSeeing())
                                Player.ChangeState(PlayerState.SEEING);
                }

                private void HandleAttack()
                {
                        if (Player.Attack.CanAttack())
                                Player.ChangeState(PlayerState.ATTACK);
                }

                public void HandleQSkill()
                {
                        var skill = Player.Skill.CurrentSkillSet.QSkill;
                        if (Player.Skill.QSkillUsedThisFrame && skill.IsUsing)
                                Player.ChangeState(PlayerState.QSKILL);
                }

                public void HandleESkill()
                {
                        if (Player.Skill.SkillSets.Count == 0)
                                return;
                        var skill = Player.Skill.CurrentSkillSet.ESkill;
                        if (Player.Skill.ESkillUsedThisFrame && skill.IsUsing)
                                Player.ChangeState(PlayerState.ESKILL);
                }

                public void HandleDash()
                {
                        if (Player.Skill.SkillSets.Count == 0)
                                return;
                        if (Player.Health.CanParry)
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
                        if (CanChargeSeeing && Player.Seeing)
                        {
                                Player.Input.StartOnLookHandled -= HandleLookStart;
                                Player.Seeing.OnMovementLockRequested -= HandleMovementLock;
                                Player.Input.EndOnLookHandled -= HandleLookEnd;
                                if (Player.Input.IsLookHeld)
                                        HandleLookEnd();
                                Player.Seeing.OnSeeingReady -= HandleSeeing;
                                Player.Seeing.SetCanCharge(false);
                        }
                }
        }
}