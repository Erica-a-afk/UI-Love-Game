using System;
using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYG.Scripts.SceneChange
{
        public class SceneChanger:MonoBehaviour
        {
                public void ChangeScene(int typeNum)
                {
                        SceneType type = (SceneType)typeNum;
                        ServiceLocator.Get<ISceneLoader>().LoadScene(type);
                }

                public void Exit()
                {
                        Application.Quit();
                }
        }
}