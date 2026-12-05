using _Members.LYG.Scripts;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace _Members.LYG.UI
{
        [DisallowMultipleComponent]
        [RequireComponent(typeof(Image))]
        public class HologramIconGlitch : MonoBehaviour
        {
                [SerializeField] private Material glitchMaterial;
                [SerializeField, Min(0.02f)] private float glitchDuration = 0.24f;
                [SerializeField, Range(0f, 1f)] private float glitchStrength = 1f;

                private static readonly int StrengthId = Shader.PropertyToID("_GlitchStrength");
                private static readonly int TimeId = Shader.PropertyToID("_GlitchTime");
                private static readonly int RectId = Shader.PropertyToID("_SpriteUVRect");

                private Image _image;
                private Material _sourceMaterial;
                private Material _instance;
                private Sprite _lastSprite;
                private float _elapsed;
                private float _glitchTime;
                private bool _initialized;

                public bool IsChanging { get; private set; }

                private void OnEnable()
                {
                        if (Application.isPlaying)
                                EnsureMaterial();
                }

                private void OnDisable()
                {
                        IsChanging = false;
                        _initialized = false;

                        if (_image != null && _instance != null && _image.material == _instance)
                                _image.material = _sourceMaterial;

                        if (_instance != null)
                        {
                                if (Application.isPlaying)
                                        Destroy(_instance);
                                else
                                        DestroyImmediate(_instance);
                        }
                        _instance = null;
                }

                private void LateUpdate()
                {
                        if (!EnsureMaterial())
                                return;

                        Sprite icon = _image.overrideSprite;

                        // Start에서 기존 UI가 설정한 첫 아이콘에는 효과를 재생하지 않습니다.
                        if (!_initialized)
                        {
                                _initialized = true;
                                _lastSprite = icon;
                                UpdateSpriteUV();
                        }
                        else if (_lastSprite != icon)
                        {
                                _lastSprite = icon;
                                UpdateSpriteUV();

                                if (icon != null)
                                        Play();
                                else
                                {
                                        IsChanging = false;
                                        ApplyGlitch(0f);
                                }
                        }

                        if (!IsChanging)
                                return;

                        _elapsed += UDTime.Timer;
                        _glitchTime += UDTime.Timer;
                        float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.02f, glitchDuration));
                        ApplyGlitch(Mathf.Sin(t * Mathf.PI) * glitchStrength);

                        if (t < 1f)
                                return;

                        IsChanging = false;
                        ApplyGlitch(0f);
                }

                public void Play()
                {
                        if (!isActiveAndEnabled || !EnsureMaterial())
                                return;

                        _elapsed = 0f;
                        IsChanging = true;
                        ApplyGlitch(0.25f * glitchStrength);
                }

                private void UpdateSpriteUV()
                {
                        Sprite icon = _image.overrideSprite;
                        Vector4 uv = icon != null ? DataUtility.GetOuterUV(icon) : new Vector4(0f, 0f, 1f, 1f);
                        _instance.SetVector(RectId, uv);

                        Material rendered = _image.materialForRendering;
                        if (rendered != null && rendered != _instance)
                                rendered.SetVector(RectId, uv);
                }

                private bool EnsureMaterial()
                {
                        if (_instance != null)
                                return true;

                        if (glitchMaterial == null || !glitchMaterial.HasProperty(StrengthId))
                                return false;

                        if (_image == null)
                                _image = GetComponent<Image>();

                        _sourceMaterial = _image.material;
                        _instance = new Material(glitchMaterial)
                        {
                                name = glitchMaterial.name + " (Icon Instance)",
                                hideFlags = HideFlags.HideAndDontSave
                        };
                        _image.material = _instance;
                        UpdateSpriteUV();
                        ApplyGlitch(0f);
                        return true;
                }

                private void ApplyGlitch(float strength)
                {
                        if (_instance == null)
                                return;

                        WriteProperties(_instance, strength);
                        Material rendered = _image.materialForRendering;
                        if (rendered != null && rendered != _instance)
                                WriteProperties(rendered, strength);
                }

                private void WriteProperties(Material material, float strength)
                {
                        material.SetFloat(StrengthId, strength);
                        material.SetFloat(TimeId, _glitchTime);
                }
        }
}
