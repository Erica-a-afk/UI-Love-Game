using _Members.LYG.Scripts.SaveSystem;
using DevLib.ServiceLocator;
using UnityEngine;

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

                public void A_0Reload() => ChangeScene(SceneType.This);
                public void A_1Lobby() => ChangeScene(SceneType.Lobby);
                public void A_2NewStart() => ChangeScene(SceneType.NewStart);
                public void A_3MainMenu() => ChangeScene(SceneType.MainMenu);
                public void A_4Talk() => ChangeScene(SceneType.Talk);
                public void A_5Tutorial() => ChangeScene(SceneType.Tutorial);
                public void A_6GlitchBoss() => ChangeScene(SceneType.Glitch);
                public void A_7TroiBoss() => ChangeScene(SceneType.Troi);
                public void A_8CihBoss() => ChangeScene(SceneType.Cih);
                public void A_9Exit() => Exit();
        }
}