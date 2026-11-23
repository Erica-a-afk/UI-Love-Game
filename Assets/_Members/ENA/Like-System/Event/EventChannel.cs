using System;
using UnityEngine;

namespace _Members.ENA.Like_System.Event
{
    [CreateAssetMenu(fileName = "EventChannel", menuName = "Present/new Event")]
    public class EventChannel : ScriptableObject
    {
        public event Action<Present,UIType> OnPresent;

        public void RaiseOnPresent(Present present,UIType type)
        {
            OnPresent?.Invoke(present, type);
        }
    }
}
