using System;
using System.IO;
using System.Linq;
using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYG.Scripts.SaveSystem
{
        
        public class SaveManager : MonoBehaviour
        {
                private string _savePath;
                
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
                        }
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

                public bool CanLoad<T>(string name) where T : struct
                {
                        try
                        {
                                if (string.IsNullOrWhiteSpace(name))
                                        throw new ArgumentException("불러오던 중 파일 이름이 비었음.", nameof(name));
                                
                                string path = Path.Combine(_savePath, name + ".json");

                                if (!File.Exists(path) || !Directory.Exists(path))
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

                private void OnDestroy()
                {
                        ServiceLocator.Unregister<SaveManager>();
                }
        }
}