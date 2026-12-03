using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerParryEffectAction", menuName = "Player/Effect/Parry", order = 5)]
        public class PlayerParryEffectAction : PlayerEffectAction
        {
                [SerializeField] private GameObject particle;
                
                public override void Execute(IEffectModule module)
                {
                        base.Execute(module);
                        
                        ParryEffect();
                }

                private void ParryEffect()
                {
                        
                        GameObject  go = Instantiate(particle, playerEffect.transform);
                        go.transform.position = playerEffect.transform.position;
                }
        }
}