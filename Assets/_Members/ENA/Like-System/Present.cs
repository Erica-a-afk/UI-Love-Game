using System;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.ENA.Like_System
{
    [CreateAssetMenu(fileName = "Present", menuName = "Present/new Present")]
    public class Present : ScriptableObject, IPresent
    {
        [field: SerializeField]
        public PresentType Type { get;private set; }
        [field: SerializeField]
        public string Name { get;private set; }
        [field: SerializeField]
        public string Desc { get;private set; }
        [field: SerializeField]
        public Sprite Icon { get;private set; }
        [field: SerializeField]
        public int Price { get;private set; }
        [field: SerializeField]
        public GameObject Count { get; set; }
        [field: SerializeField]
        public int DefaultLike { get; private set; }
    }
    public enum PresentType
    {
        Deco,Record,Game,Music,Memory,PC,Setting,Info,Main,Scene
    }
    public interface IPresent
    {
        public PresentType Type { get;}
        public string Name { get;}
        public string Desc { get;}
        public Sprite Icon { get;}
        public int Price { get; }
        public GameObject Count { get; }
        public int DefaultLike { get; }
    }
    
}