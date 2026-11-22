using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.ENA.Like_System
{
    public class LikeData : MonoBehaviour
    {
        [Serializable]
        public struct Likeablity
        {
            [SerializeField] public PresentType presentType;
            [SerializeField] public LikeType likeType;
        }
        [Header("-------------UI Data")]
        [SerializeField] private UIData uiData;
        [SerializeField] private List<Likeablity> SettingPool = new();
        [SerializeField] private List<Likeablity> InfoPool = new();
        [SerializeField] private List<Likeablity> MainPool = new();
        [SerializeField] private List<Likeablity> ScenePool = new();
            
        [Header("-------------Present Data")]
        public Dictionary<UIType, List<Likeablity>> giftPool;

        private void Awake()
        {
            ReadJson();
            giftPool = new()
            {
                { UIType.Setting, SettingPool },
                { UIType.Info, InfoPool },
                { UIType.Main, MainPool },
                { UIType.Scene, ScenePool }
            };
        }

        private void Start()
        {
            InitItem(UIType.Setting);
            InitItem(UIType.Info);
            InitItem(UIType.Main);
            InitItem(UIType.Scene);
        }

        private void ReadJson()
        {
            TextAsset likeAsset = Resources.Load<TextAsset>("LikeJS");
            uiData = JsonUtility.FromJson<UIData>(likeAsset.text);
        }
        public void InitItem(UIType type)
        {
            UILikeData[] e;
            List<Likeablity> list;
            switch (type)
            {
                case UIType.Setting:
                    e = uiData.Settings;
                    list = giftPool[UIType.Setting];
                    break;
                case UIType.Info:
                    e=uiData.Info;
                    list = giftPool[UIType.Info];
                    break;
                case UIType.Scene:
                    e=uiData.Scene;
                    list = giftPool[UIType.Scene];
                    break;
                case UIType.Main:
                    e=uiData.Main;
                    list = giftPool[UIType.Main];
                    break;
                default:
                    e =null;
                    list = null;
                    Debug.Log("UIType이 잘못 들어갔어요");
                    break;
            }
            if (e == null) return;
            foreach (UILikeData a in e)
            {
                Likeablity item = new  Likeablity();
                foreach (var t in a.Favorite)
                {
                    item.likeType = LikeType.Favorite;
                    item.presentType = Enum.Parse<PresentType>(t);
                    list?.Add(item);
                }
                foreach (var t in a.Like)
                {
                    item.likeType = LikeType.Like;
                    item.presentType = Enum.Parse<PresentType>(t);
                    list?.Add(item);
                }
                foreach (var t in a.Normal)
                {
                    item.likeType = LikeType.Normal;
                    item.presentType = Enum.Parse<PresentType>(t);
                    list?.Add(item);
                }
                foreach (var t in a.Hate)
                {
                    item.likeType = LikeType.Hate;
                    item.presentType = Enum.Parse<PresentType>(t);
                    list?.Add(item);
                }
            }
        }

        public LikeType? GetResult(UIType uiType, PresentType presentType)
        {
            if (!giftPool.TryGetValue(uiType, out var like))
            {
                return null;
            }
            int index = like.FindIndex(x=> x.presentType == presentType);
            if (index == -1) return null;
            return like[index].likeType;
        }
    }
}