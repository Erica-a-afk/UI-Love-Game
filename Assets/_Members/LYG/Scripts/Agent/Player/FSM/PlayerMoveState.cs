using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerMoveState : ActionablePlayerState
        {
                public PlayerMoveState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                protected override bool CanChargeSeeing => true;

                protected override bool OnUpdate()
                {
                        var inputDirection = Player.Input.MoveDir;
                        if ((Player.Seeing && Player.Seeing.ShouldStopMoving)
                            || inputDirection.sqrMagnitude < MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.IDLE);
                                return false;
                        }

                        Vector3 mouseWorldPosition = Player.Input.GetWorldMousePosition();
                        var direction = ((Vector2)(mouseWorldPosition - Player.transform.position)).normalized;

                        return true;
                }

                public override void Exit()
                {
                        // 주시로 Idle에 들어갈 때는 Mover의 감속을 유지합니다.
                        if (!Player.Seeing || !Player.Seeing.ShouldStopMoving)
                                Player.Mover.StopImmediately();
                        base.Exit();
                }
        }
}