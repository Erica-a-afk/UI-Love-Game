using System;
using DG.Tweening;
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
        public Vector2 StartPos;
        private Vector2 offset;

        public void OnValidate()
        {
            sprite = presentData?.Icon;
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            camera.ScreenToWorldPoint(mousePos);
            transform.position = mousePos-offset;
        }
        private void Start()
        {
            Parent = FindFirstObjectByType<HorizontalLayoutGroup>().transform.GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            count = presentData.Count;
            camera = Camera.main;
        }
        public void OnEndDrag(PointerEventData eventData)
        {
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
            Vector2 mousePos = Mouse.current.position.ReadValue();
            StartPos = transform.position;
            camera.ScreenToWorldPoint(mousePos);
            offset = mousePos - StartPos;
            transform.position = mousePos-offset;
        }
        public void OnPointerUp(PointerEventData eventData)
        {
            transform.DOKill();
            LayoutRebuilder.ForceRebuildLayoutImmediate(Parent);
        }
    }
}