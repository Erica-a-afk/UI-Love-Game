using System;
using System.Collections;
using System.Collections.Generic;
using _Members.ENA.Like_System.Event;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.ENA.Like_System
{
    public enum UIType
    {
        Setting,Info,Main,Scene,None
    }

    public enum LikeType
    {
        Favorite,Like,Normal,Hate,None
    }
    public class LikeSystem : MonoBehaviour
    {
        private LikeManage likeManage;
        private LikeData data;
        public EventChannel[] uiPresentEvent;
        void Awake()
        {
            likeManage = GetComponent<LikeManage>();
            data = GetComponent<LikeData>();
        }

        void Start()
        {
            foreach (var items in uiPresentEvent)
            {
                items.OnPresent += PresentHandle;
            }
        }

        void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                foreach ( var items in ButtonPool.Instance.PresentSO)
                    ButtonPool.Instance.Count(1,items);
            }
        }

        void OnDestroy()
        {
            foreach (var items in uiPresentEvent)
            {
                items.OnPresent -= PresentHandle;
            }
        }
        public void PresentHandle(Present present,UIType type)
        {
            likeManage.currentUI = type;
            likeManage.AddLike(data.GetResult(likeManage.currentUI, present.Type), present);
            ButtonPool.Instance.Count(-1,present);
        }
    }
}
