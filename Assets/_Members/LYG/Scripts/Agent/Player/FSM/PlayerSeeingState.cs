using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerSeeingState : AbstractPlayerState
        {
                public PlayerSeeingState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                protected override bool OnUpdate()
                {
                        base.OnUpdate();
                        
                        if (isAnimationEnd && Player.Input.MoveDir.x >= MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.MOVE);
                                return false;
                        }

                        if (isAnimationEnd && Player.Input.MoveDir.x < MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.IDLE);
                                return false;
                        }

                        return true;
                }
        }
}