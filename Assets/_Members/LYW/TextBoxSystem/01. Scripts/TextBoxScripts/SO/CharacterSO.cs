using System;
using System.Collections.Generic;
using _01._Scripts.TextBoxScripts.Structs;
using UnityEngine;

namespace _01._Scripts.TextBoxScripts.SO
{
    [CreateAssetMenu(fileName = "CharacterSO", menuName = "SO/CharacterSO", order = 0)]
    public class CharacterSO : ScriptableObject
    {
        public Sprite textBox;
        public string characterName;
        
        [Range(1, 100)] public int emotionCount;
        
        public List<EmotionType> characterEmotions = new List<EmotionType>();
        public List<Sprite> characterEmotionSprites = new List<Sprite>();

        public Sprite GetItem(EmotionType emotion)
        {
            for (int i = 0; i < emotionCount; i++)
            {
                if (characterEmotions[i] == emotion)
                {
                    return characterEmotionSprites[i];
                }
            }
            return null;
        }
        
        private void OnValidate()
        {
            emotionCount = Mathf.Clamp(emotionCount, 1, 100);

            ResizeList(characterEmotions, emotionCount);
            ResizeList(characterEmotionSprites, emotionCount);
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