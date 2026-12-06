using _01._Scripts.TextBoxScripts;
using _Members.LYG.Scripts.Agent.Player;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _Members.LYW.GameProgress
{
    public class CihEndingTransition : MonoBehaviour
    {
        [SerializeField] private bool queueOnEnable;
        [SerializeField] private Texter texter;
        [SerializeField] private Image fade;

        private static bool pending;

        private void OnEnable()
        {
            if (Application.isPlaying && queueOnEnable) pending = true;
        }

        private void Start()
        {
            if (!queueOnEnable) FinishDialogue().Forget();
        }

        private async UniTask FinishDialogue()
        {
            // 귀환 대화 실행기가 Start에서 재생 여부를 결정한 뒤 확인한다.
            await UniTask.Yield();
            if (!isActiveAndEnabled || !pending) return;
            pending = false;

            await UniTask.WaitUntil(() => texter.IsPlaying, cancellationToken: destroyCancellationToken);
            await UniTask.WaitUntil(() => !texter.IsPlaying, cancellationToken: destroyCancellationToken);
            PlayerManager.SetDialoguePlaying(true);
            fade.raycastTarget = true;
            await fade.DOFade(1f, 0.75f).SetUpdate(true)
                .ToUniTask(cancellationToken: destroyCancellationToken);
            await UniTask.NextFrame(cancellationToken: destroyCancellationToken);
            await SceneManager.LoadSceneAsync("Ending").ToUniTask();
        }
    }
}
