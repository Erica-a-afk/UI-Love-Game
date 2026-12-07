using _Members.LYG.Scripts.SaveSystem;
using DevLib.ServiceLocator;
using _Members.LYG.Scripts.Settings;
using _Members.LYG.Scripts.UISELECT;
using UnityEngine;
using _Members.LYW.GameProgress;
using _Members.LYW._01.Scripts.NewGame;

namespace _Members.LYG.Scripts.SceneChange
{
        public class SceneChangeHelper : MonoBehaviour
        {
                public void ChangeScene(SceneType type)
                {
                        Time.timeScale = 1f;
                        ServiceLocator.Get<ISceneManager>().LoadScene(type);
                }
                
                private void Exit()
                {
                        ServiceLocator.Get<SaveManager>().SaveAll();
                        Application.Quit();
                }

                public bool CanContinueGame => TryGetContinueScene(out _);

                private bool TryGetContinueScene(out SceneType destination)
                {
                        destination = SceneType.GameScene;
                        var saves = ServiceLocator.Get<SaveManager>();
                        if (!saves) return false;
                        if (saves.CanLoad<GameData>("GameData"))
                        {
                                var progress = saves.Load<GameData>("GameData");
                                if (progress.GlitchDefeated || progress.TrojanDefeated || progress.CIHDefeated)
                                {
                                        destination = SceneType.House;
                                        return true;
                                }
                        }
                        return saves.CanLoad<ConstPlayerData>("ConstPlayerData")
                                && !string.IsNullOrWhiteSpace(saves.Load<ConstPlayerData>("ConstPlayerData").Name);
                }

                public void ContinueGame()
                {
                        if (TryGetContinueScene(out var destination)) ChangeScene(destination);
                }
                public void A_0Reload() => ChangeScene(SceneType.This);
                public void A_1Lobby() => ChangeScene(SceneType.Lobby);
                public void A_2NewStart()
                {
                        var saves = ServiceLocator.Get<SaveManager>();
                        if (!saves)
                        {
                                Debug.LogError("새 게임을 시작할 SaveManager가 없습니다.", this);
                                return;
                        }
                        if (!saves.DeleteAll()) return;

                        // 파일 삭제 후 메모리에 남은 값이 다시 저장되지 않도록 초기화합니다.
                        var selection = ServiceLocator.Get<UISelectManager>();
                        if (selection) selection.data = default;
                        ServiceLocator.Get<EnvironmentSettingsManager>()?.Load();
                        ChangeScene(SceneType.NewStart);
                }
                public void A_3MainMenu() => ChangeScene(SceneType.MainMenu);
                public void A_4Talk() => ChangeScene(SceneType.Talk);
                public void A_5Tutorial() => ChangeScene(SceneType.Tutorial);
                public void A_6GlitchBoss() => ChangeScene(SceneType.Glitch);
                public void A_7TroiBoss() => ChangeScene(SceneType.Troi);
                public void A_8CihBoss() => ChangeScene(SceneType.Cih);
                public void A_9Exit() => Exit();
        }
}