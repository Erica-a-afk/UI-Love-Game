using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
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
                [SerializeField] private string _loadingSceneName = "LoadingScene";
                [SerializeField] private float minLoadingTime;
                [SerializeField] private bool _useLoadingScene = true;

                private bool _isLoading;
                private float _loadedTime;
                public float LoadingProgress { get; private set; }
                
                private void Awake()
                {
                        if (ServiceLocator.Get<ISceneLoader>() != null) 
                        {
                                Destroy(this);
                        }
                        else
                        {
                                ServiceLocator.Register<ISceneLoader>(this);
                                DontDestroyOnLoad(gameObject);
                        }
                }

                private void Update()
                {
                        if (_useLoadingScene)
                        {
                                _loadedTime = Mathf.Min(_loadedTime + Time.unscaledDeltaTime, minLoadingTime);
                        }
                }

                private async UniTask LoadSceneAsync(string sceneName)
                {
                        if (_isLoading) return;

                        _isLoading = true;
                        _loadedTime = 0f;
                        LoadingProgress = 0f;
                        
                        try
                        {
                                await SceneManager.LoadSceneAsync(_loadingSceneName).ToUniTask();
                                
                                _loadedTime = 0f;
                                
                                AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

                                operation.allowSceneActivation = false;

                                while (operation.progress < 0.9f || _loadedTime < minLoadingTime)
                                {
                                        LoadingProgress = Mathf.Clamp01(operation.progress / 0.9f);

                                        await UniTask.Yield();
                                }

                                LoadingProgress = 1f;
                                operation.allowSceneActivation = true;

                                await operation.ToUniTask();
                        }
                        finally
                        {
                                _isLoading = false;
                        }
                }

                private void OnDestroy()
                {
                        ServiceLocator.Unregister<ISceneLoader>();
                }

                public void LoadScene(SceneType type)
                {
                        if (type == SceneType.This)
                                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                        else
                        {
                                if (_useLoadingScene)
                                {
                                        LoadSceneAsync(GetSceneName(type)).Forget();
                                }
                                else
                                {
                                        SceneManager.LoadScene(GetSceneName(type));
                                }
                        }
                }

                private string GetSceneName(SceneType type)
                {
                        return (from scene in _sceneList where scene.sceneType == type select scene.sceneName).FirstOrDefault();
                }
        }
}