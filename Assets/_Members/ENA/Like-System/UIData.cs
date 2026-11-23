using System;

namespace _Members.ENA.Like_System
{
    [Serializable]
    public class UILikeData
    {
        public string[] Favorite;
        public string[] Like;
        public string[] Normal;
        public string[] Hate;
    }
    [Serializable]
    public class UIData
    {
        public UILikeData[] Settings;
        public UILikeData[] Info;
        public UILikeData[] Main;
        public UILikeData[] Scene;
    }
}