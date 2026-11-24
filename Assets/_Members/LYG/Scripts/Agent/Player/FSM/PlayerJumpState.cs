using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerJumpState : ActionablePlayerState
        {
                private bool _canEndJump;
                private bool _endJump;
                private bool _isJumped;

                public PlayerJumpState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        _endJump = false;
                        _canEndJump = false;
                        Player.Jump.Jump();
                }

                protected override bool OnUpdate()
                {
                        _isJumped = !Player.GroundChecker.CheckGround();
                        if (!_canEndJump && _isJumped)
                                _canEndJump = true;
                        if (_canEndJump)
                                _endJump = !_isJumped;
                        var inputDirection = Player.Input.MoveDir;
                        if (_endJump && inputDirection.sqrMagnitude < MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.IDLE);
                                return false;
                        }

                        if (_endJump && inputDirection.sqrMagnitude > MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.MOVE);
                                return false;
                        }

                        Player.Mover.SetDirection(inputDirection);

                        Vector3 mouseWorldPosition = Player.Input.GetWorldMousePosition();
                        var direction = ((Vector2)(mouseWorldPosition - Player.transform.position)).normalized;

                        return true;
                }

                public override void Exit()
                {
                        base.Exit();
                }
        }
}