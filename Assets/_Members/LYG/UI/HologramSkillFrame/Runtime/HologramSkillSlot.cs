using _Members.LYG.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.LYG.UI
{
        public class HologramSkillSlot : MonoBehaviour
        {
                public enum DisplayState
                {
                        Ready,
                        Closing,
                        Cooling,
                        Opening,
                        Retracting,
                        Raising,
                        LineFalling,
                        LineRising
                }

                [SerializeField] private float shutdownDuration = 0.18f;
                [SerializeField] private float startupDuration = 0.26f;
                [SerializeField] private float connectorDuration = 0.12f;
                [SerializeField] private float lineTravelDuration = 0.08f;
                [SerializeField] private CanvasGroup hologramContent;
                [SerializeField] private Image skillIcon;

                [Header("Window Opening")]
                [SerializeField] private bool playStartupOnEnable;
                [SerializeField] private bool useUnscaledTime;
                [SerializeField] private bool blockContentDuringTransition;

                private static readonly int OriginId = Shader.PropertyToID("_ProjectionOrigin");
                private static readonly int HeightId = Shader.PropertyToID("_HologramHeight");
                private static readonly int WidthId = Shader.PropertyToID("_HologramWidth");
                private static readonly int OpacityId = Shader.PropertyToID("_HologramOpacity");
                private static readonly int FlashId = Shader.PropertyToID("_FlashStrength");
                private static readonly int LineId = Shader.PropertyToID("_TransitionLine");
                private static readonly int LineProgressId = Shader.PropertyToID("_LineProgress");
                private static readonly int ConnectorId = Shader.PropertyToID("_ConnectorExtension");
                private static readonly int ChargeId = Shader.PropertyToID("_ChargeAmount");

                private Image _frame;
                private Material _sourceMaterial;
                private Material _instance;
                private Vector3 _contentScale;
                private Vector3 _contentPosition;
                private float _contentAlpha;
                private bool _contentInteractable;
                private bool _contentBlocksRaycasts;
                private float _elapsed;
                private float _height = 1f;
                private float _width = 1f;
                private float _opacity = 1f;
                private float _flash;
                private float _line;
                private float _lineProgress = 1f;
                private float _lineStart = 1f;
                private float _connector = 1f;
                private float _connectorStart = 1f;
                private bool _readyAfterClosing;

                public DisplayState State { get; private set; } = DisplayState.Ready;
                public float Charge { get; private set; } = 1f;

                private void OnEnable()
                {
                        EnsureMaterial();
                        Apply();
                        if (playStartupOnEnable)
                        {
                                SetSnapshot(true, 1f);
                                PlayStartup();
                        }
                }

                private void OnDisable()
                {
                        if (hologramContent != null && _instance != null)
                        {
                                hologramContent.transform.localScale = _contentScale;
                                hologramContent.transform.localPosition = _contentPosition;
                                hologramContent.alpha = _contentAlpha;
                                if (blockContentDuringTransition)
                                {
                                        hologramContent.interactable = _contentInteractable;
                                        hologramContent.blocksRaycasts = _contentBlocksRaycasts;
                                }
                        }
                        
                        if (_frame != null && _instance != null && _frame.material == _instance)
                                _frame.material = _sourceMaterial;
                        
                        if (_instance != null)
                        {
                                Destroy(_instance);
                        }
                        _instance = null;
                }

                public void SetSnapshot(bool cooling, float charge)
                {
                        State = cooling ? DisplayState.Cooling : DisplayState.Ready;
                        Charge = Mathf.Clamp01(charge);
                        _elapsed = 0f;
                        _readyAfterClosing = false;
                        _connector = cooling ? 0f : 1f;
                        _line = 0f;
                        _lineProgress = cooling ? 0f : 1f;
                        SetVisual(cooling ? 0f : 1f, cooling ? 0f : 1f, cooling ? 0f : 1f, 0f);
                }

                public void SetCharge(float charge)
                {
                        charge = Mathf.Clamp01(charge);
                        if (Mathf.Approximately(Charge, charge))
                                return;
                        Charge = charge;
                        Apply();
                }

                public void PlayShutdown(bool hasCooldown)
                {
                        State = DisplayState.Closing;
                        _elapsed = 0f;
                        _readyAfterClosing = !hasCooldown;
                        Charge = 0f;

                        if (_line > 0f)
                        {
                                BeginLineFall();
                                return;
                        }

                        if (_opacity <= 0f)
                        {
                                BeginRetraction();
                                return;
                        }

                        SetVisual(1f, 1f, 1f, 0.6f);
                }

                public void PlayStartup()
                {
                        Charge = 1f;
                        if (State == DisplayState.Closing || State == DisplayState.LineFalling || State == DisplayState.Retracting)
                        {
                                _readyAfterClosing = true;
                                return;
                        }

                        if (State == DisplayState.Ready || State == DisplayState.Opening || State == DisplayState.LineRising || State == DisplayState.Raising)
                                return;

                        State = DisplayState.Raising;
                        _elapsed = 0f;
                        _connectorStart = _connector;
                        SetVisual(0f, 0f, 0f, 0f);
                }

                private void Update()
                {
                        if (State == DisplayState.Ready || State == DisplayState.Cooling)
                                return;

                        _elapsed += useUnscaledTime ? Time.unscaledDeltaTime : UDTime.Timer;

                        switch (State)
                        {
                                case DisplayState.Closing:
                                        UpdateShutdown();
                                        break;
                                case DisplayState.Retracting:
                                        UpdateRetraction();
                                        break;
                                case DisplayState.Raising:
                                        UpdateConnectorRise();
                                        break;
                                case DisplayState.LineFalling:
                                        UpdateLineFall();
                                        break;
                                case DisplayState.LineRising:
                                        UpdateLineRise();
                                        break;
                                case DisplayState.Opening:
                                        UpdateStartup();
                                        break;
                        }
                }

                private void UpdateShutdown()
                {
                        float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.02f, shutdownDuration));
                        float collapse = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.65f));
                        _line = collapse >= 0.999f ? 1f : 0f;
                        _lineProgress = 1f;

                        SetVisual(1f, Mathf.Lerp(1f, 0.015f, collapse), 1f, Mathf.Sin(t * Mathf.PI));

                        if (t < 1f)
                                return;

                        BeginLineFall();
                }

                private void BeginLineFall()
                {
                        if (_lineProgress <= 0f)
                        {
                                BeginRetraction();
                                return;
                        }

                        State = DisplayState.LineFalling;
                        _elapsed = 0f;
                        _line = 1f;
                        _lineStart = _lineProgress;
                        SetVisual(1f, 0.015f, 1f, 0.6f);
                }

                private void UpdateLineFall()
                {
                        float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.02f, lineTravelDuration));
                        _lineProgress = Mathf.Lerp(_lineStart, 0f, t * t);
                        Apply();

                        if (t < 1f)
                                return;

                        BeginRetraction();
                }

                private void BeginRetraction()
                {
                        State = DisplayState.Retracting;
                        _elapsed = 0f;
                        _connectorStart = _connector;
                        _line = 0f;
                        _lineProgress = 0f;
                        SetVisual(0f, 0f, 0f, 0f);
                }

                private void UpdateRetraction()
                {
                        float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.02f, connectorDuration));
                        _connector = Mathf.Lerp(_connectorStart, 0f, Mathf.SmoothStep(0f, 1f, t));
                        Apply();

                        if (t < 1f)
                                return;

                        State = DisplayState.Cooling;
                        if (_readyAfterClosing)
                                PlayStartup();
                }

                private void UpdateConnectorRise()
                {
                        float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.02f, connectorDuration));
                        _connector = Mathf.Lerp(_connectorStart, 1f, Mathf.SmoothStep(0f, 1f, t));
                        Apply();

                        if (t < 1f)
                                return;

                        State = DisplayState.LineRising;
                        _elapsed = 0f;
                        _line = 1f;
                        _lineProgress = 0f;
                        SetVisual(1f, 0.015f, 1f, 1f);
                }

                private void UpdateLineRise()
                {
                        float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.02f, lineTravelDuration));
                        _lineProgress = 1f - Mathf.Pow(1f - t, 3f);
                        Apply();

                        if (t < 1f)
                                return;

                        State = DisplayState.Opening;
                        _elapsed = 0f;
                        _line = 0f;
                        SetVisual(1f, 0.015f, 1f, 1f);
                }

                private void UpdateStartup()
                {
                        float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.02f, startupDuration));
                        float spread = Mathf.SmoothStep(0f, 1f, t);

                        SetVisual(1f, Mathf.Lerp(0.015f, 1f, spread), 1f, 1f - t);

                        if (t < 1f)
                                return;

                        State = DisplayState.Ready;
                        SetVisual(1f, 1f, 1f, 0f);
                }

                private void SetVisual(float height, float width, float opacity, float flash)
                {
                        _height = height;
                        _width = width;
                        _opacity = opacity;
                        _flash = flash;
                        Apply();
                }

                private bool EnsureMaterial()
                {
                        if (_instance != null)
                                return true;
                        
                        if (_frame == null)
                                _frame = GetComponent<Image>();
                        
                        _sourceMaterial = _frame.material;
                        
                        if (_sourceMaterial == null || !_sourceMaterial.HasProperty(HeightId))
                                return false;
                        
                        _instance = new Material(_sourceMaterial)
                        {
                                name = _sourceMaterial.name + " (Slot Instance)",
                                hideFlags = HideFlags.HideAndDontSave
                        };
                        
                        _frame.material = _instance;
                        
                        if (hologramContent != null)
                        {
                                _contentScale = hologramContent.transform.localScale;
                                _contentPosition = hologramContent.transform.localPosition;
                                _contentAlpha = hologramContent.alpha;
                                _contentInteractable = hologramContent.interactable;
                                _contentBlocksRaycasts = hologramContent.blocksRaycasts;
                        }
                        return true;
                }

                private void Apply()
                {
                        if (!EnsureMaterial())
                                return;

                        ApplyMaterial();
                        ApplyContent();
                }

                private void ApplyMaterial()
                {
                        WriteProperties(_instance);

                        Material rendered = _frame.materialForRendering;
                        if (rendered != null && rendered != _instance)
                                WriteProperties(rendered);
                }

                private void ApplyContent()
                {
                        Vector4 originUV = _instance.GetVector(OriginId);
                        Rect rect = _frame.rectTransform.rect;
                        Vector3 originInFrame = new Vector3(rect.xMin + rect.width * originUV.x, rect.yMin + rect.height * originUV.y, 0f);

                        Transform content = hologramContent.transform;
                        Matrix4x4 frameToParent = content.parent != null
                                ? content.parent.worldToLocalMatrix * _frame.rectTransform.localToWorldMatrix
                                : _frame.rectTransform.localToWorldMatrix;

                        Vector3 origin = frameToParent.MultiplyPoint3x4(originInFrame);
                        Vector3 scale = new Vector3(_width, _height, 1f);
                        content.localScale = Vector3.Scale(_contentScale, scale);
                        content.localPosition = origin + Vector3.Scale(_contentPosition - origin, scale);
                        hologramContent.alpha = _contentAlpha * _opacity * (1f - _line);
                        if (blockContentDuringTransition)
                        {
                                bool ready = State == DisplayState.Ready;
                                hologramContent.interactable = _contentInteractable && ready;
                                hologramContent.blocksRaycasts = _contentBlocksRaycasts && ready;
                        }
                }

                private void WriteProperties(Material material)
                {
                        material.SetFloat(HeightId, _height);
                        material.SetFloat(WidthId, _width);
                        material.SetFloat(OpacityId, _opacity);
                        material.SetFloat(FlashId, _flash);
                        material.SetFloat(ChargeId, Charge);
                        material.SetFloat(ConnectorId, _connector);
                        material.SetFloat(LineId, _line);
                        material.SetFloat(LineProgressId, _lineProgress);
                }
        }
}
