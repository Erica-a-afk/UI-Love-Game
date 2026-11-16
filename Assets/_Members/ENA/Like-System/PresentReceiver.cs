using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _Members.ENA.Like_System
{
    public class PresentReceiver : MonoBehaviour,IDropHandler
    {
        public event Action<Present> OnPresent;
        public Present presentData;
        public void OnDrop(PointerEventData eventData)
        {
            eventData.pointerDrag.gameObject.TryGetComponent(out LikeButton button);
            if (button)
            {
                presentData = button.presentData;
                OnPresent?.Invoke(presentData);
            }
        }
    }
}