using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.LYG.Scripts.UI
{
        [DisallowMultipleComponent]
        [RequireComponent(typeof(CanvasGroup))]
        public sealed class UISlidePanel : MonoBehaviour
        {
                [SerializeField] private RectTransform[] slideTargets = Array.Empty<RectTransform>();
                [SerializeField] private Vector2 hiddenDirection = Vector2.left;
                [SerializeField] private Graphic fadeGraphic;
                [SerializeField, Min(0f)] private float openDuration = 0.35f;
                [SerializeField, Min(0f)] private float closeDuration = 0.25f;
                [SerializeField] private Ease openEase = Ease.OutCubic;
                [SerializeField] private Ease closeEase = Ease.InCubic;
                [SerializeField, Min(0f)] private float offscreenPadding = 24f;

                private Vector2[] _openPositions;
                private Vector2 _hiddenOffset;
                private CanvasGroup _group;
                private Sequence _sequence;
                private Action _onClosed;
                private float _openAlpha;
                private bool _interactable;
                private bool _blocksRaycasts;
                private bool _initialized;
                private bool _opening;

                public bool IsVisible => gameObject.activeInHierarchy;
                public bool IsTransitioning => _sequence != null && _sequence.IsActive();

                private void Awake() => Initialize();

                private void Initialize()
                {
                        if (_initialized) return;
                        _group = GetComponent<CanvasGroup>();
                        _interactable = _group.interactable;
                        _blocksRaycasts = _group.blocksRaycasts;
                        _openPositions = new Vector2[slideTargets.Length];
                        for (int i = 0; i < slideTargets.Length; i++)
                                if (slideTargets[i]) _openPositions[i] = slideTargets[i].anchoredPosition;
                        _openAlpha = fadeGraphic ? fadeGraphic.color.a : 0f;
                        _initialized = true;
                }

                private void OnEnable()
                {
                        Initialize();
                        RestoreAppearance();
                        Canvas.ForceUpdateCanvases();
                        _hiddenOffset = CalculateHiddenOffset();
                        for (int i = 0; i < slideTargets.Length; i++)
                                if (slideTargets[i]) slideTargets[i].anchoredPosition = _openPositions[i] + _hiddenOffset;
                        SetFadeAlpha(0f);
                        BeginTransition(true);
                }

                public void Open()
                {
                        if (!gameObject.activeSelf)
                        {
                                gameObject.SetActive(true);
                                return;
                        }
                        if (!IsVisible || _opening) return;
                        _onClosed = null;
                        BeginTransition(true);
                }

                public void Close() => Close(null);

                public void Close(Action onClosed)
                {
                        if (!IsVisible)
                        {
                                onClosed?.Invoke();
                                return;
                        }
                        if (!_opening && IsTransitioning)
                        {
                                _onClosed += onClosed;
                                return;
                        }
                        _onClosed = onClosed;
                        BeginTransition(false);
                }

                private void BeginTransition(bool opening)
                {
                        _sequence?.Kill();
                        _opening = opening;
                        _group.interactable = false;
                        float duration = opening ? openDuration : closeDuration;
                        var sequence = DOTween.Sequence().SetUpdate(true);
                        _sequence = sequence;
                        sequence.AppendInterval(Mathf.Max(0.001f, duration));
                        for (int i = 0; i < slideTargets.Length; i++)
                        {
                                if (!slideTargets[i]) continue;
                                Vector2 position = _openPositions[i] + (opening ? Vector2.zero : _hiddenOffset);
                                sequence.Insert(0f, slideTargets[i].DOAnchorPos(position, duration)
                                        .SetEase(opening ? openEase : closeEase));
                        }
                        if (fadeGraphic)
                                sequence.Insert(0f, fadeGraphic.DOFade(opening ? _openAlpha : 0f, duration)
                                        .SetEase(opening ? openEase : closeEase));
                        sequence.OnComplete(() =>
                        {
                                _sequence = null;
                                if (opening)
                                {
                                        RestoreInteraction();
                                        return;
                                }
                                var callback = _onClosed;
                                _onClosed = null;
                                gameObject.SetActive(false);
                                callback?.Invoke();
                        });
                }

                private Vector2 CalculateHiddenOffset()
                {
                        var canvas = GetComponentInParent<Canvas>();
                        RectTransform first = null;
                        foreach (var target in slideTargets)
                                if (target) { first = target; break; }
                        if (!canvas || !first) return Vector2.zero;
                        var parent = first.parent;
                        var corners = new Vector3[4];
                        ((RectTransform)canvas.rootCanvas.transform).GetWorldCorners(corners);
                        Bounds viewport = new Bounds(parent.InverseTransformPoint(corners[0]), Vector3.zero);
                        foreach (var corner in corners) viewport.Encapsulate(parent.InverseTransformPoint(corner));
                        Bounds content = RectTransformUtility.CalculateRelativeRectTransformBounds(parent, first);
                        foreach (var target in slideTargets)
                                if (target) content.Encapsulate(RectTransformUtility.CalculateRelativeRectTransformBounds(parent, target));
                        return new Vector2(
                                hiddenDirection.x < 0f ? viewport.min.x - content.max.x - offscreenPadding :
                                hiddenDirection.x > 0f ? viewport.max.x - content.min.x + offscreenPadding : 0f,
                                hiddenDirection.y < 0f ? viewport.min.y - content.max.y - offscreenPadding :
                                hiddenDirection.y > 0f ? viewport.max.y - content.min.y + offscreenPadding : 0f);
                }

                private void SetFadeAlpha(float alpha)
                {
                        if (!fadeGraphic) return;
                        var color = fadeGraphic.color;
                        color.a = alpha;
                        fadeGraphic.color = color;
                }

                private void RestoreInteraction()
                {
                        _group.interactable = _interactable;
                        _group.blocksRaycasts = _blocksRaycasts;
                }

                private void RestoreAppearance()
                {
                        for (int i = 0; i < slideTargets.Length; i++)
                                if (slideTargets[i]) slideTargets[i].anchoredPosition = _openPositions[i];
                        SetFadeAlpha(_openAlpha);
                        RestoreInteraction();
                }

                private void OnDisable()
                {
                        _sequence?.Kill();
                        _sequence = null;
                        _onClosed = null;
                        if (_initialized) RestoreAppearance();
                }
        }
}
