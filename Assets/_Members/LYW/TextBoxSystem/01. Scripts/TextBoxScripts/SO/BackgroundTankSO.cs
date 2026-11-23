using System;
using System.Collections.Generic;
using _01._Scripts.TextBoxScripts.Structs;
using UnityEngine;

namespace _01._Scripts.TextBoxScripts.SO
{
    [CreateAssetMenu(fileName = "BackgroundTankSO", menuName = "SO/BackgroundTankSO", order = 0)]
    public class BackgroundTankSO : ScriptableObject
    {
        [Range(1, 100)] public int backgroundCount = 0;
        
        public List<BackgroundImageType> backgroundImageTypes = new List<BackgroundImageType>();
        public List<Sprite> sprites = new List<Sprite>();
        
        public Sprite GetItem(BackgroundImageType backgroundImage)
        {
            for (int i = 0; i < backgroundCount; i++)
            {
                if (backgroundImageTypes[i] == backgroundImage)
                {
                    return sprites[i];
                }
            }
            return null;
        }
        
        private void OnValidate()
        {
            backgroundCount = Mathf.Clamp(backgroundCount, 1, 100);

            ResizeList(backgroundImageTypes, backgroundCount);
            ResizeList(sprites, backgroundCount);
        }

        private void ResizeList<T>(List<T> list, int size, T defaultValue = default)
        {
            while (list.Count < size)
                list.Add(defaultValue);

            while (list.Count > size)
                list.RemoveAt(list.Count - 1);
        }

        private void ResizeList<T>(List<T> list, int size, Func<T> factory)
        {
            while (list.Count < size)
                list.Add(factory());

            while (list.Count > size)
                list.RemoveAt(list.Count - 1);
        }
    }
}