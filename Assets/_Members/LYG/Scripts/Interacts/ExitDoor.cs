using _Members.LYG.Scripts.Agent.Player.Interactable;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.LYG.Scripts.Interacts
{
        public class ExitDoor : MonoBehaviour, IInteractable
        {
                [SerializeField] private string text = "F를 눌러 나가기";
                [SerializeField] private float fadeDuration;
                [SerializeField] private TMP_Text tmp;
                [SerializeField] private UnityEvent sceneChange;
                
                public void Interact()
                {
                        sceneChange?.Invoke();
                }

                public void Show()
                {
                        tmp.text = text;
                        tmp.DOFade(1f, fadeDuration);
                }

                public void Hide()
                {
                        tmp.DOFade(0f, fadeDuration);
                }
        }
}