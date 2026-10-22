using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerIdleState : ActionablePlayerState
        {
                public PlayerIdleState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                protected override bool OnUpdate()
                {
                        Vector2 inputDirection = Player.Input.MoveDir;
                        if (inputDirection.sqrMagnitude > MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.MOVE);
                                return false;
                        }
            
                        Vector3 mouseWorldPosition = Player.Input.GetWorldMousePosition();
                        Vector2 direction = ((Vector2)(mouseWorldPosition - Player.transform.position)).normalized;
                        
                        return true;
                }
        }
}