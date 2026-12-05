using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _Members.LYG.Scripts.UI
{
        public class SizeChanger:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
        {
                private Vector3 MyScale{get;set;}
                [field: SerializeField] private float MaxSize { get; set; } = 1.15f;
                [field: SerializeField] private float Speed { get; set; } = 0.7f;
                public void OnPointerEnter(PointerEventData eventData)
                {
                        transform.DOScale(Vector3.one * MaxSize, Speed);
                }

                public void OnPointerExit(PointerEventData eventData)
                {
                        transform.DOScale(MyScale, Speed);
                }

                private void OnEnable()
                {
                        MyScale = transform.localScale;
                }
        }
}