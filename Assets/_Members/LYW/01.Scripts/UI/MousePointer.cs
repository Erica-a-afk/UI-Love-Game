using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.LYW._01.Scripts.UI
{
    public class MousePointer : MonoBehaviour
    {
        [SerializeField] private List<TitleButton> titleButtons = new();
        [SerializeField] private RectTransform defaultPos;
        [SerializeField] private RectTransform targetImage;

        [SerializeField] private Sprite Point;
        [SerializeField] private Sprite Hand;
        
        private Vector3 lastPoint;
        private RectTransform rt;
        private Image img;
        private void Awake()
        {
            rt = GetComponent<RectTransform>();
            img = GetComponent<Image>();
        }
        
        private void Update()
        {
            if (Mouse.current == null)
                return;

            bool isInside =
                RectTransformUtility.RectangleContainsScreenPoint(
                    targetImage,
                    Mouse.current.position.ReadValue(),
                    null
                );

            Vector3 nextPoint = isInside ? lastPoint : defaultPos.anchoredPosition;
            Sprite nextSprite = isInside ? Hand : Point;
            
            foreach (var btn in titleButtons)
            {
                if (btn.isPointerOn)
                {
                    nextPoint = btn.MousePos;
                    break;
                }
            }
            
            if (nextPoint == lastPoint)
                return;
            
            Sequence seq = DOTween.Sequence();
            
            seq.Append(rt.DOAnchorPos(nextPoint, 0.25f).SetEase(Ease.OutQuad));
            seq.AppendCallback(() =>
            {
                img.sprite = nextSprite;
            });

            seq.Play();

            lastPoint = nextPoint;
        }
    }
}
