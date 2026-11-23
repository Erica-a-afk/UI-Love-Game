using System;
using _01._Scripts.TextBoxScripts;
using _01._Scripts.TextBoxScripts.Structs;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _01._Scripts.TestObjs
{
    public class TextBoxSystemTester : MonoBehaviour
    {
        [SerializeField] private Texter texter;
        [SerializeField] private TextAsset csv;
        [SerializeField] private TextAsset csv2;
        [SerializeField] private TextAsset csv3;

        private void Update()
        {
            if (Keyboard.current.qKey.wasPressedThisFrame)
                texter.StartDialogue(CsvDataReader<TextData>.ReadData(csv, new TextDataMap())).Forget();
            if (Keyboard.current.wKey.wasPressedThisFrame)
                texter.StartDialogue(CsvDataReader<TextData>.ReadData(csv2, new TextDataMap())).Forget();
            if (Keyboard.current.eKey.wasPressedThisFrame)
                texter.StartDialogue(CsvDataReader<TextData>.ReadData(csv3, new TextDataMap())).Forget();
        }
    }
}