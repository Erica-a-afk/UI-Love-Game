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

                [Tooltip("최대 줌 배율에 도달하는 실제 시간(초)")]
                [SerializeField, Min(0f)] private float cameraZoomDuration = 0.65f;

                private static readonly int EffectStrength = Shader.PropertyToID("_EffectStrength");
                private PlayerEffectModule _playerEffect;
                private Tween _glitchTween;
                private Tween _outlineTween;
                private CinemachineCamera _zoomCamera;
                private CinemachineCameraOffset _cameraOffset;
                private Transform _focusTarget;
                private Transform _previousFollow;
                private CinemachineFollow _follow;
                private Vector3 _previousFollowOffset;
                private bool _holdingCamera;
                private float _zoomPeakTime;
                private float _zoomPeakValue;
                private bool _isPlaying;
                private bool _deathEffectPlayed;
                private bool _previousStopZoom;
                private float _previousTimeScale;
                private float _lastAppliedTimeScale;
                private float _elapsed;
                private float _duration;

                [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
                private static void ResetPlaybackForNewSession()
                {
                        foreach (var action in Resources.FindObjectsOfTypeAll<PlayerDeadEffectAction>())
                        {
                                action._isPlaying = false;
                                action.EndEffect();
                                action._deathEffectPlayed = false;
                                action._playerEffect = null;
                                action.effectModule = null;
                                action._elapsed = 0f;
                                action._duration = 0f;
                        }
                }
                public override void Execute(IEffectModule module)
                {
                        var player = module as PlayerEffectModule;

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

                        _duration = GetDuration(slowMotionCurve);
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
                        if (!_isPlaying && !_holdingCamera)
                                return;
                        if (!_playerEffect || !_playerEffect.isActiveAndEnabled
                            || (_deathEffectPlayed && !_playerEffect.Health.IsDead))
                        {
                                EndEffect();
                                _deathEffectPlayed = false;
                                return;
                        }

                        if (_isPlaying && !Mathf.Approximately(Time.timeScale, _lastAppliedTimeScale))
                                EndSlowMotion();

                        _elapsed += UDTime.Timer;
                        if (_isPlaying)
                        {
                                if (_elapsed >= _duration)
                                        EndSlowMotion();
                                else
                                        UpdateMotion();
                        }
                        UpdateCameraZoom();
                }
                private void UpdateMotion()
                {
                        float scale = _elapsed < GetDuration(slowMotionCurve)
                                ? Mathf.Clamp(slowMotionCurve.Evaluate(_elapsed), 0.01f, 1f) : 1f;
                        _lastAppliedTimeScale = _previousTimeScale * scale;
                        Time.timeScale = _lastAppliedTimeScale;
                }

                private void UpdateCameraZoom()
                {
                        if (!_holdingCamera || !_cameraOffset || !_zoomCamera || !_focusTarget)
                                return;

                        _focusTarget.position = _playerEffect.Renderer.SRenderer.bounds.center;
                        // 기존 곡선의 최대 줌에 도달한 뒤 그 배율을 유지한다.
                        float progress = cameraZoomDuration > 0f ? Mathf.Clamp01(_elapsed / cameraZoomDuration) : 1f;
                        float zoom = _zoomPeakTime > 0f
                                ? Mathf.Clamp(cameraZoomCurve.Evaluate(_zoomPeakTime * progress), 1f, 2f)
                                : _zoomPeakValue;
                        Vector3 forward = _zoomCamera.State.RawOrientation * Vector3.forward;
                        float depth = Vector3.Dot(_focusTarget.position - _zoomCamera.State.RawPosition, forward);
                        float near = Mathf.Max(0.01f, _zoomCamera.Lens.NearClipPlane + 0.01f);
                        float offset = depth > near ? Mathf.Clamp(depth * (1f - 1f / zoom), 0f, depth - near) : 0f;
                        _cameraOffset.Offset = Vector3.forward * offset;
                }

                private void BeginCameraZoom()
                {
                        Camera output = _playerEffect.MainCam;
                        var brain = output ? output.GetComponent<CinemachineBrain>() : null;
                        _zoomCamera = brain ? brain.ActiveVirtualCamera as CinemachineCamera : null;
                        if (!_zoomCamera || output.orthographic)
                                return;

                        _zoomPeakTime = 0f;
                        _zoomPeakValue = 1f;
                        if (cameraZoomCurve != null)
                        {
                                foreach (var key in cameraZoomCurve.keys)
                                {
                                        if (key.value <= _zoomPeakValue)
                                                continue;
                                        _zoomPeakValue = Mathf.Clamp(key.value, 1f, 2f);
                                        _zoomPeakTime = key.time;
                                }
                        }

                        _previousFollow = _zoomCamera.Follow;
                        _follow = _zoomCamera.GetComponent<CinemachineFollow>();
                        if (_follow)
                        {
                                _previousFollowOffset = _follow.FollowOffset;
                                _follow.FollowOffset = new Vector3(0f, 0f, _previousFollowOffset.z);
                        }
                        _focusTarget = new GameObject("Death Camera Focus").transform;
                        _focusTarget.gameObject.hideFlags = HideFlags.DontSave;
                        _focusTarget.position = _playerEffect.Renderer.SRenderer.bounds.center;
                        _zoomCamera.Follow = _focusTarget;
                        _holdingCamera = true;
                        _cameraOffset = _zoomCamera.gameObject.AddComponent<CinemachineCameraOffset>();
                        _cameraOffset.hideFlags = HideFlags.DontSave;
                        _cameraOffset.ApplyAfter = CinemachineCore.Stage.Finalize;
                        UpdateCameraZoom();
                }

                private void EndSlowMotion()
                {
                        if (!_isPlaying)
                                return;
                        _isPlaying = false;
                        if (Mathf.Approximately(Time.timeScale, _lastAppliedTimeScale))
                                Time.timeScale = _previousTimeScale;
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
                        EndSlowMotion();
                        if (_cameraOffset)
                        {
                                _cameraOffset.Offset = Vector3.zero;
                                _cameraOffset.enabled = false;
                                Destroy(_cameraOffset);
                        }
                        _cameraOffset = null;
                        if (_zoomCamera && _zoomCamera.Follow == _focusTarget)
                                _zoomCamera.Follow = _previousFollow;
                        if (_focusTarget)
                                Destroy(_focusTarget.gameObject);
                        if (_follow)
                                _follow.FollowOffset = _previousFollowOffset;
                        _follow = null;
                        _focusTarget = null;
                        _previousFollow = null;
                        _zoomCamera = null;
                        _holdingCamera = false;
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


