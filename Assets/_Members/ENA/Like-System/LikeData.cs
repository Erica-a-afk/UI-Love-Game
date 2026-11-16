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
        [SerializeField] private Present[] PresentSO;
        private Dictionary<UIType, List<Likeablity>> giftPool;
        [Header("-------------Button")] 
        public GameObject ButtonPrefab;

        public GameObject ButtonParent;
        public ButtonPool pool;

        private void Awake()
        {
            ReadJson();
            pool = ButtonPool.instance;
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
            AddItem(UIType.Setting);
            AddItem(UIType.Info);
            AddItem(UIType.Main);
            AddItem(UIType.Scene);
            pool.MakeButton(ButtonPrefab, PresentSO, ButtonParent);
        }

        private void ReadJson()
        {
            TextAsset likeAsset = Resources.Load<TextAsset>("LikeJS");
            uiData = JsonUtility.FromJson<UIData>(likeAsset.text);
        }
        public void AddItem(UIType type)
        {
            UILikeData[] e;
            List<Likeablity> pool;
            switch (type)
            {
                case UIType.Setting:
                    e = uiData.Settings;
                    pool = giftPool[UIType.Setting];
                    break;
                case UIType.Info:
                    e=uiData.Info;
                    pool = giftPool[UIType.Info];
                    break;
                case UIType.Scene:
                    e=uiData.Scene;
                    pool = giftPool[UIType.Scene];
                    break;
                case UIType.Main:
                    e=uiData.Main;
                    pool = giftPool[UIType.Main];
                    break;
                default:
                    e =uiData.Settings;
                    pool = giftPool[UIType.Setting];
                    Debug.Log("UIType이 잘못 들어갔어요");
                    break;
            }
            foreach (UILikeData a in e)
            {
                Likeablity item = new  Likeablity();
                foreach (var t in a.Favorite)
                {
                    item.likeType = LikeType.Favorite;
                    item.presentType = Enum.Parse<PresentType>(t);
                    pool.Add(item);
                }
                foreach (var t in a.Like)
                {
                    item.likeType = LikeType.Like;
                    item.presentType = Enum.Parse<PresentType>(t);
                    pool.Add(item);
                }
                foreach (var t in a.Normal)
                {
                    item.likeType = LikeType.Normal;
                    item.presentType = Enum.Parse<PresentType>(t);
                    pool.Add(item);
                }
                foreach (var t in a.Hate)
                {
                    item.likeType = LikeType.Hate;
                    item.presentType = Enum.Parse<PresentType>(t);
                    pool.Add(item);
                }
            }
        }

        public LikeType? GetResult(UIType uiType, PresentType presentType)
        {
            if (!giftPool.TryGetValue(uiType, out var like))
            {
                return null;
            }
            like = giftPool[uiType];
            int index = like.FindIndex(x=> x.presentType == presentType);
            if (index == -1) return null;
            return like[index].likeType;
        }
    }
}