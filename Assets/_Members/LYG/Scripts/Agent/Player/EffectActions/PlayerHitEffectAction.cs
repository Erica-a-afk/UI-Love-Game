using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Module;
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
                private float _previousTimeScale;

                private bool _isPlaying;
                private bool _isHitStop;
                private bool wasStopScreenZoom;

                public override void Execute(IEffectModule module)
                {
                        base.Execute(module);

                        if (playerEffect == null)
                                return;

                        EndEffect();
                        // 이전 슬로우를 복구한 뒤 새 연출의 기준 시간을 저장합니다.
                        playerEffect.EndEffect(PlayerEffectType.WeaknessSlash);
                        playerEffect.EndEffect(PlayerEffectType.Parry);
                        HitEffect();
                }

                public override void OnUpdate()
                {
                        if (!_isPlaying)
                                return;

                        if (playerEffect == null || !playerEffect.isActiveAndEnabled)
                        {
                                EndEffect();
                                return;
                        }

                        if (Time.timeScale <= 0f)
                                return;

                        _vIntensityTime += Time.deltaTime;
                        _hitMaterialTime -= Time.deltaTime;

                        if (_isHitStop)
                        {
                                _hitStopTime += UDTime.Timer;
                                if (_hitStopTime >= GetDuration(hitStopCurve))
                                        EndHitStop();
                                else
                                {
                                        _hitTimeScale = _previousTimeScale * Mathf.Clamp(hitStopCurve.Evaluate(_hitStopTime), 0.001f, 1f);
                                        Time.timeScale = _hitTimeScale;
                                }
                        }

                        if (_hitMaterialTime <= 0f && hitMaterial != null && playerEffect.CurMaterial == hitMaterial)
                                playerEffect.CurMaterial = playerEffect.OriginMaterial;

                        if (playerEffect.chromaticAberration != null && vIntensityCurve != null && vIntensityCurve.length > 0)
                                playerEffect.chromaticAberration.intensity.value = vIntensityCurve.Evaluate(_vIntensityTime);

                        if (!_isHitStop && _hitMaterialTime <= 0f && _vIntensityTime >= GetDuration(vIntensityCurve))
                                EndEffect();
                }

                private void HitEffect()
                {
                        _isPlaying = true;
                        _previousTimeScale = Time.timeScale;
                        _hitTimeScale = Time.timeScale;
                        _isHitStop = Time.timeScale > 0f && GetDuration(hitStopCurve) > 0f;
                        wasStopScreenZoom = playerEffect.StopScreenZoom;
                        if (_isHitStop)
                                playerEffect.StopScreenZoom = true;

                        playerEffect.Health.InvincibleTime = invincibleTimeWhenTakeDamage;
                        _hitMaterialTime = invincibleTimeWhenTakeDamage;
                        if (hitMaterial != null)
                                playerEffect.CurMaterial = hitMaterial;

                        playerEffect.CameraMove.Invoke("GenerateImpulse", 0f);
                        var dir = playerEffect.Health.LastDamageData.AttackPoint.x >= 0.0001f ? 1 : -1;
                        playerEffect.Renderer.SetParam("MoveX", dir);
                        Debug.Log(dir > 0.1f ? "오른쪽" : "왼쪽");
                        playerEffect.Owner.GetModule<IMover>().AddForce(Vector2.right * dir, kbForce, cantMoveTimeAfterTakeDamage);
                        _vIntensityTime = 0f;
                        _hitStopTime = 0f;
                }

                private void EndHitStop()
                {
                        if (!_isHitStop)
                                return;

                        _isHitStop = false;
                        if (Mathf.Approximately(Time.timeScale, _hitTimeScale))
                                Time.timeScale = _previousTimeScale;

                        if (playerEffect != null)
                                playerEffect.StopScreenZoom = wasStopScreenZoom;
                }

                public override void EndEffect()
                {
                        if (!_isPlaying)
                                return;

                        _isPlaying = false;
                        EndHitStop();
                        if (playerEffect == null)
                                return;

                        if (hitMaterial != null && playerEffect.CurMaterial == hitMaterial)
                                playerEffect.CurMaterial = playerEffect.OriginMaterial;

                        if (playerEffect.chromaticAberration != null && vIntensityCurve != null && vIntensityCurve.length > 0)
                                playerEffect.chromaticAberration.intensity.value = vIntensityCurve.Evaluate(GetDuration(vIntensityCurve));
                }

                private void OnDisable()
                {
                        EndEffect();
                }

                private float GetDuration(AnimationCurve curve)
                {
                        return curve != null && curve.length > 0 ? Mathf.Max(0f, curve[curve.length - 1].time) : 0f;
                }
        }
}
