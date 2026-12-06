using _Members.LYG.Scripts.Settings;
using DevLib.ServiceLocator;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.LYG.Scripts.UI
{
        [DisallowMultipleComponent]
        public sealed class EnvironmentSettingsUI : MonoBehaviour
        {
                [SerializeField] private Slider masterSlider;
                [SerializeField] private Slider bgmSlider;
                [SerializeField] private Slider sfxSlider;
                [SerializeField] private TextSpeedOption[] textSpeedOptions = System.Array.Empty<TextSpeedOption>();
                private EnvironmentSettingsManager _settings;

                private void OnEnable()
                {
                        if (!masterSlider || !bgmSlider || !sfxSlider)
                        {
                                Debug.LogError("환경설정의 MASTER/BGM/SFX 슬라이더를 연결해주세요.", this);
                                return;
                        }
                        _settings = ServiceLocator.Get<EnvironmentSettingsManager>();
                        if (!_settings)
                        {
                                Debug.LogError("EnvironmentSettingsManager가 필요합니다.", this);
                                return;
                        }
                        masterSlider.onValueChanged.AddListener(OnMasterChanged);
                        bgmSlider.onValueChanged.AddListener(OnBgmChanged);
                        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
                        foreach (var option in textSpeedOptions)
                                if (option) option.Selected += OnTextSpeedChanged;
                        _settings.SettingsChanged += Refresh;
                        Refresh(_settings.Data);
                }

                private void Refresh(EnvironmentSettingsManager.SettingsData data)
                {
                        masterSlider.SetValueWithoutNotify(data.masterVolume);
                        bgmSlider.SetValueWithoutNotify(data.bgmVolume);
                        sfxSlider.SetValueWithoutNotify(data.sfxVolume);
                        foreach (var option in textSpeedOptions)
                                if (option) option.SetSelected(data.textSpeed);
                }

                private void OnTextSpeedChanged(string value) => _settings.SetTextSpeed(value);
                private void OnMasterChanged(float value) => _settings.SetMasterVolume(value);
                private void OnBgmChanged(float value) => _settings.SetBgmVolume(value);
                private void OnSfxChanged(float value) => _settings.SetSfxVolume(value);

                private void OnDisable()
                {
                        if (masterSlider) masterSlider.onValueChanged.RemoveListener(OnMasterChanged);
                        if (bgmSlider) bgmSlider.onValueChanged.RemoveListener(OnBgmChanged);
                        if (sfxSlider) sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);
                        foreach (var option in textSpeedOptions)
                                if (option) option.Selected -= OnTextSpeedChanged;
                        if (_settings)
                        {
                                _settings.SettingsChanged -= Refresh;
                                _settings.FlushPendingSave();
                        }
                        _settings = null;
                }
        }
}
