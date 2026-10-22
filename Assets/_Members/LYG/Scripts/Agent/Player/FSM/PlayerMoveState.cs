using DevLib.FsmSystem.Runtime;
using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerMoveState : ActionablePlayerState
        {
                public PlayerMoveState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                protected override bool OnUpdate()
                {
                        Vector2 inputDirection = Player.Input.MoveDir;
                        if (inputDirection.sqrMagnitude < MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.IDLE);
                                return false;
                        }
            
                        Player.Mover.SetDirection(inputDirection);
                        
                        Vector3 mouseWorldPosition = Player.Input.GetWorldMousePosition();
                        Vector2 direction = ((Vector2)(mouseWorldPosition - Player.transform.position)).normalized;

                        return true;
                }

                public override void Exit()
                {
                        Player.Mover.StopImmediately();
                        base.Exit();
                }
        }
}