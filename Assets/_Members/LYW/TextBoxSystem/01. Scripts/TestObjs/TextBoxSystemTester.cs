using System;
using _01._Scripts.TextBoxScripts;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _01._Scripts.TestObjs
{
    public class TextBoxSystemTester : MonoBehaviour
    {
        [SerializeField] private Texter texter;
        [SerializeField] private TextAsset csv;

        private void Start()
        {
            texter.StartDialogue(csv).Forget();
        }
    }
}