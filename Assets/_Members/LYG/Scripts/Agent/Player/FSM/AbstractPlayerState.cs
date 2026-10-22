using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class AbstractPlayerState: AbstractState
        {
                protected PlayerController Player { get; private set; }

                protected bool isAnimationEnd;
                protected const float MOVE_THRESHOLD = 0.001f;

                public AbstractPlayerState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                        Player = owner.GetComponent<PlayerController>();
                        Debug.Assert(Player != null, "PlayerController가 null입니다. 플레이어 상태는 반드시 플레이어의 자식이어야 합니다.");
            
                }

                public override void Enter()
                {
                        //Player.Renderer.PlayAnimation(StateSO.animHash.HashValue);
                        //Player.Renderer.OnAnimationEndHandled += OnAnimationEnd;
                        isAnimationEnd = false;
                }

                public override void Exit()
                {
                        base.Exit();
                        //Player.Renderer.OnAnimationEndHandled -= OnAnimationEnd;
                }

                public virtual void OnAnimationEnd()
                {
                        isAnimationEnd = true;
                }
        }
}