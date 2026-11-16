using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _01._Scripts
{
    public class RestartTaskTest : MonoBehaviour
    {
        private CancellationTokenSource _cts;

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Restart();
            }
        }

        private void Restart()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        
            _cts = new CancellationTokenSource();

            CountAsync(_cts.Token).Forget();
        }

        private async UniTask CountAsync(CancellationToken token)
        {
            Debug.Log("타이머 시작!");

            bool canceled = await UniTask
                .Delay(
                    TimeSpan.FromSeconds(3),
                    cancellationToken: token
                )
                .SuppressCancellationThrow();

            if (canceled)
            {
                Debug.Log("이전 타이머 취소");
                return;
            }

            Debug.Log("3초 완료!");
        }

        private void OnDestroy()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }
    }
}