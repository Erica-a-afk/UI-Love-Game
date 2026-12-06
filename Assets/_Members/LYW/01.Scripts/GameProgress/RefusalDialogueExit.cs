using _01._Scripts.TextBoxScripts;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.LYW.GameProgress
{
    public class RefusalDialogueExit : MonoBehaviour
    {
        [SerializeField] private Texter texter;
        private bool waiting;

        public void AfterRefusal()
        {
            if (waiting) return;
            waiting = true;
            ExitAfterDialogue().Forget();
        }

        private async UniTask ExitAfterDialogue()
        {
            await UniTask.Yield();
            await UniTask.WaitUntil(() => !texter.IsPlaying, cancellationToken: destroyCancellationToken);
            Debug.Log("거절 후속 대화 완료: 게임 종료");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
