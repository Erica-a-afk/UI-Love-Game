using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerHitState : AbstractPlayerState
        {
                public PlayerHitState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                protected override bool OnUpdate()
                {
                        if (!Player.Health.IsInvincible)
                        {
                                Player.ChangeState(PlayerState.IDLE);
                                return false;
                        }

                        return true;
                }
        }
}