using _Members.LYG.Scripts;
using _Members.LYG.Scripts.Agent.Player;
using _Members.LYG.Scripts.Agent.Player.Module;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.LYG.UI
{
        [DisallowMultipleComponent]
        public sealed class HologramHealthHUD : MonoBehaviour
        {
                [SerializeField] private PlayerHealthModule healthModule;
                [SerializeField] private Image healthFill;
                [SerializeField] private Image damageFill;
                [SerializeField] private Image pedestal;
                [SerializeField] private CanvasGroup glow;
                [SerializeField] private HologramIconGlitch[] damageGlitches;
                [SerializeField] private HologramSkillSlot projection;
                [SerializeField, Min(0f)] private float visibleAfterDamage = 1.2f;
                [SerializeField, Min(0f)] private float damageDelay = 0.2f;
                [SerializeField, Min(0.01f)] private float damageCatchupSpeed = 0.8f;
                [SerializeField, Range(0f, 1f)] private float spriteBottom = 0.06901042f;
                [SerializeField, Range(0f, 1f)] private float spriteTop = 0.953125f;

                private static readonly int FrameColorId = Shader.PropertyToID("_FrameColor");
                private PlayerHealthModule _boundModule;
                private Vector2 _pedestalSize;
                private Vector2 _pedestalPosition;
                private Material _projectionMaterial;
                private float _baseHeight;
                private float _baseGap;
                private bool _geometryPrepared;
                private bool _started;
                private bool _pendingDamage;
                private float _healthRatio;
                private float _displayRatio;
                private float _damageRatio;
                private float _delayRemaining;
                private float _visibleRemaining;

                private void Start()
                {
                        _started = true;
                        Bind();
                }

                private void OnEnable()
                {
                        if (_started)
                                Bind();
                }

                private void Bind()
                {
                        PlayerHealthModule source = healthModule != null ? healthModule : PlayerManager.HealthModule;
                        if (source == null || healthFill == null || pedestal == null || projection == null)
                        {
                                Debug.LogError("HologramHealthHUD의 체력 모듈, 채움 이미지, 받침대와 투사 애니메이션을 확인하세요.", this);
                                return;
                        }

                        if (_boundModule != null)
                                _boundModule.OnHealthChanged -= RefreshHealth;
                        _boundModule = source;
                        _boundModule.OnHealthChanged += RefreshHealth;
                        ConfigureFill(healthFill);
                        if (damageFill != null)
                                ConfigureFill(damageFill);

                        PrepareProjection();
                        _healthRatio = ReadHealth();
                        _displayRatio = _damageRatio = _healthRatio;
                        _delayRemaining = _visibleRemaining = 0f;
                        _pendingDamage = false;
                        // Cooling은 패널/연결부만 숨기고 받침대의 체력 게이지는 남깁니다.
                        projection.SetSnapshot(true, _healthRatio);
                        Apply();
                }

                private void PrepareProjection()
                {
                        if (_geometryPrepared)
                                return;
                        RectTransform rect = pedestal.rectTransform;
                        _pedestalSize = rect.sizeDelta;
                        _pedestalPosition = rect.anchoredPosition;
                        Material material = pedestal.material;
                        _projectionMaterial = material;
                        _baseHeight = material.GetFloat("_BaseHeight");
                        _baseGap = material.GetFloat("_BaseGap");
                        float oldHeight = rect.rect.height;
                        float origin = material.GetVector("_ProjectionOrigin").y;
                        float growth = oldHeight * 2f;
                        // 받침대 위치/두께는 보존하고 세로선의 이동 영역만 실루엣 높이로 늘립니다.
                        rect.sizeDelta += new Vector2(0f, growth);
                        rect.anchoredPosition += new Vector2(0f, (rect.pivot.y - origin) * growth);
                        material.SetFloat("_BaseHeight", material.GetFloat("_BaseHeight") / 3f);
                        material.SetFloat("_BaseGap", material.GetFloat("_BaseGap") / 3f);
                        material.SetColor("_FillColor", Color.clear);
                        material.SetColor("_BottomColor", Color.clear);
                        material.SetColor("_ScanColor", Color.clear);
                        _geometryPrepared = true;
                }

                private static void ConfigureFill(Image image)
                {
                        image.type = Image.Type.Filled;
                        image.fillMethod = Image.FillMethod.Vertical;
                        image.fillOrigin = (int)Image.OriginVertical.Bottom;
                        image.raycastTarget = false;
                }

                private float ReadHealth()
                {
                        return _boundModule.MaxHealth > 0
                                ? Mathf.Clamp01((float)_boundModule.Health / _boundModule.MaxHealth)
                                : 0f;
                }

                private void RefreshHealth(bool damaged)
                {
                        float previous = _healthRatio;
                        _healthRatio = ReadHealth();
                        if (damaged && _healthRatio < previous)
                        {
                                _damageRatio = Mathf.Max(_damageRatio, previous);
                                _pendingDamage = true;
                                _visibleRemaining = visibleAfterDamage;
                                // 퇴장 중 재피격도 기존 스킬 슬롯의 재개 예약으로 처리합니다.
                                projection.PlayStartup();
                        }
                        else
                        {
                                _displayRatio = _damageRatio = _healthRatio;
                                _delayRemaining = 0f;
                                _pendingDamage = false;
                        }
                        Apply();
                }

                private void Update()
                {
                        if (_boundModule == null || projection.State != HologramSkillSlot.DisplayState.Ready)
                                return;

                        float delta = UDTime.Timer;
                        if (_pendingDamage)
                        {
                                // 펼침이 끝난 뒤 감소와 글리치를 보여 줍니다.
                                _pendingDamage = false;
                                _displayRatio = _healthRatio;
                                _delayRemaining = damageDelay;
                                if (damageGlitches != null)
                                        foreach (var glitch in damageGlitches)
                                                if (glitch != null)
                                                        glitch.Play();
                                Apply();
                        }
                        if (_delayRemaining > 0f)
                        {
                                _delayRemaining = Mathf.Max(0f, _delayRemaining - delta);
                                return;
                        }
                        if (!Mathf.Approximately(_damageRatio, _healthRatio))
                        {
                                _damageRatio = Mathf.MoveTowards(_damageRatio, _healthRatio,
                                        Mathf.Max(0.01f, damageCatchupSpeed) * delta);
                                Apply();
                                return;
                        }

                        _visibleRemaining = Mathf.Max(0f, _visibleRemaining - delta);
                        if (_visibleRemaining <= 0f)
                        {
                                projection.PlayShutdown(true);
                                projection.SetCharge(_healthRatio);
                        }
                }

                private void LateUpdate()
                {
                        if (_boundModule == null)
                                return;
                        // 스킬 프레임 대신 실루엣을 사용하고, 선의 승강만 같은 셰이더로 표시합니다.
                        bool line = projection.State == HologramSkillSlot.DisplayState.LineRising
                                || projection.State == HologramSkillSlot.DisplayState.LineFalling;
                        Color color = line ? new Color(1f, 0.74f, 0.71f, 0.85f) : Color.clear;
                        pedestal.material.SetColor(FrameColorId, color);
                        Material rendered = pedestal.materialForRendering;
                        if (rendered != pedestal.material)
                                rendered.SetColor(FrameColorId, color);
                        projection.SetCharge(_healthRatio);
                }

                private float ToFill(float ratio)
                {
                        return ratio <= 0f ? 0f : Mathf.Lerp(spriteBottom, spriteTop, ratio);
                }

                private void Apply()
                {
                        healthFill.fillAmount = ToFill(_displayRatio);
                        if (damageFill != null)
                                damageFill.fillAmount = ToFill(_damageRatio);
                        if (glow != null)
                                glow.alpha = _displayRatio;
                        projection.SetCharge(_healthRatio);
                }

                private void OnDisable()
                {
                        if (_boundModule != null)
                                _boundModule.OnHealthChanged -= RefreshHealth;
                        _boundModule = null;
                        _pendingDamage = false;
                        if (_geometryPrepared && pedestal != null)
                        {
                                pedestal.rectTransform.sizeDelta = _pedestalSize;
                                pedestal.rectTransform.anchoredPosition = _pedestalPosition;
                        }
                        if (_projectionMaterial != null)
                        {
                                _projectionMaterial.SetFloat("_BaseHeight", _baseHeight);
                                _projectionMaterial.SetFloat("_BaseGap", _baseGap);
                        }
                        _projectionMaterial = null;
                        _geometryPrepared = false;
                }
        }
}
