using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class MoveablePlayerState: AbstractPlayerState
        {
                public MoveablePlayerState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {

                }

                public override void Enter()
                {
                        base.Enter();
                        Player.Input.OnDashHandled += HandleDash;
                        Player.Input.OnJumpHandled += HandleJump;
                }

                protected override bool OnUpdate()
                {
                        Vector2 inputDirection = Player.Input.MoveDir;
                        Player.Mover.SetDirection(inputDirection);
                        return true;
                }
                

                public void HandleDash()
                {
                        Player.ChangeState(PlayerState.DASH);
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
                }
        }
}