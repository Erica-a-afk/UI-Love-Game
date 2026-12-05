using _Members.LYG.Scripts.Agent.Module;
using _Members.LYG.Scripts.Agent.Player.Module;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerWeaknessSlashEffectAction", menuName = "Player/Effect/WeaknessSlash", order = 1)]
        public class PlayerWeaknessSlashEffectAction : PlayerEffectAction
        {
                [SerializeField] private AnimationCurve slowMotionCurve = new AnimationCurve(
                        new Keyframe(0f, 1f, 0f, -45f), new Keyframe(0.02f, 0.06f, 0f, 0f),
                        new Keyframe(0.1f, 0.08f, 0.4f, 0.4f), new Keyframe(0.23f, 0.4f, 3f, 3f),
                        new Keyframe(0.44f, 1f, 0f, 0f));
                [SerializeField] private AnimationCurve cameraZoomCurve = new AnimationCurve(
                        new Keyframe(0f, 1f, 0f, 4f), new Keyframe(0.07f, 1.18f, 0f, 0f),
                        new Keyframe(0.22f, 1.12f, -0.5f, -0.5f), new Keyframe(0.5f, 1f, 0f, 0f));
                [SerializeField, Min(0.05f)] private float slashDuration = 0.28f;
                [SerializeField, Min(0.1f)] private float slashLength = 4.5f;
                [SerializeField, Min(0.01f)] private float slashWidth = 0.16f;
                [SerializeField] private Color slashColor = new Color(1f, 0.025f, 0.08f, 1f);
                [SerializeField, Min(0f)] private float monochromeDuration = 0.18f;

                private bool _isPlaying;
                private bool _previousStopZoom;
                private float _previousTimeScale;
                private float _lastAppliedTimeScale;
                private float _elapsed;
                private float _duration;
                private PlayerHealthModule _health;
                private CinemachineCamera _camera;
                private CinemachineCameraOffset _cameraOffset;
                private GameObject _root;
                private LineRenderer _redLine;
                private LineRenderer _whiteLine;
                private Material _lineMaterial;
                private Volume _volume;
                private VolumeProfile _profile;
                private Vector3 _point;
                private Vector3 _direction;

                public override void Execute(IEffectModule module)
                {
                        EndEffect();
                        base.Execute(module);
                        playerEffect = module as PlayerEffectModule;
                        if (!playerEffect || !playerEffect.Health || playerEffect.Health.IsDead || Time.timeScale <= 0f)
                                return;

                        playerEffect.EndEffect(PlayerEffectType.Hit);
                        playerEffect.EndEffect(PlayerEffectType.Parry);
                        var attack = playerEffect.Owner.GetModule<PlayerAttackModule>();
                        _point = attack.WeaknessSlashPoint;
                        _point.z = playerEffect.Renderer?.SRenderer
                                ? playerEffect.Renderer.SRenderer.transform.position.z : playerEffect.transform.position.z;
                        _direction = attack.WeaknessSlashDirection.sqrMagnitude > 0.001f
                                ? (Vector3)attack.WeaknessSlashDirection.normalized : Vector3.right;
                        _previousTimeScale = Time.timeScale;
                        _lastAppliedTimeScale = Time.timeScale;
                        _previousStopZoom = playerEffect.StopScreenZoom;
                        playerEffect.StopScreenZoom = true;
                        _health = playerEffect.Health;
                        _health.OnHealthZero += EndEffect;
                        _elapsed = 0f;
                        _duration = Mathf.Max(GetDuration(slowMotionCurve), GetDuration(cameraZoomCurve), slashDuration, monochromeDuration);
                        _isPlaying = true;
                        try
                        {
                                CreateSlash();
                                BeginCameraZoom();
                                BeginMonochrome();
                                DrawEffect();
                        }
                        catch
                        {
                                EndEffect();
                                throw;
                        }
                }

                public override void OnUpdate()
                {
                        if (!_isPlaying)
                                return;
                        if (!playerEffect || !playerEffect.isActiveAndEnabled || _health == null || _health.IsDead
                                || !Mathf.Approximately(Time.timeScale, _lastAppliedTimeScale))
                        {
                                EndEffect();
                                return;
                        }

                        _elapsed += UDTime.Timer;
                        if (_elapsed >= _duration)
                        {
                                EndEffect();
                                return;
                        }
                        DrawEffect();
                }

                private void DrawEffect()
                {
                        float scale = _elapsed < GetDuration(slowMotionCurve)
                                ? Mathf.Clamp(slowMotionCurve.Evaluate(_elapsed), 0.01f, 1f) : 1f;
                        _lastAppliedTimeScale = _previousTimeScale * scale;
                        Time.timeScale = _lastAppliedTimeScale;

                        float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.01f, slashDuration));
                        float alpha = (1f - t) * (1f - t);
                        DrawLine(_redLine, slashColor, slashWidth, alpha, t);
                        DrawLine(_whiteLine, Color.white, slashWidth * 0.2f, alpha * Mathf.Clamp01(1f - t * 3f), t);
                        if (_volume)
                                _volume.weight = 1f - Mathf.SmoothStep(0f, 1f, _elapsed / Mathf.Max(0.01f, monochromeDuration));
                        if (!_cameraOffset || !_camera)
                                return;

                        float zoom = _elapsed < GetDuration(cameraZoomCurve)
                                ? Mathf.Clamp(cameraZoomCurve.Evaluate(_elapsed), 1f, 1.5f) : 1f;
                        Vector3 forward = _camera.State.RawOrientation * Vector3.forward;
                        float depth = Vector3.Dot(_point - _camera.State.RawPosition, forward);
                        float near = Mathf.Max(0.01f, _camera.Lens.NearClipPlane + 0.01f);
                        float offset = depth > near ? Mathf.Clamp(depth * (1f - 1f / zoom), 0f, depth - near) : 0f;
                        _cameraOffset.Offset = Vector3.forward * offset;
                }

                private void CreateSlash()
                {
                        _root = new GameObject("Weakness Slash Impact");
                        _root.layer = playerEffect.gameObject.layer;
                        if (playerEffect.gameObject.scene.IsValid() && _root.scene != playerEffect.gameObject.scene)
                                SceneManager.MoveGameObjectToScene(_root, playerEffect.gameObject.scene);
                        var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                        if (!shader)
                        {
                                Debug.LogWarning("WeaknessSlash: Sprite-Unlit-Default 셰이더를 찾을 수 없습니다.", this);
                                return;
                        }
                        _lineMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
                        _redLine = CreateLine("Red slash", 10);
                        _whiteLine = CreateLine("White core", 11);
                }

                private LineRenderer CreateLine(string lineName, int order)
                {
                        var go = new GameObject(lineName);
                        go.transform.SetParent(_root.transform, false);
                        go.layer = _root.layer;
                        var line = go.AddComponent<LineRenderer>();
                        line.sharedMaterial = _lineMaterial;
                        line.useWorldSpace = true;
                        line.positionCount = 5;
                        line.numCapVertices = 0;
                        line.widthCurve = new AnimationCurve(new Keyframe(0f, 0f),
                                new Keyframe(0.2f, 1f), new Keyframe(0.8f, 0.7f), new Keyframe(1f, 0f));
                        var source = playerEffect.Renderer?.SRenderer;
                        if (source)
                        {
                                line.sortingLayerID = source.sortingLayerID;
                                line.sortingOrder = source.sortingOrder + order;
                        }
                        return line;
                }

                private void DrawLine(LineRenderer line, Color color, float width, float alpha, float t)
                {
                        if (!line)
                                return;
                        float length = slashLength * Mathf.Lerp(0.85f, 1.15f, t);
                        for (int i = 0; i < line.positionCount; i++)
                                line.SetPosition(i, _point + _direction * (length * (i / (float)(line.positionCount - 1) - 0.55f)));
                        line.widthMultiplier = width * Mathf.Lerp(1f, 0.15f, t);
                        color.a *= alpha;
                        line.startColor = color;
                        line.endColor = color;
                }

                private void BeginCameraZoom()
                {
                        Camera output = playerEffect.MainCam;
                        var brain = output ? output.GetComponent<CinemachineBrain>() : null;
                        _camera = brain ? brain.ActiveVirtualCamera as CinemachineCamera : null;
                        if (!_camera || output.orthographic)
                                return;
                        _cameraOffset = _camera.gameObject.AddComponent<CinemachineCameraOffset>();
                        _cameraOffset.hideFlags = HideFlags.DontSave;
                        _cameraOffset.ApplyAfter = CinemachineCore.Stage.Finalize;
                }

                private void BeginMonochrome()
                {
                        Camera output = playerEffect.MainCam;
                        var data = output ? output.GetComponent<UniversalAdditionalCameraData>() : null;
                        if (!data || !data.renderPostProcessing || data.volumeLayerMask.value == 0 || monochromeDuration <= 0f)
                                return;
                        var go = new GameObject("Weakness Slash Monochrome");
                        go.transform.SetParent(_root.transform, false);
                        int mask = data.volumeLayerMask.value;
                        for (int layer = 0; layer < 32; layer++)
                        {
                                if ((mask & (1 << layer)) == 0)
                                        continue;
                                go.layer = layer;
                                break;
                        }
                        _profile = CreateInstance<VolumeProfile>();
                        _profile.hideFlags = HideFlags.HideAndDontSave;
                        var color = _profile.Add<ColorAdjustments>(true);
                        color.saturation.Override(-100f);
                        color.contrast.Override(15f);
                        _volume = go.AddComponent<Volume>();
                        _volume.isGlobal = true;
                        _volume.priority = 10000f;
                        _volume.sharedProfile = _profile;
                }

                public override void EndEffect()
                {
                        if (_health)
                                _health.OnHealthZero -= EndEffect;
                        _health = null;
                        if (_cameraOffset)
                        {
                                _cameraOffset.Offset = Vector3.zero;
                                _cameraOffset.enabled = false;
                                Release(_cameraOffset);
                        }
                        _cameraOffset = null;
                        _camera = null;
                        if (_root)
                        {
                                _root.SetActive(false);
                                Release(_root);
                        }
                        if (_profile)
                        {
                                foreach (var component in _profile.components)
                                        Release(component);
                                Release(_profile);
                        }
                        Release(_lineMaterial);
                        _root = null;
                        _profile = null;
                        _volume = null;
                        _redLine = null;
                        _whiteLine = null;
                        _lineMaterial = null;
                        if (!_isPlaying)
                                return;
                        _isPlaying = false;
                        if (Mathf.Approximately(Time.timeScale, _lastAppliedTimeScale))
                                Time.timeScale = _previousTimeScale;
                        if (playerEffect)
                                playerEffect.StopScreenZoom = _previousStopZoom;
                }

                private void OnDisable()
                {
                        EndEffect();
                }

                private static float GetDuration(AnimationCurve curve)
                {
                        return curve != null && curve.length > 0 ? Mathf.Max(0f, curve[curve.length - 1].time) : 0f;
                }

                private static void Release(Object value)
                {
                        if (!value)
                                return;
                        if (Application.isPlaying)
                                Destroy(value);
                        else
                                DestroyImmediate(value);
                }
        }
}
