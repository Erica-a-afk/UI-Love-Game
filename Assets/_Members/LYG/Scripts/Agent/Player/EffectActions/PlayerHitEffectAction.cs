using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Module;
using CsvHelper.Configuration.Attributes;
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
                [SerializeField] private AnimationCurve hitStopCurve;

                private float _hitMaterialTime;
                private float _vIntensityTime;
                private float _hitStopTime;

                private float _hitTimeScale;

                private bool wasStopScreenZoom;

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
                        _hitStopTime += Time.unscaledDeltaTime;
                        _hitTimeScale = Mathf.Clamp(hitStopCurve.Evaluate(_hitStopTime), 0.001f, 1f);
                        Time.timeScale = _hitTimeScale;
                        if (_hitMaterialTime <= 0f && playerEffect.CurMaterial == hitMaterial)
                                playerEffect.CurMaterial = playerEffect.OriginMaterial;
                        
                        if(wasStopScreenZoom && _hitStopTime >= hitStopCurve.keys[hitStopCurve.length -1].time)
                        {
                                wasStopScreenZoom = false;
                                playerEffect.StopScreenZoom = false;
                                
                        }

                        playerEffect.chromaticAberration.intensity.value = vIntensityCurve.Evaluate(_vIntensityTime);
                }

                private void HitEffect()
                {
                        wasStopScreenZoom = true;
                        playerEffect.StopScreenZoom = true;
                        playerEffect.Health.InvincibleTime = invincibleTimeWhenTakeDamage;
                        _hitMaterialTime = invincibleTimeWhenTakeDamage;
                        playerEffect.CurMaterial = hitMaterial;
                        playerEffect.CameraMove.Invoke("GenerateImpulse", 0f);
                        var dir = (playerEffect.Attacker.transform.position - playerEffect.transform.position).x >= 0.0001f ? 1 : -1;
                        playerEffect.Renderer.SetParam("MoveX", dir);
                        playerEffect.Owner.GetModule<IMover>().AddForce(Vector2.right * dir, kbForce, cantMoveTimeAfterTakeDamage);
                        _vIntensityTime = 0f;
                        _hitStopTime = 0f;
                }
        }
}