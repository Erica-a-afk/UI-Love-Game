using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

namespace _Members.ENA.Like_System
{
    public class LikeButton : MonoBehaviour,IDragHandler,IEndDragHandler,IBeginDragHandler,IPointerDownHandler,IPointerUpHandler
    {
        public Image sprite;
        public Present presentData;
        [SerializeField] RectTransform Parent;
        CanvasGroup canvasGroup;
        private new Camera camera;
        public int count;
        public TextMeshProUGUI countText;
        public Vector2 StartPos;
        private Vector2 offset;
        public bool isDisabled;
        public void Enable()
        {
            isDisabled = false;
            gameObject.GetComponent<Image>().DOFade(1f, 0.1f);
            sprite.DOFade(1f, 0.1f);
            sprite.sprite = presentData.Icon;
        }
        public void Disable()
        {
            isDisabled = true;
            gameObject.GetComponent<Image>().DOFade(0.3f, 0.1f);
            sprite.DOFade(0f, 0.1f);
        }
        public void OnDrag(PointerEventData eventData)
        {
            if (isDisabled) return;
            Vector2 mousePos = Mouse.current.position.ReadValue();
            camera.ScreenToWorldPoint(mousePos);
            transform.position = mousePos-offset;
        }
        private void Start()
        {
            sprite = GetComponentsInChildren<Image>()[1];
            Parent = FindFirstObjectByType<GridLayoutGroup>().transform.GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            camera = Camera.main;
        }
        public void OnEndDrag(PointerEventData eventData)
        {
            if (isDisabled) return;
            transform.DOKill();
            LayoutRebuilder.ForceRebuildLayoutImmediate(Parent);
            canvasGroup.blocksRaycasts = true;
        }
        public void OnBeginDrag(PointerEventData eventData)
        {
            canvasGroup.blocksRaycasts = false;
        }
        public void OnPointerDown(PointerEventData eventData)
        {
            if (isDisabled) return;
            canvasGroup.blocksRaycasts = true;
            Vector2 mousePos = Mouse.current.position.ReadValue();
            StartPos = transform.position;
            camera.ScreenToWorldPoint(mousePos);
            offset = mousePos - StartPos;
            transform.position = mousePos-offset;
        }
        public void OnPointerUp(PointerEventData eventData)
        {
            if (isDisabled) return;
            transform.DOKill();
            LayoutRebuilder.ForceRebuildLayoutImmediate(Parent);
        }

        public void SetCount(int i)
        {
            count += i;
            countText.text = count.ToString();
        }
    }
}