using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _Members.LYG.Scripts.UI
{
        [DisallowMultipleComponent]
        [RequireComponent(typeof(TMP_Text))]
        public sealed class TextSpeedOption : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
        {
                [SerializeField] private Color normalColor = new Color(1f, 0.808f, 0.863f);
                [SerializeField] private Color selectedColor = new Color(1f, 0.368f, 0.549f);
                [SerializeField, Min(1f)] private float hoverScale = 1.08f;
                [SerializeField, Min(0f)] private float hoverDuration = 0.12f;
                private TMP_Text _label;
                private Vector3 _originalScale;
                private Tween _hoverTween;

                public string Value => Label.text;
                public event Action<string> Selected;
                private TMP_Text Label => _label ? _label : _label = GetComponent<TMP_Text>();

                private void Awake() => _originalScale = transform.localScale;

                public void SetSelected(string value) => Label.color = Value == value ? selectedColor : normalColor;

                public void OnPointerEnter(PointerEventData eventData) => AnimateScale(_originalScale * hoverScale);
                public void OnPointerExit(PointerEventData eventData) => AnimateScale(_originalScale);
                public void OnPointerClick(PointerEventData eventData)
                {
                        if (eventData.button == PointerEventData.InputButton.Left)
                                Selected?.Invoke(Value);
                }

                private void AnimateScale(Vector3 scale)
                {
                        _hoverTween?.Kill();
                        _hoverTween = transform.DOScale(scale, hoverDuration).SetUpdate(true).SetEase(Ease.OutQuad);
                }

                private void OnDisable()
                {
                        _hoverTween?.Kill();
                        transform.localScale = _originalScale;
                }
        }
}
