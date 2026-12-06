using _Members.LYG.Scripts.SceneChange;
using _01._Scripts.TextBoxScripts;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.LYW.GameProgress
{
    public class BossSceneChangeHelper : SceneChangeHelper
    {
        [SerializeField] private Texter texter;
        [SerializeField] private TextAsset sharedAccess;

        private bool preparing;

        // UnityEvent의 기존 메서드 이름을 유지하면서 입장 전에 기록을 확인한다.
        public new void A_6GlitchBoss() => EnterBoss(SceneType.Glitch);
        public new void A_7TroiBoss() => EnterBoss(SceneType.Troi);
        public new void A_8CihBoss() => EnterBoss(SceneType.Cih);

        private async UniTask PrepareCIH()
        {
            if (preparing || (texter && texter.IsPlaying)) return;
            var data = GameData.Load();
            if (!data.CanPrepareCIH) return;
            if (data.SharedAccessDone)
            {
                base.ChangeScene(SceneType.Cih);
                return;
            }
            if (!texter || !sharedAccess)
            {
                Debug.LogWarning("CIH 출격 준비 대화는 House의 BossSceneEntry에 연결되어 있습니다.", this);
                return;
            }

            preparing = true;
            try
            {
                await texter.StartDialogue(sharedAccess);
                await UniTask.WaitUntil(() => !texter.IsPlaying, cancellationToken: destroyCancellationToken);
                data = GameData.Load();
                data.SharedAccessDone = true;
                data.Save();
            }
            finally
            {
                preparing = false;
            }
        }

        public void EnterBoss(SceneType boss)
        {
            if (boss == SceneType.Cih)
            {
                PrepareCIH().Forget();
                return;
            }
            if (texter && texter.IsPlaying) return;
            if (GameData.Load().IsBossDefeated(boss)) return;
            base.ChangeScene(boss);
        }
    }
}
