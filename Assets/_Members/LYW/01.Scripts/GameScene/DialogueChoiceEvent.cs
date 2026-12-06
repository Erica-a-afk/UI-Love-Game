using System;
using UnityEngine;
using UnityEngine.Events;

namespace _01._Scripts.TextBoxScripts
{
    [Serializable]
    public class DialogueChoiceEvent
    {
        public TextAsset csv;
        [Min(0)] public int buttonIndex;
        public TextAsset nextCsv;
        public UnityEvent onSelected = new UnityEvent();
    }
}
