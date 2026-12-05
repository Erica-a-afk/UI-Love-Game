using _Members.LYG.Scripts.Agent.Module;
using _Members.LYG.Scripts.Agent.Player.Module;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerDeadEffectAction", menuName = "Player/Effect/Dead")]
        public class PlayerDeadEffectAction : EffectAction
        {
                [SerializeField] private Material glitchMaterial;
                [SerializeField] private Material outlineMaterial;
                [Tooltip("X: 실제 경과 시간(초), Y: 기존 시간 배율에 곱할 값")]
                [SerializeField] private AnimationCurve slowMotionCurve = new AnimationCurve(
                        new Keyframe(0f, 1f, 0f, -42f),
                        new Keyframe(0.022f, 0.045f, 0f, 0f),
                        new Keyframe(0.11f, 0.07f, 0.4f, 0.4f),
                        new Keyframe(0.27f, 0.12f, 0.45f, 0.45f),
                        new Keyframe(0.46f, 0.38f, 2f, 2f),
                        new Keyframe(0.68f, 0.82f, 1.4f, 1.4f),
                        new Keyframe(0.86f, 1f, 0f, 0f))
                { preWrapMode = WrapMode.ClampForever, postWrapMode = WrapMode.ClampForever };
                [Tooltip("X: 실제 경과 시간(초), Y: 줌 배율. 1은 원래 거리")]
                [SerializeField] private AnimationCurve cameraZoomCurve = new AnimationCurve(
                        new Keyframe(0f, 1f, 0f, 4f),
                        new Keyframe(0.06f, 1.14f, 2f, 2f),
                        new Keyframe(0.12f, 1.22f, 0f, 0f),
                        new Keyframe(0.24f, 1.19f, -0.25f, -0.25f),
                        new Keyframe(0.42f, 1.14f, -0.45f, -0.45f),
                        new Keyframe(0.68f, 1.035f, -0.35f, -0.35f),
                        new Keyframe(0.96f, 1f, 0f, 0f))
                { preWrapMode = WrapMode.ClampForever, postWrapMode = WrapMode.ClampForever };

                private static readonly int EffectStrength = Shader.PropertyToID("_EffectStrength");
                private PlayerEffectModule _playerEffect;
                private Tween _glitchTween;
                private Tween _outlineTween;
                private CinemachineCamera _zoomCamera;
                private CinemachineCameraOffset _cameraOffset;
                private bool _isPlaying;
                private bool _deathEffectPlayed;
                private bool _previousStopZoom;
                private float _previousTimeScale;
                private float _lastAppliedTimeScale;
                private float _elapsed;
                private float _duration;

                public override void Execute(IEffectModule module)
                {
                        var player = module as PlayerEffectModule;
                        if (_deathEffectPlayed && _playerEffect == player && player && player.Health && player.Health.IsDead)
                                return;

                        EndEffect();
                        base.Execute(module);
                        _playerEffect = player;
                        _deathEffectPlayed = player && player.Health && player.Health.IsDead;
                        if (_playerEffect)
                        {
                                _playerEffect.EndEffect(PlayerEffectType.Hit);
                                _playerEffect.EndEffect(PlayerEffectType.Parry);
                        }

                        _glitchTween = EnableEffect(glitchMaterial, nameof(glitchMaterial));
                        _outlineTween = EnableEffect(outlineMaterial, nameof(outlineMaterial));
                        if (!_playerEffect || Time.timeScale <= 0f)
                                return;

                        _duration = Mathf.Max(GetDuration(slowMotionCurve), GetDuration(cameraZoomCurve));
                        if (_duration <= 0f)
                                return;

                        _previousTimeScale = Time.timeScale;
                        _lastAppliedTimeScale = Time.timeScale;
                        _previousStopZoom = _playerEffect.StopScreenZoom;
                        _playerEffect.StopScreenZoom = true;
                        _elapsed = 0f;
                        _isPlaying = true;
                        BeginCameraZoom();
                        UpdateMotion();
                }

                public override void OnUpdate()
                {
                        if (_deathEffectPlayed && _playerEffect && _playerEffect.Health && !_playerEffect.Health.IsDead)
                                _deathEffectPlayed = false;

                        if (!_isPlaying)
                                return;
                        if (!_playerEffect || !_playerEffect.isActiveAndEnabled)
                        {
                                EndEffect();
                                return;
                        }
                        if (!Mathf.Approximately(Time.timeScale, _lastAppliedTimeScale))
                        {
                                EndEffect();
                                return;
                        }

                        _elapsed += UDTime.Timer;
                        if (_elapsed >= _duration)
                        {
                                EndMotion();
                                return;
                        }
                        UpdateMotion();
                }

                private void UpdateMotion()
                {
                        float scale = _elapsed < GetDuration(slowMotionCurve)
                                ? Mathf.Clamp(slowMotionCurve.Evaluate(_elapsed), 0.01f, 1f) : 1f;
                        _lastAppliedTimeScale = _previousTimeScale * scale;
                        Time.timeScale = _lastAppliedTimeScale;
                        if (!_cameraOffset || !_zoomCamera)
                                return;

                        float zoom = _elapsed < GetDuration(cameraZoomCurve)
                                ? Mathf.Clamp(cameraZoomCurve.Evaluate(_elapsed), 1f, 2f) : 1f;
                        Vector3 forward = _zoomCamera.State.RawOrientation * Vector3.forward;
                        float depth = Vector3.Dot(_playerEffect.transform.position - _zoomCamera.State.RawPosition, forward);
                        float near = Mathf.Max(0.01f, _zoomCamera.Lens.NearClipPlane + 0.01f);
                        float offset = depth > near ? Mathf.Clamp(depth * (1f - 1f / zoom), 0f, depth - near) : 0f;
                        _cameraOffset.Offset = Vector3.forward * offset;
                }

                private void BeginCameraZoom()
                {
                        (_playerEffect.Owner as PlayerController).g.Targets[1].Weight = 10000;
                        Camera output = _playerEffect.MainCam;
                        var brain = output ? output.GetComponent<CinemachineBrain>() : null;
                        _zoomCamera = brain ? brain.ActiveVirtualCamera as CinemachineCamera : null;
                        if (!_zoomCamera || output.orthographic)
                                return;

                        _cameraOffset = _zoomCamera.gameObject.AddComponent<CinemachineCameraOffset>();
                        _cameraOffset.hideFlags = HideFlags.DontSave;
                        _cameraOffset.ApplyAfter = CinemachineCore.Stage.Finalize;
                }

                private Tween EnableEffect(Material material, string fieldName)
                {
                        if (material == null || !material.HasProperty(EffectStrength))
                        {
                                Debug.LogWarning($"{name}: {fieldName}에 _EffectStrength가 있는 필터 머티리얼을 연결해주세요.", this);
                                return null;
                        }

                        return material.DOFloat(1f, EffectStrength, 0.6f).SetUpdate(true);
                }

                private void EndMotion()
                {
                        if (_cameraOffset)
                        {
                                _cameraOffset.Offset = Vector3.zero;
                                _cameraOffset.enabled = false;
                                Destroy(_cameraOffset);
                        }
                        _cameraOffset = null;
                        _zoomCamera = null;
                        if (!_isPlaying)
                                return;

                        _isPlaying = false;
                        if (Mathf.Approximately(Time.timeScale, _lastAppliedTimeScale))
                                Time.timeScale = _previousTimeScale;
                        if (_playerEffect)
                                _playerEffect.StopScreenZoom = _previousStopZoom;
                }

                public override void EndEffect()
                {
                        _glitchTween?.Kill();
                        _outlineTween?.Kill();
                        _glitchTween = null;
                        _outlineTween = null;
                        EndMotion();
                }

                private void OnDisable()
                {
                        EndEffect();
                        _deathEffectPlayed = false;
                }

                private static float GetDuration(AnimationCurve curve)
                {
                        return curve != null && curve.length > 0 ? Mathf.Max(0f, curve[curve.length - 1].time) : 0f;
                }
        }
}


