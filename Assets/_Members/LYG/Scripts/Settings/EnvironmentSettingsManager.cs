using System;
using _Members.LYG.Scripts.SaveSystem;
using DevLib.ServiceLocator;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace _Members.LYG.Scripts.Settings
{
        [DefaultExecutionOrder(-100)]
        [DisallowMultipleComponent]
        public sealed class EnvironmentSettingsManager : MonoBehaviour, ISavable
        {
                [Serializable]
                public struct SettingsData
                {
                        public int version;
                        public float masterVolume;
                        public float bgmVolume;
                        public float sfxVolume;
                        public string textSpeed;
                }

                [SerializeField] private AudioMixer audioMixer;
                [SerializeField] private string masterParameter = "MasterVolume";
                [SerializeField] private string bgmParameter = "BgmVolume";
                [SerializeField] private string sfxParameter = "SfxVolume";
                [SerializeField] private string saveFileName = "EnvironmentSettings";
                [SerializeField, Min(0f)] private float saveDelay = 0.25f;

                private SaveManager _saveManager;
                private bool _registered;
                private bool _started;
                private bool _dirty;
                private float _saveAt;

                private static SettingsData Defaults => new SettingsData
                {
                        version = 1, masterVolume = 1f, bgmVolume = 1f, sfxVolume = 1f, textSpeed = "매우 느리게"
                };

                public SettingsData Data { get; private set; } = Defaults;
                public event Action<SettingsData> SettingsChanged;

                private void Awake()
                {
                        var existing = ServiceLocator.Get<EnvironmentSettingsManager>();
                        if (existing && existing != this)
                        {
                                Destroy(gameObject);
                                return;
                        }
                        ServiceLocator.Register(this);
                        _registered = true;
                        DontDestroyOnLoad(gameObject);
                        SceneManager.sceneLoaded += OnSceneLoaded;
                }

                private void Start()
                {
                        if (!_registered) return;
                        _started = true;
                        _saveManager = ServiceLocator.Get<SaveManager>();
                        Load();
                }

                private void Update()
                {
                        if (_dirty && Time.unscaledTime >= _saveAt)
                                Save();
                }

                public void SetMasterVolume(float value) => Change(value, Data.bgmVolume, Data.sfxVolume);
                public void SetBgmVolume(float value) => Change(Data.masterVolume, value, Data.sfxVolume);
                public void SetSfxVolume(float value) => Change(Data.masterVolume, Data.bgmVolume, value);

                public void SetTextSpeed(string value)
                {
                        if (string.IsNullOrWhiteSpace(value) || Data.textSpeed == value) return;
                        var next = Data;
                        next.textSpeed = value;
                        Data = next;
                        NotifyChanged();
                }

                private void NotifyChanged()
                {
                        _dirty = true;
                        _saveAt = Time.unscaledTime + saveDelay;
                        SettingsChanged?.Invoke(Data);
                }

                private static float Normalize(float value)
                {
                        return float.IsNaN(value) || float.IsInfinity(value) ? 1f : Mathf.Clamp01(value);
                }

                private void Change(float master, float bgm, float sfx)
                {
                        var next = new SettingsData
                        {
                                version = 1,
                                masterVolume = Normalize(master),
                                bgmVolume = Normalize(bgm),
                                sfxVolume = Normalize(sfx),
                                textSpeed = Data.textSpeed
                        };
                        if (Mathf.Approximately(next.masterVolume, Data.masterVolume)
                            && Mathf.Approximately(next.bgmVolume, Data.bgmVolume)
                            && Mathf.Approximately(next.sfxVolume, Data.sfxVolume))
                                return;
                        Data = next;
                        Apply();
                        _dirty = true;
                        _saveAt = Time.unscaledTime + saveDelay;
                        SettingsChanged?.Invoke(Data);
                }

                public void Apply()
                {
                        // AudioMixer.SetFloat는 Awake/OnEnable 대신 Start 이후에 적용합니다.
                        if (!_started || !audioMixer) return;
                        SetMixerVolume(masterParameter, Data.masterVolume);
                        SetMixerVolume(bgmParameter, Data.bgmVolume);
                        SetMixerVolume(sfxParameter, Data.sfxVolume);
                }

                private void SetMixerVolume(string parameter, float volume)
                {
                        float decibels = volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f;
                        if (!audioMixer.SetFloat(parameter, decibels))
                                Debug.LogError($"{audioMixer.name}: 볼륨 파라미터 '{parameter}'를 확인해주세요.", this);
                }

                public void Save()
                {
                        if (!_registered) return;
                        if (!_saveManager) _saveManager = ServiceLocator.Get<SaveManager>();
                        if (!_saveManager)
                        {
                                _saveAt = Time.unscaledTime + 1f;
                                return;
                        }
                        _saveManager.Save(Data, saveFileName);
                        _dirty = false;
                }

                public void FlushPendingSave()
                {
                        if (_dirty) Save();
                }

                public void Load()
                {
                        if (!_registered) return;
                        if (!_saveManager) _saveManager = ServiceLocator.Get<SaveManager>();
                        var data = Defaults;
                        if (_saveManager && _saveManager.CanLoad<SettingsData>(saveFileName))
                        {
                                var loaded = _saveManager.Load<SettingsData>(saveFileName);
                                if (loaded.version == 1)
                                {
                                        data.masterVolume = Normalize(loaded.masterVolume);
                                        data.bgmVolume = Normalize(loaded.bgmVolume);
                                        data.sfxVolume = Normalize(loaded.sfxVolume);
                                        if (!string.IsNullOrWhiteSpace(loaded.textSpeed)) data.textSpeed = loaded.textSpeed;
                                }
                                else
                                        Debug.LogWarning("환경설정 저장 형식을 읽을 수 없어 기본값을 적용합니다.", this);
                        }
                        Data = data;
                        _dirty = false;
                        Apply();
                        SettingsChanged?.Invoke(Data);
                }

                private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Apply();
                private void OnApplicationPause(bool paused) { if (paused) FlushPendingSave(); }
                private void OnApplicationQuit() => FlushPendingSave();

                private void OnDestroy()
                {
                        if (!_registered) return;
                        _registered = false;
                        SettingsChanged = null;
                        SceneManager.sceneLoaded -= OnSceneLoaded;
                        if (ServiceLocator.Get<EnvironmentSettingsManager>() == this)
                                ServiceLocator.Unregister<EnvironmentSettingsManager>();
                }
        }
}
