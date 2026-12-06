using System;
using _Members.LYG.Scripts.SaveSystem;
using _Members.LYG.Scripts.SceneChange;
using Cysharp.Threading.Tasks;
using DevLib.ServiceLocator;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.LYW._01.Scripts.NewGame
{
    [Serializable]
    public struct ConstPlayerData
    {
        public ConstPlayerData(string name)
        {
            Name = name;
        }

        public string Name;
    }

    public class AcceptName : MonoBehaviour
    {
        [SerializeField] private TMP_InputField input;
        [SerializeField] private TMP_Text backText;
        [SerializeField] private Image fadeImage;
    
        private void Update()
        {
            if (Keyboard.current== null) return;

            if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
            {
                Save().Forget();
            }
        }

        private async UniTask Save()
        {
            await UniTask.WaitForSeconds(0.05f);
            
            var data = new ConstPlayerData(input.text.Replace(" ", ""));
                
            ServiceLocator.Get<SaveManager>().Save(data, "ConstPlayerData");
            Debug.Log("ConstPlayerData 저장됨.");
            input.text = data.Name;
            backText.text = data.Name;

            var rect = backText.rectTransform;
            var size = backText.GetPreferredValues(data.Name);
            
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = new Vector2(-size.x * 0.5f, 0f);

            rect.localScale = Vector3.one;
            backText.alpha = 1f;
            
            DOTween.Sequence()
                .Append(rect.DOScale(1.3f, 1f))
                .Join(backText.DOFade(0f, 1f))
                .AppendInterval(0.5f)
                .Append(fadeImage.DOFade(1f, 1f))
                .JoinCallback(() => { fadeImage.raycastTarget = true; })
                .AppendCallback(() => { ServiceLocator.Get<ISceneManager>().LoadScene(SceneType.GameScene); });
        }
    }
}