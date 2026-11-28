using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerParryState : AbstractPlayerState
        {
                public PlayerParryState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        Player.Mover.SetCanMove(false);
                }

                protected override bool OnUpdate()
                {
                        base.OnUpdate();
                        
                        if ((isAnimationEnd) && Player.Input.MoveDir.x >= MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.MOVE);
                                return false;
                        }

                        if ((isAnimationEnd) && Player.Input.MoveDir.x < MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.IDLE);
                                return false;
                        }

                        return true;
                }

                public override void Exit()
                {
                        base.Exit();
                        
                        Player.Mover.SetCanMove(true);
                }
        }
}