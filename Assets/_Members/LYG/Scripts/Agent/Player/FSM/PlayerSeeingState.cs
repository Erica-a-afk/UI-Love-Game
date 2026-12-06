using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerSeeingState : AbstractPlayerState
        {
                public PlayerSeeingState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        Player.Mover.SetCanMove(false);
                        Player.Seeing?.Seeing();
                }

                protected override bool OnUpdate()
                {
                        base.OnUpdate();
                        if (!isAnimationEnd)
                                return true;

                        bool looking = Player.Seeing && Player.Seeing.ShouldStopMoving;
                        var nextState = !looking && Player.Input.MoveDir.sqrMagnitude > MOVE_THRESHOLD
                                ? PlayerState.MOVE : PlayerState.IDLE;
                        Player.ChangeState(nextState);
                        return false;
                }

                public override void Exit()
                {
                        Player.Seeing?.EndSeeing();
                        Player.Mover.SetCanMove(true);
                        base.Exit();
                }
        }
}