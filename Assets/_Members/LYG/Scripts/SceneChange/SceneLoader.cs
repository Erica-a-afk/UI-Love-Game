using System;
using System.Collections.Generic;
using System.Linq;
using DevLib.ServiceLocator;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Members.LYG.Scripts.SceneChange
{
        [Serializable]
        public struct SceneStruct
        {
                public SceneType sceneType;
                public string sceneName;
        }

        public class SceneLoader : MonoBehaviour, ISceneLoader
        {
                [SerializeField] private List<SceneStruct> _sceneList = new();

                private void Awake()
                {
                        if (ServiceLocator.Get<ISceneLoader>() != null) 
                        {
                                Destroy(this);
                        }
                        else
                        {
                                ServiceLocator.Register<ISceneLoader>(this);
                                DontDestroyOnLoad(this);
                        }
                }

                private void OnDestroy()
                {
                        ServiceLocator.Unregister<ISceneLoader>();
                }

                public void LoadScene(SceneType type)
                {
                        SceneManager.LoadScene(GetSceneName(type));
                }

                private string GetSceneName(SceneType type)
                {
                        return (from scene in _sceneList where scene.sceneType == type select scene.sceneName)
                                .FirstOrDefault();
                }
        }
}