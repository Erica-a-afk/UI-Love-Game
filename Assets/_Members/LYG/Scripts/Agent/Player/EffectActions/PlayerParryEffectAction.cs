using _Members.LYG.Scripts.Agent.Module;
using Cysharp.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerParryEffectAction", menuName = "Player/Effect/Parry", order = 5)]
        public class PlayerParryEffectAction : PlayerEffectAction
        {
                [SerializeField] private GameObject particle;
                [SerializeField] private AnimationCurve slowMotionCurve = new AnimationCurve();
                [SerializeField] private AnimationCurve cameraZoomCurve = new AnimationCurve();

                private int _slowMotionVersion;
                private bool _ownsSlowMotion;
                private float _previousTimeScale;
                private float _lastAppliedTimeScale;
                private bool _timeScaleRestored;
                private CinemachineCamera _pulseCamera;
                private CinemachineCameraOffset _cameraOffset;
                private GameObject _particle;

                public override void Execute(IEffectModule module)
                {
                        base.Execute(module);
                        if (!playerEffect || !playerEffect.Health)
                                return;

                        EndEffect();
                        // 이전 슬로우를 복구한 뒤 새 연출의 기준 시간을 저장합니다.
                        playerEffect.EndEffect(PlayerEffectType.WeaknessSlash);
                        playerEffect.EndEffect(PlayerEffectType.Hit);
                        StartSlowMotion();
                        if (!particle)
                                return;

                        var damage = playerEffect.Health.TrierDamageData;
                        Vector2 point = damage.AttackPoint;
                        Vector2 direction = damage.Attacker
                                ? (Vector2)damage.Attacker.transform.position - point
                                : Vector2.zero;
                        if (direction.sqrMagnitude < 0.0001f && damage.Attacker)
                                direction = damage.Attacker.transform.position - playerEffect.transform.position;
                        var source = playerEffect.Renderer?.SRenderer;
                        if (direction.sqrMagnitude < 0.0001f)
                                direction = source && source.flipX ? Vector2.left : Vector2.right;

                        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                        var position = new Vector3(point.x, point.y, source ? source.transform.position.z : playerEffect.transform.position.z);
                        _particle = Instantiate(particle, position, Quaternion.Euler(0f, 0f, angle));
                        if (_particle.scene != playerEffect.gameObject.scene)
                                SceneManager.MoveGameObjectToScene(_particle, playerEffect.gameObject.scene);
                        if (!source)
                                return;
                        foreach (var renderer in _particle.GetComponentsInChildren<ParticleSystemRenderer>())
                        {
                                renderer.sortingLayerID = source.sortingLayerID;
                                renderer.sortingOrder = source.sortingOrder + 20 + renderer.sortingOrder;
                        }
                }

                private void StartSlowMotion()
                {
                        AnimationCurve curve = slowMotionCurve;
                        if (Time.timeScale <= 0f || curve == null || curve.length == 0)
                                return;
                        float duration = curve[curve.length - 1].time;
                        if (duration <= 0f)
                                return;
                        if (!_ownsSlowMotion)
                                _previousTimeScale = Time.timeScale;
                        _ownsSlowMotion = true;
                        _timeScaleRestored = false;
                        int version = ++_slowMotionVersion;
                        BeginCameraPulse();
                        ApplyTimeScale(_previousTimeScale * Mathf.Clamp(1f - curve.Evaluate(0f), 0.01f, 1f));
                        RunSlowMotion(version, curve, duration).Forget();
                }

                private async UniTask RunSlowMotion(int version, AnimationCurve curve, float duration)
                {
                        float elapsed = 0f;
                        float zoomDuration = cameraZoomCurve != null && cameraZoomCurve.length > 0
                                ? Mathf.Max(0f, cameraZoomCurve[cameraZoomCurve.length - 1].time) : 0f;
                        float totalDuration = Mathf.Max(duration, zoomDuration);
                        try
                        {
                                while (_ownsSlowMotion && version == _slowMotionVersion)
                                {
                                        await UniTask.NextFrame(PlayerLoopTiming.LastPostLateUpdate);
                                        if (!_ownsSlowMotion || version != _slowMotionVersion)
                                                return;
                                        if (!Application.isPlaying || !playerEffect || !playerEffect.isActiveAndEnabled)
                                                return;
                                        if (Time.timeScale <= 0f)
                                                continue;

                                        elapsed += UDTime.Timer;
                                        if (elapsed >= duration)
                                        {
                                                if (!_timeScaleRestored)
                                                {
                                                        ApplyTimeScale(_previousTimeScale);
                                                        _timeScaleRestored = true;
                                                }
                                        }
                                        else
                                                ApplyTimeScale(_previousTimeScale *
                                                        Mathf.Clamp(1f - curve.Evaluate(elapsed), 0.01f, 1f));
                                        UpdateCameraPulse(elapsed, zoomDuration);
                                        if (elapsed >= totalDuration)
                                                return;
                                }
                        }
                        finally
                        {
                                if (version == _slowMotionVersion)
                                        EndEffect();
                        }
                }

                private void ApplyTimeScale(float value)
                {
                        _lastAppliedTimeScale = value;
                        Time.timeScale = value;
                }

                private void BeginCameraPulse()
                {
                        Camera output = playerEffect.MainCam;
                        var brain = output ? output.GetComponent<CinemachineBrain>() : null;
                        var camera = brain ? brain.ActiveVirtualCamera as CinemachineCamera : null;
                        if (!camera || output.orthographic)
                        {
                                ReleaseCameraPulse();
                                return;
                        }
                        if (_pulseCamera != camera || !_cameraOffset)
                        {
                                ReleaseCameraPulse();
                                _pulseCamera = camera;
                                _cameraOffset = camera.gameObject.AddComponent<CinemachineCameraOffset>();
                                _cameraOffset.hideFlags = HideFlags.DontSave;
                                _cameraOffset.ApplyAfter = CinemachineCore.Stage.Finalize;
                        }
                }

                private void UpdateCameraPulse(float elapsed, float duration)
                {
                        if (!_cameraOffset || !_pulseCamera)
                                return;
                        if (elapsed >= duration || cameraZoomCurve == null || cameraZoomCurve.length == 0)
                        {
                                _cameraOffset.Offset = Vector3.zero;
                                return;
                        }
                        float scale = Mathf.Clamp(cameraZoomCurve.Evaluate(elapsed), 1f, 1.25f);
                        Vector3 forward = _pulseCamera.State.RawOrientation * Vector3.forward;
                        float depth = Vector3.Dot(playerEffect.transform.position - _pulseCamera.State.RawPosition, forward);
                        float near = Mathf.Max(0.01f, _pulseCamera.Lens.NearClipPlane + 0.01f);
                        float offset = depth > near ? Mathf.Clamp(depth * (1f - 1f / scale), 0f, depth - near) : 0f;
                        _cameraOffset.Offset = Vector3.forward * offset;
                }

                private void ReleaseCameraPulse()
                {
                        if (_cameraOffset)
                        {
                                _cameraOffset.Offset = Vector3.zero;
                                _cameraOffset.enabled = false;
                                Destroy(_cameraOffset);
                        }
                        _cameraOffset = null;
                        _pulseCamera = null;
                }

                public override void EndEffect()
                {
                        ++_slowMotionVersion;
                        ReleaseCameraPulse();
                        if (_particle != null)
                        {
                                _particle.SetActive(false);
                                Destroy(_particle);
                                _particle = null;
                        }
                        if (!_ownsSlowMotion)
                                return;
                        _ownsSlowMotion = false;
                        if (!_timeScaleRestored && Mathf.Approximately(Time.timeScale, _lastAppliedTimeScale))
                                Time.timeScale = _previousTimeScale;
                }

                private void OnDisable()
                {
                        EndEffect();
                }
        }
}
