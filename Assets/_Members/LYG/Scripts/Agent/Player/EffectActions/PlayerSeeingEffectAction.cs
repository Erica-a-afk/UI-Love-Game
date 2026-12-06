using _Members.LYG.Scripts.Agent.Module;
using _Members.LYG.Scripts.Agent.Player.Module;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;


namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerSeeingEffectAction", menuName = "Player/Effect/Seeing")]
        public class PlayerSeeingEffectAction : PlayerEffectAction
        {
                [SerializeField, Range(1f, 1.3f)] private float zoomMultiplier = 1.1f;
                [SerializeField, Range(0f, 0.5f)] private float bossFocusBias = 0.2f;
                [SerializeField, Min(0.01f)] private float blendDuration = 0.2f;
                [SerializeField] private Material focusBandMaterial;
                [SerializeField, Range(0.1f, 1.5f)] private float bandWidth = 0.6f;
                [SerializeField, Range(0.0005f, 0.1f)] private float edgeSoftness = 0.003f;
                [SerializeField, Range(0f, 1f)] private float darkness = 0.98f;
                [SerializeField] private Color outlineColor = new Color(0.055f, 0.1f, 0.14f, 1f);

                private static readonly int Strength = Shader.PropertyToID("_EffectStrength");
                private static readonly int FocusPoints = Shader.PropertyToID("_FocusPoints");
                private static readonly int BandWidth = Shader.PropertyToID("_BandWidth");
                private static readonly int EdgeSoftness = Shader.PropertyToID("_EdgeSoftness");
                private static readonly int Darkness = Shader.PropertyToID("_Darkness");
                private static readonly int LineColor = Shader.PropertyToID("_LineColor");
                private PlayerSeeingModule _seeing;
                private CinemachineCamera _camera;
                private CinemachineCameraOffset _offset;
                private bool _renderSubscribed;
                private Vector3 _focusPoint;
                private float _blend;
                private bool _requested;

                [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
                private static void ResetLoadedEffects()
                {
                        foreach (var action in Resources.FindObjectsOfTypeAll<PlayerSeeingEffectAction>())
                                action.Cleanup();
                }

                public override void Execute(IEffectModule module)
                {
                        var owner = module as PlayerEffectModule;
                        if (playerEffect != owner)
                                Cleanup();
                        playerEffect = owner;
                        _seeing = playerEffect ? playerEffect.Owner.GetModule<PlayerSeeingModule>() : null;
                        _requested = true;
                }

                public override void OnUpdate()
                {
                        if (!playerEffect || !playerEffect.isActiveAndEnabled || !_seeing || !_seeing.isActiveAndEnabled)
                        {
                                Cleanup();
                                return;
                        }
                        // 사망·피격·패링·약점 베기가 카메라를 제어할 때 즉시 양보한다.
                        if (playerEffect.Health.IsDead || playerEffect.StopScreenZoom)
                        {
                                Cleanup();
                                return;
                        }
                        bool active = _requested && _seeing.IsFocusing && !UDTime.IsPaused;
                        if (active)
                                _focusPoint = _seeing.FocusTarget.bounds.center;
                        _blend = Mathf.MoveTowards(_blend, active ? 1f : 0f,
                                Time.unscaledDeltaTime / Mathf.Max(0.01f, blendDuration));
                        if (_blend <= 0f)
                        {
                                Cleanup();
                                return;
                        }

                        Camera output = playerEffect.MainCam;
                        if (!output)
                        {
                                Cleanup();
                                return;
                        }
                        UpdateZoom(output);
                        if (!_renderSubscribed && focusBandMaterial)
                        {
                                RenderPipelineManager.beginCameraRendering += UpdateFocusBand;
                                _renderSubscribed = true;
                        }
                        UpdateFocusBand(default, output);
                }

                private void UpdateZoom(Camera output)
                {
                        var brain = output.GetComponent<CinemachineBrain>();
                        var active = brain ? brain.ActiveVirtualCamera as CinemachineCamera : null;
                        if (_camera != active)
                        {
                                ReleaseOffset();
                                _camera = active;
                        }
                        if (!_camera || output.orthographic)
                                return;
                        if (!_offset)
                        {
                                _offset = _camera.gameObject.AddComponent<CinemachineCameraOffset>();
                                _offset.hideFlags = HideFlags.DontSave;
                                _offset.ApplyAfter = CinemachineCore.Stage.Finalize;
                        }
                        Vector3 local = Quaternion.Inverse(_camera.State.RawOrientation)
                                * (_focusPoint - _camera.State.RawPosition);
                        float zoom = Mathf.Lerp(1f, zoomMultiplier, _blend);
                        float near = Mathf.Max(0.01f, _camera.Lens.NearClipPlane + 0.01f);
                        float forward = local.z > near ? Mathf.Clamp(local.z * (1f - 1f / zoom), 0f, local.z - near) : 0f;
                        _offset.Offset = new Vector3(local.x * bossFocusBias * _blend,
                                local.y * bossFocusBias * _blend, forward);
                }

                private void UpdateFocusBand(ScriptableRenderContext context, Camera output)
                {
                        if (!focusBandMaterial || !playerEffect || output != playerEffect.MainCam)
                                return;
                        // 렌더링 직전 좌표로 카메라 이동/줌에도 두 대상을 따라갑니다.
                        var source = playerEffect.Renderer.SRenderer;
                        Vector3 playerPoint = output.WorldToViewportPoint(source ? source.bounds.center : playerEffect.transform.position);
                        Vector3 targetPoint = output.WorldToViewportPoint(_focusPoint);
                        focusBandMaterial.SetVector(FocusPoints, new Vector4(playerPoint.x, playerPoint.y, targetPoint.x, targetPoint.y));
                        focusBandMaterial.SetFloat(Strength, _blend);
                        focusBandMaterial.SetFloat(BandWidth, bandWidth);
                        focusBandMaterial.SetFloat(EdgeSoftness, edgeSoftness);
                        focusBandMaterial.SetFloat(Darkness, darkness);
                        focusBandMaterial.SetColor(LineColor, outlineColor);
                }

                public override void EndEffect()
                {
                        _requested = false;
                        if (!playerEffect || !playerEffect.isActiveAndEnabled)
                                Cleanup();
                }

                private void ReleaseOffset()
                {
                        if (_offset)
                        {
                                _offset.Offset = Vector3.zero;
                                _offset.enabled = false;
                                Destroy(_offset);
                        }
                        _offset = null;
                        _camera = null;
                }

                private void Cleanup()
                {
                        ReleaseOffset();
                        if (_renderSubscribed)
                        {
                                RenderPipelineManager.beginCameraRendering -= UpdateFocusBand;
                                _renderSubscribed = false;
                        }
                        if (focusBandMaterial)
                                focusBandMaterial.SetFloat(Strength, 0f);
                        _blend = 0f;
                        _requested = false;
                }

                private void OnDisable()
                {
                        Cleanup();
                }
        }
}