using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _01._Scripts.TextBoxScripts
{
    [RequireComponent(typeof(Image))]
    public class CompleteArrow : MonoBehaviour
    {
        public bool enable = false;
        private Image image;
        public CancellationTokenSource cts = new();

        private Color originColor;
        private Color alpha0originColor;

        private void Awake()
        {
            image = GetComponent<Image>();
            originColor = image.color;
            alpha0originColor = new Color(originColor.r, originColor.g, originColor.b, 0);
        }

        public void EnableArrow()
        {
            DisableArrow();
            
            enable = true;
            image.color = alpha0originColor;
            
            Debug.Log("화살표 켜짐.");
            
            cts = new();
            Fade(cts.Token).Forget();
        }

        public void DisableArrow()
        {
            enable = false;
            image.color = alpha0originColor;

            var token = cts;
            cts = null;
            
            token?.Cancel();
            token?.Dispose();
        }
        
        private async UniTask Fade(CancellationToken token)
        {
            try
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();

                    await image.DOFade(1f, 0.5f)
                        .SetEase(Ease.Linear)
                        .ToUniTask(
                            tweenCancelBehaviour: TweenCancelBehaviour.KillAndCancelAwait,
                            cancellationToken: token
                        );

                    await image.DOFade(0f, 0.5f)
                        .SetEase(Ease.Linear)
                        .ToUniTask(
                            tweenCancelBehaviour: TweenCancelBehaviour.KillAndCancelAwait,
                            cancellationToken: token
                        );
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                
            }
        }
    }
}