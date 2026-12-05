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

                private Vector3 _originRotate;

                public Vector3 GetRotate
                {
                        get
                        {
                                if (_particle == null)
                                        return Vector3.zero;
                                
                                bool isZMinus = _particle.transform.lossyScale.z < -0.0001f;
                                return new Vector3(isZMinus ? _originRotate.x * -1 : _originRotate.x, _originRotate.y, _originRotate.z);
                        }
                }

                public override void Execute(IEffectModule module)
                {
                        base.Execute(module);
                        
                        if(_particle == null)
                        {
                                _particle = Instantiate(walkParticle, playerEffect.transform);
                                _originRotate = _particle.transform.localRotation.eulerAngles;
                                _particle.transform.position = playerEffect.transform.position + (Vector3)summonOffset;
                        }
                        
                        if (_particle.activeSelf)
                                return;

                        if (_particle == null)
                                return;
                        
                        _particle.SetActive(true);
                        _particle.GetComponent<ParticleSystem>().Play();
                }

                public override void OnUpdate()
                {
                        base.OnUpdate();

                        if (_particle == null)
                                return;

                        var lR = _particle.transform.localRotation;
                        lR.eulerAngles = GetRotate;
                        _particle.transform.localRotation = lR;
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