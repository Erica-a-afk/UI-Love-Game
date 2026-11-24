using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerDashState : AbstractPlayerState
        {
                private Vector2 _direction;
                private bool _endDash;


                public PlayerDashState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();

                        _endDash = false;

                        Player.Dash.OnDashEnd -= SetEndDash;
                        Player.Dash.OnDashEnd += SetEndDash;

                        Player.Health.SetInvincible(true);
                        Player.Mover.SetCanMove(false);
                        Player.Dash.Dash(Player.Input.LastMoveDir);
                }

                protected override bool OnUpdate()
                {
                        if (_endDash )
                                Player.Mover.SetCanMove(true);
                        if (!isAnimationEnd)
                                return true;

                        var nextState = Player.Input.MoveDir.sqrMagnitude < MOVE_THRESHOLD
                                ? PlayerState.IDLE
                                : PlayerState.MOVE;

                        Player.ChangeState(nextState);
                        return false;
                }

                public override void Exit()
                {
                        Player.Dash.OnDashEnd -= SetEndDash;
                        Player.Health.SetInvincible(false);
                        Player.Mover.SetCanMove(true);

                        base.Exit();
                }

                private void SetEndDash()
                {
                        _endDash = true;
                }
        }
}