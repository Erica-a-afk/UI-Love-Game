using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

namespace _Members.ENA.Like_System
{
    public enum UIType
    {
        Setting,Info,Main,Scene
    }

    public enum LikeType
    {
        Favorite,Like,Normal,Hate
    }
    public class LikeSystem : MonoBehaviour
    {
        public PresentReceiver[] ui;
        private LikeManage likeManage;
        private LikeData data;
        void Awake()
        {
            likeManage = GetComponent<LikeManage>();
            data = GetComponent<LikeData>();
        }

        void Start()
        {
            foreach (var items in ui)
            {
                items.OnPresent += PresentHandle;
            }
        }

        void OnDestroy()
        {
            foreach (var items in ui)
            {
                items.OnPresent -= PresentHandle;
            }
        }
        public void PresentHandle(Present present)
        {
            likeManage.AddLike(data.GetResult(likeManage.currentUI, present.Type), present);
            ButtonPool.instance.Count(-1,present.Name);
        }
    }
}
