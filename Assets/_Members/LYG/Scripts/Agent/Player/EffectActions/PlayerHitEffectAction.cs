using System.Collections;
using _Members.All._GameModule;
using _Members.All._Interface;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerHitEffectAction", menuName = "Player/Effect/Hit", order = 0)]
        public class PlayerHitEffectAction : PlayerEffectAction
        {
                [SerializeField] private float invincibleTimeWhenTakeDamage;
                [SerializeField] private float kbForce;
                [SerializeField] private float cantMoveTimeAfterTakeDamage;
                [SerializeField] private AnimationCurve vIntensityCurve;
                [SerializeField] private Material hitMaterial;

                private float _hitMaterialTime;
                private float _vIntensityTime;
                
                public override void Execute(IEffectModule module)
                {
                        base.Execute(module);
                        
                        HitEffect();
                }

                public override void OnUpdate()
                {
                        if (playerEffect == null || hitMaterial == null)
                                return;
                        
                        _vIntensityTime += Time.deltaTime;
                        _hitMaterialTime -= Time.deltaTime;
                        if (_hitMaterialTime <= 0f && playerEffect.CurMaterial == hitMaterial)
                                playerEffect.CurMaterial = playerEffect.OriginMaterial;
                                
                        playerEffect.chromaticAberration.intensity.value = vIntensityCurve.Evaluate(_vIntensityTime);
                }

                private void HitEffect()
                {
                        playerEffect.Health.InvincibleTime = invincibleTimeWhenTakeDamage;
                        _hitMaterialTime = invincibleTimeWhenTakeDamage;
                        playerEffect.CurMaterial = hitMaterial;
                        playerEffect.CameraMove.Invoke("GenerateImpulse", 0f);
                        int dir = (playerEffect.Attacker.transform.position - playerEffect.transform.position).x >= 0.0001f ? 1 : -1;
                        playerEffect.Renderer.SetParam("MoveX", dir);
                        playerEffect.Owner.GetModule<IMover>().AddForce(Vector2.right * dir, kbForce, cantMoveTimeAfterTakeDamage);
                        _vIntensityTime = 0f;
                }

        }
}