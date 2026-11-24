using System;
using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerWalkEffectAction", menuName = "Player/Effect/Walk", order = 2)]
        public class PlayerWalkEffectAction : PlayerEffectAction
        {
                [SerializeField] private GameObject walkParticle;
                [SerializeField] private Vector2 summonOffset;

                private GameObject _particle;

                public override void Execute(IEffectModule module)
                {
                        base.Execute(module);
                        
                        if(_particle == null)
                        {
                                _particle = Instantiate(walkParticle, playerEffect.transform);
                                _particle.transform.position = playerEffect.transform.position + (Vector3)summonOffset;
                        }

                        if (_particle == null)
                                return;
                        
                        _particle.SetActive(true);
                }

                public override void EndEffect()
                {
                        base.EndEffect();

                        if (_particle == null)
                                return;
                        
                        _particle.SetActive(false);
                }
        }
}