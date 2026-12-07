using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DevLib.ServiceLocator;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Members.LYG.Scripts.SaveSystem
{
        
        public class SaveManager : MonoBehaviour
        {
                private string _savePath;
                private List<ISavable> _saves = new();
                
                private void Awake()
                {
                        _savePath = Application.persistentDataPath;
                        if (ServiceLocator.Get<SaveManager>() != null) 
                        {
                                Destroy(this);
                        }
                        else
                        {
                                ServiceLocator.Register<SaveManager>(this);
                                DontDestroyOnLoad(this);
                                SceneManager.sceneLoaded += SceneLoaded;
                                BindSaves();
                        }
                }

                private void SceneLoaded(Scene scene, LoadSceneMode mode)
                {
                        BindSaves();       
                }
                
                private void BindSaves()
                {
                        _saves = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).OfType<ISavable>().ToList();
                }
                
                public void Save<T>(T st, string name) where T : struct
                {
                        try
                        {
                                if (string.IsNullOrWhiteSpace(name))
                                        throw new ArgumentException("저장 중 파일 이름이 비었음.", nameof(name));
                                
                                string path = Path.Combine(_savePath, name + ".json");

                                string json = JsonUtility.ToJson(st, true);

                                File.WriteAllText(path, json);
                        }
                        catch (Exception e)
                        {
                                Debug.LogError($"저장 중 오류: {e.Message}");
                        }
                }

                public bool DeleteAll()
                {
                        try
                        {
                                if (string.IsNullOrWhiteSpace(_savePath))
                                        throw new InvalidOperationException("저장 경로가 초기화되지 않았습니다.");
                                if (!Directory.Exists(_savePath)) return true;
                                foreach (string file in Directory.EnumerateFiles(_savePath, "*.json", SearchOption.TopDirectoryOnly))
                                        File.Delete(file);
                                return true;
                        }
                        catch (Exception exception)
                        {
                                Debug.LogError($"저장 데이터 초기화 실패: {exception.Message}", this);
                                return false;
                        }
                }
                public void SaveAll()
                {
                        foreach (var s in _saves)
                        {
                                s.Save();
                        }
                }

                public bool CanLoad<T>(string name) where T : struct
                {
                        try
                        {
                                if (string.IsNullOrWhiteSpace(name))
                                        throw new ArgumentException("불러오던 중 파일 이름이 비었음.", nameof(name));
                                
                                string path = Path.Combine(_savePath, name + ".json");

                                if (!File.Exists(path) || !Directory.Exists(_savePath))
                                        return false;

                                return true;
                        }
                        catch (Exception e)
                        {
                                Debug.LogError($"불러오던 중 오류: {e.Message}");
                                return false;
                        }
                }
                
                public T Load<T>(string name) where T : struct
                {
                        try
                        {
                                if (string.IsNullOrWhiteSpace(name))
                                        throw new ArgumentException("불러오던 중 파일 이름이 비었음.", nameof(name));
                                
                                string path = Path.Combine(_savePath, name + ".json");

                                string json = File.ReadAllText(path);

                                return JsonUtility.FromJson<T>(json);
                        }
                        catch (Exception e)
                        {
                                Debug.LogError($"불러오던 중 오류: {e.Message}");
                                return new T();
                        }
                }
                
                public void LoadAll()
                {
                        foreach (var s in _saves)
                        {
                                s.Load();
                        }
                }

                private void OnDestroy()
                {
                        if(ServiceLocator.Get<SaveManager>() == this)
                        {
                                SceneManager.sceneLoaded -= SceneLoaded;
                                ServiceLocator.Unregister<SaveManager>();
                        }
                }
        }
}