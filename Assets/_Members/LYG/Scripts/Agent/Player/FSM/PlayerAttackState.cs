using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerAttackState : AbstractPlayerState
        {
                public PlayerAttackState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        Player.Mover.SetCanMove(false);
                        Player.Attack.IsEnd = false;
                        Player.Attack.Attack();
                }

                protected override bool OnUpdate()
                {
                        base.OnUpdate();

                        if ((isAnimationEnd) && Player.Input.MoveDir.x >= MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.MOVE);
                        
                                Player.Mover.SetCanMove(true);
                                return false;
                        }

                        if ((isAnimationEnd) && Player.Input.MoveDir.x < MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.IDLE);
                        
                                Player.Mover.SetCanMove(true);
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