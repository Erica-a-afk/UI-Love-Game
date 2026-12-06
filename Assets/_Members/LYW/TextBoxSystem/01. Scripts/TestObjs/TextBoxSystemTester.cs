using _01._Scripts.TextBoxScripts;
using _Members.LYG.Scripts.Agent.Player;
using _Members.LYG.Scripts.SceneChange;
using Cysharp.Threading.Tasks;
using DevLib.ServiceLocator;
using DG.Tweening;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace _01._Scripts.TestObjs
{
    public class TextBoxSystemTester : MonoBehaviour
    {
        [SerializeField] private Texter texter;
        [SerializeField] private TextAsset csv;
        [SerializeField] private bool returnToHouse;
        [SerializeField] private bool houseOnlyAfterGlitch;
        [SerializeField] private Image transitionFade;
        [SerializeField] private BehaviorGraphAgent bossToStart;
        [SerializeField] private PlayableDirector introTimeline;
        [SerializeField] private TextAsset houseNextCsv;

        // shortcut: 재실행 후에도 이어야 한다면 이 표시를 저장 데이터로 옮긴다.
        private static bool houseDialoguePending;
        private static TextAsset pendingHouseCsv;

        private void Start() => Play().Forget();

        private async UniTask Play()
        {
            if (houseOnlyAfterGlitch)
            {
                if (!houseDialoguePending)
                {
                    transform.root.gameObject.SetActive(false);
                    return;
                }
                houseDialoguePending = false;
                if (pendingHouseCsv != null)
                {
                    csv = pendingHouseCsv;
                    pendingHouseCsv = null;
                }
            }

            if (returnToHouse && csv == null && houseNextCsv != null)
            {
                houseDialoguePending = true;
                pendingHouseCsv = houseNextCsv;
                PlayerManager.StopPlayer();
                ServiceLocator.Get<ISceneManager>().LoadScene(SceneType.House);
                return;
            }

            if (bossToStart != null || returnToHouse)
                PlayerManager.StopPlayer();

            if (introTimeline != null)
            {
                var bossBody = bossToStart.GetComponentInParent<Rigidbody2D>();
                bossBody.simulated = false;
                introTimeline.Play();
                await UniTask.WaitUntil(() => introTimeline.state != PlayState.Playing,
                    cancellationToken: destroyCancellationToken);
                bossBody.simulated = true;
            }

            await texter.StartDialogue(csv);
            if (bossToStart == null && !returnToHouse) return;

            await UniTask.WaitUntil(() => !texter.IsPlaying, cancellationToken: destroyCancellationToken);
            if (bossToStart != null)
            {
                PlayerManager.MovePlayer();
                bossToStart.enabled = true;
            }

            if (!returnToHouse) return;
            PlayerManager.StopPlayer();
            transitionFade.enabled = true;
            await transitionFade.DOFade(1f, 0.75f);
            houseDialoguePending = true;
            pendingHouseCsv = houseNextCsv;
            ServiceLocator.Get<ISceneManager>().LoadScene(SceneType.House);
        }
    }
}
