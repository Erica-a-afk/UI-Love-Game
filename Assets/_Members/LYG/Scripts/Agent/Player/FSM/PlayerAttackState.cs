using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerAttackState : MoveablePlayerState
        {
                public PlayerAttackState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        Player.Attack.IsEnd = false;
                        Player.Attack.Attack();
                }

                protected override bool OnUpdate()
                {
                        base.OnUpdate();

                        if ((isAnimationEnd || Player.Attack.IsEnd) && Player.Input.MoveDir.x >= MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.MOVE);
                                return false;

                        }
                        else if ((isAnimationEnd || Player.Attack.IsEnd) && Player.Input.MoveDir.x < MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.IDLE);
                                return false;
                        }
                        
                        return true;
                }
        }
}