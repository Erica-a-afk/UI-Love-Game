using System;
using System.Collections.Generic;
using _01._Scripts.TextBoxScripts.Structs;
using UnityEngine;

namespace _01._Scripts.TextBoxScripts.SO
{
    [CreateAssetMenu(fileName = "CharacterTankSO", menuName = "SO/CharacterTankSO", order = 0)]
    public class CharacterTankSO : ScriptableObject
    {
        [Range(1, 100)] public int characterCount;
        
        public List<CharacterType> characterName = new List<CharacterType>();
        public List<CharacterSO> characterSO = new List<CharacterSO>();
        
        public CharacterSO GetItem(CharacterType character)
        {
            for (int i = 0; i < characterCount; i++)
            {
                if (characterName[i] == character)
                {
                    return characterSO[i];
                }
            }
            return null;
        }
        
        private void OnValidate()
        {
            characterCount = Mathf.Clamp(characterCount, 1, 100);

            ResizeList(characterName, characterCount);
            ResizeList(characterSO, characterCount);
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