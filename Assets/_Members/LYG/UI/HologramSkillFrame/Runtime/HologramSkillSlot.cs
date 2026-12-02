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
                        Opening
                }

                [SerializeField] private float shutdownDuration = 0.18f;
                [SerializeField] private float startupDuration = 0.26f;
                [SerializeField] private CanvasGroup hologramContent;
                [SerializeField] private Image skillIcon;

                private static readonly int OriginId = Shader.PropertyToID("_ProjectionOrigin");
                private static readonly int HeightId = Shader.PropertyToID("_HologramHeight");
                private static readonly int WidthId = Shader.PropertyToID("_HologramWidth");
                private static readonly int OpacityId = Shader.PropertyToID("_HologramOpacity");
                private static readonly int FlashId = Shader.PropertyToID("_FlashStrength");
                private static readonly int ChargeId = Shader.PropertyToID("_ChargeAmount");

                private Image _frame;
                private Material _sourceMaterial;
                private Material _instance;
                private Vector3 _contentScale;
                private Vector3 _contentPosition;
                private float _contentAlpha;
                private float _elapsed;
                private float _height = 1f;
                private float _width = 1f;
                private float _opacity = 1f;
                private float _flash;
                private bool _readyAfterClosing;

                public DisplayState State { get; private set; } = DisplayState.Ready;
                public float Charge { get; private set; } = 1f;

                private void OnEnable()
                {
                        EnsureMaterial();
                        Apply();
                }

                private void OnDisable()
                {
                        if (hologramContent != null && _instance != null)
                        {
                                hologramContent.transform.localScale = _contentScale;
                                hologramContent.transform.localPosition = _contentPosition;
                                hologramContent.alpha = _contentAlpha;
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
                        SetVisual(1f, 1f, 1f, 0.6f);
                }

                public void PlayStartup()
                {
                        Charge = 1f;
                        if (State == DisplayState.Closing)
                        {
                                _readyAfterClosing = true;
                                return;
                        }
                        
                        if (State == DisplayState.Ready || State == DisplayState.Opening)
                                return;
                        
                        State = DisplayState.Opening;
                        _elapsed = 0f;
                        
                        SetVisual(0.012f, 0.015f, 1f, 1f);
                }

                private void Update()
                {
                        if (State != DisplayState.Closing && State != DisplayState.Opening)
                                return;

                        _elapsed += Time.unscaledDeltaTime;

                        if (State == DisplayState.Closing)
                        {
                                UpdateShutdown();
                        }
                        else
                        {
                                UpdateStartup();
                        }
                }

                private void UpdateShutdown()
                {
                        float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.02f, shutdownDuration));
                        float collapse = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.65f));
                        float pinch = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.65f) / 0.35f));

                        SetVisual(Mathf.Lerp(1f, 0.012f, collapse), Mathf.Lerp(1f, 0.015f, pinch),
                                1f - pinch, Mathf.Sin(t * Mathf.PI));

                        if (t < 1f)
                                return;

                        State = DisplayState.Cooling;
                        
                        SetVisual(0f, 0f, 0f, 0f);

                        if (_readyAfterClosing)
                                PlayStartup();
                }

                private void UpdateStartup()
                {
                        float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.02f, startupDuration));
                        float spread = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.3f));
                        float expand = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.3f) / 0.7f));

                        SetVisual(Mathf.Lerp(0.012f, 1f, expand), Mathf.Lerp(0.015f, 1f, spread), 1f, 1f - t);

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
                        hologramContent.alpha = _contentAlpha * _opacity;
                }

                private void WriteProperties(Material material)
                {
                        material.SetFloat(HeightId, _height);
                        material.SetFloat(WidthId, _width);
                        material.SetFloat(OpacityId, _opacity);
                        material.SetFloat(FlashId, _flash);
                        material.SetFloat(ChargeId, Charge);
                }
        }
}
