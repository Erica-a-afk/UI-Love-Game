using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYG.Scripts.SceneChange
{
        public class SceneChanger : MonoBehaviour
        {
                public void ChangeScene(int typeNum)
                {
                        var type = (SceneType)typeNum;
                        ServiceLocator.Get<ISceneLoader>().LoadScene(type);
                }

                public void Exit()
                {
                        Application.Quit();
                }
        }
}