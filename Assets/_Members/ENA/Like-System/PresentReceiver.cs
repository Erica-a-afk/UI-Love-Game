using System;
using _Members.ENA.Like_System.Event;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _Members.ENA.Like_System
{
    public class PresentReceiver : MonoBehaviour,IDropHandler
    {
        public EventChannel eventChannel;
        public UIType uiType;
        public void OnDrop(PointerEventData eventData)
        {
            eventData.pointerDrag.gameObject.TryGetComponent(out LikeButton button);
            if (button)
            {
                Present present = button.presentData;
                eventChannel.RaiseOnPresent(present, uiType);
            }
        }
    }
}