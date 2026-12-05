using System.Collections.Generic;
using _Members.LYG.Scripts.Agent.Player;
using _Members.LYG.Scripts.Agent.Player.Module;
using UnityEngine;
using TMPro;

namespace _Members.LYG.Scripts.UI
{
        [DisallowMultipleComponent]
        public class PlayerDeadCanvasFade : MonoBehaviour
        {
                [SerializeField] private PlayerHealthModule health;
                [SerializeField] private List<TMP_Text> fadeTargets = new();
                [SerializeField] private GameObject activateOnDeath;
                [SerializeField, Min(0f)] private float fadeDuration = 0.6f;
                [SerializeField, Min(0f)] private float fadeDelay = 0f;
                [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

                private readonly List<TMP_Text> _targets = new();
                private PlayerHealthModule _boundHealth;
                private bool _started;
                private bool _isFading;
                private float _elapsed;

                private void Awake()
                {
                        var registered = new HashSet<TMP_Text>();
                        foreach (var target in fadeTargets)
                        {
                                if (!target || !registered.Add(target))
                                        continue;
                                if (!target.transform.IsChildOf(transform))
                                {
                                        Debug.LogWarning($"{name}: {target.name}은 이 Canvas의 자식이 아니므로 제외합니다.", this);
                                        continue;
                                }
                                _targets.Add(target);
                        }
                        Hide();
                }

                private void OnEnable()
                {
                        if (_started)
                                BindHealth();
                }

                private void Start()
                {
                        _started = true;
                        BindHealth();
                }

                private void BindHealth()
                {
                        Hide();
                        _boundHealth =  PlayerManager.HealthModule;
                        if (!_boundHealth)
                        {
                                Debug.LogWarning($"{name}: Player Health를 연결해주세요.", this);
                                return;
                        }
                        _boundHealth.OnHealthZero += Show;
                        _boundHealth.OnHealthChanged += OnHealthChanged;
                        if (_boundHealth.IsDead)
                                Show();
                }

                private void OnHealthChanged(bool damaged)
                {
                        if (_boundHealth && !_boundHealth.IsDead)
                                Hide();
                }

                private void Show()
                {
                        if (_isFading)
                                return;
                        if (activateOnDeath)
                                activateOnDeath.SetActive(true);

                        _elapsed = 0f;
                        _isFading = true;
                        ApplyFade(0f);
                        if (fadeDelay <= 0f && fadeDuration <= 0f)
                        {
                                _isFading = false;
                                ApplyFade(1f);
                        }
                }

                private void Update()
                {
                        if (!_isFading)
                                return;
                        
                        _elapsed += UDTime.Timer;
                        if (_elapsed < fadeDelay)
                                return;
                        float progress = fadeDuration > 0f
                                ? Mathf.Clamp01((_elapsed - fadeDelay) / fadeDuration) : 1f;
                        bool complete = progress >= 1f;
                        float alpha = complete ? 1f : fadeCurve != null && fadeCurve.length > 0
                                ? Mathf.Clamp01(fadeCurve.Evaluate(progress)) : progress;
                        ApplyFade(alpha);
                        _isFading = !complete;
                }

                private void Hide()
                {
                        _isFading = false;
                        ApplyFade(0f);
                }

                private void ApplyFade(float alpha)
                {
                        foreach (var target in _targets)
                        {
                                if (!target)
                                        continue;
                                var color = target.color;
                                color.a = alpha;
                                target.color = color;
                        }
                }

                private void OnDisable()
                {
                        if (_boundHealth)
                        {
                                _boundHealth.OnHealthZero -= Show;
                                _boundHealth.OnHealthChanged -= OnHealthChanged;
                        }
                        _boundHealth = null;
                        Hide();
                }
        }
}