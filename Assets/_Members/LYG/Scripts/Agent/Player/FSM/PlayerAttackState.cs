using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerAttackState : AbstractPlayerState
        {
                private bool _isWeaknessSlash;

                public PlayerAttackState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        Player.Mover.SetCanMove(false);
                        Player.Attack.IsEnd = false;
                        if (Player.Attack.CanWeaknessSlash())
                                Player.Attack.WeaknessSlash();
                        _isWeaknessSlash = Player.Attack.IsWeaknessSlashing;
                        if (!_isWeaknessSlash)
                                Player.Attack.Attack();
                }

                protected override bool OnUpdate()
                {
                        base.OnUpdate();

                        if (_isWeaknessSlash ? !Player.Attack.IsEnd : !isAnimationEnd)
                                return true;

                        var nextState = Player.Input.MoveDir.sqrMagnitude > MOVE_THRESHOLD
                                ? PlayerState.MOVE : PlayerState.IDLE;
                        Player.ChangeState(nextState);
                        return false;
                }
                public override void Exit()
                {
                        if (_isWeaknessSlash)
                                Player.Attack.StopAttack();
                        _isWeaknessSlash = false;
                        base.Exit();
                        
                        Player.Mover.SetCanMove(true);
                }
        }
}