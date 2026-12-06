using _Members.LYG.Scripts.SceneChange;

namespace _Members.LYW.GameProgress
{
    public class BossSceneChangeHelper : SceneChangeHelper
    {
        // UnityEvent의 기존 메서드 이름을 유지하면서 입장 전에 기록을 확인한다.
        public new void A_6GlitchBoss() => EnterBoss(SceneType.Glitch);
        public new void A_7TroiBoss() => EnterBoss(SceneType.Troi);
        public new void A_8CihBoss() => EnterBoss(SceneType.Cih);

        private void EnterBoss(SceneType boss)
        {
            if (GameData.Load().IsBossDefeated(boss)) return;
            base.ChangeScene(boss);
        }
    }
}
