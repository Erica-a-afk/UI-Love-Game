using System;
using _01._Scripts.TextBoxScripts;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace _Members.LYW._01.Scripts.NewGame
{
    public class NewStartTextSequence : MonoBehaviour
    {
        [SerializeField] private TextPrinter[] texts;
        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private AcceptName acceptName;
        [SerializeField] private float characterInterval = 0.04f;
        [SerializeField] private float textInterval = 0.3f;

        private void Awake()
        {
            foreach (var printer in texts)
                printer.GetComponent<TMP_Text>().maxVisibleCharacters = 0;

            nameInput.gameObject.SetActive(false);
            acceptName.enabled = false;
        }

        private void Start() => Play().Forget();

        private async UniTask Play()
        {
            // TextPrinter.Start의 초기화가 끝난 뒤 순서대로 출력한다.
            await UniTask.Yield();
            for (int i = 0; i < texts.Length; i++)
            {
                texts[i].GetComponent<TMP_Text>().ForceMeshUpdate();
                await texts[i].Print(characterInterval, destroyCancellationToken);
                if (i < texts.Length - 1)
                    await UniTask.Delay(TimeSpan.FromSeconds(textInterval), cancellationToken: destroyCancellationToken);
            }

            nameInput.gameObject.SetActive(true);
            acceptName.enabled = true;
            nameInput.ActivateInputField();
        }
    }
}
