using System;
using Unity.VisualScripting;
using UnityEngine;

namespace _Members.ENA.Like_System
{
    public class LikeManage : MonoBehaviour
    {
        private int setting;
        public int Setting
        {
            get => setting;
            private set
            {
                if (setting + value <= 100)
                    setting += value;
                else
                    setting = 100;
            }
        }

        private int main;
        public int Main
        {
            get => main;
            private set
            {
                if (main + value <= 100)
                    main += value;
                else
                    main = 100;
            }
        }

        private int scene;
        public int Scene
        {
            get => scene;
            private set
            {
                if (scene + value <= 100)
                    scene += value;
                else
                    scene = 100;
            }
        }

        private int info;
        public int Info
        {
            get => info;
            private set
            {
                if (info + value <= 100)
                    info += value;
                else
                    info = 100;
            }
        }
        public UIType currentUI;

        public void AddLike(LikeType? likeType,Present present)
        {
            float multiplier = 1f;
            int value = 0;
            if (likeType == null) return;
            switch (likeType)
            {
                case LikeType.Favorite:
                    multiplier = 2f;
                    break;
                case LikeType.Like:
                    multiplier = 1.5f;
                    break;
                case LikeType.Normal:
                    multiplier = 1f;
                    break;
                case LikeType.Hate:
                    multiplier = 0.5f;
                    break;
            }
            value = (int)Math.Round(present.DefaultLike * multiplier, MidpointRounding.AwayFromZero);
            switch (currentUI)
            {
                case UIType.Setting:
                    Setting = value;
                    break;
                case UIType.Info:
                    Info = value;
                    break;
                case UIType.Main:
                    Main = value;
                    break;
                case UIType.Scene:
                    Scene = value;
                    break;
            }
            Debug.Log($"{value},{likeType}");
        }
    }
}