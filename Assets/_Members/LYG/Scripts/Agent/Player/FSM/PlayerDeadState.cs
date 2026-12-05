using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerDeadState : AbstractPlayerState
        {
                private bool _isEffectUsed = false;
                
                public PlayerDeadState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        
                        _isEffectUsed = false;
                }

                protected override bool OnUpdate()
                {
                        base.OnUpdate();
                        
                        if( !_isEffectUsed)
                        {
                                Player.StopInput();
                                _isEffectUsed = true;
                                Player.Effecter.Execute(PlayerEffectType.Dead);
                                return true;
                        }

                        return false;
                }
        }
}