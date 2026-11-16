using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Button = UnityEngine.UI.Button;

namespace _01._Scripts.TextBoxScripts
{
    public class SelectButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [field: SerializeField] public Button button { get; private set; }
        [SerializeField] TMP_Text buttonText;
        [SerializeField] private CanvasGroup canvasGroup;
        private RectTransform rectTransform;
        private Rect originalRect;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            
            originalRect = rectTransform.rect;
        }

        public void SetText(string text)
        {
            buttonText.SetText(text);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            DOTween.To(
                () => rectTransform.rect.width,
                width => rectTransform.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Horizontal, width),
                660,
                0.75f
            ).SetEase(Ease.OutQuad);
            
            canvasGroup.DOFade(1f, 0.25f).SetEase(Ease.OutQuad);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            DOTween.To(
                () => rectTransform.rect.width,
                width => rectTransform.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Horizontal, width),
                507,
                0.75f
            ).SetEase(Ease.OutQuad);
            
            canvasGroup.DOFade(0f, 0.25f).SetEase(Ease.OutQuad);
        }
    }
}