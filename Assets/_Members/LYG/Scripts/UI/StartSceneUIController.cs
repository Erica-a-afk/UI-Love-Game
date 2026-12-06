using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.LYG.Scripts.UI
{
        [DisallowMultipleComponent]
        public sealed class StartSceneUIController : MonoBehaviour
        {
                [SerializeField] private UISlidePanel frontUI;
                [SerializeField] private UISlidePanel environmentSetting;
                [SerializeField] private Button[] environmentButtons;
                [SerializeField] private Button mainMenuButton;
                [SerializeField] private Button returnButton;
                [SerializeField] private bool listenForEscape = true;

                private Button.ButtonClickedEvent _originalReturnClick;
                private Button.ButtonClickedEvent _animatedReturnClick;
                public bool EscapeInputEnabled => listenForEscape;

                private void OnEnable()
                {
                        if (environmentButtons != null)
                                foreach (var button in environmentButtons)
                                        if (button) button.onClick.AddListener(ToggleEnvironmentSettings);
                        if (mainMenuButton) mainMenuButton.onClick.AddListener(CloseFrontUI);
                        if (returnButton)
                        {
                                // 기존 씬 전환 동작을 보관하고 닫기 연출이 끝난 뒤 실행합니다.
                                _originalReturnClick = returnButton.onClick;
                                _animatedReturnClick = new Button.ButtonClickedEvent();
                                _animatedReturnClick.AddListener(ReturnAfterClose);
                                returnButton.onClick = _animatedReturnClick;
                        }
                }

                private void Update()
                {
                        if (listenForEscape && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                                HandleEscape();
                }

                private void HandleEscape()
                {
                        if (!listenForEscape) return;
                        if (environmentSetting && environmentSetting.IsVisible)
                                CloseEnvironmentSettings();
                        else if (frontUI && frontUI.IsVisible)
                                CloseFrontUI();
                        else
                                OpenFrontUI();
                }

                public void SetEscapeInputEnabled(bool enabled) => listenForEscape = enabled;
                public void OpenFrontUI() { if (frontUI) frontUI.Open(); }
                public void OpenEnvironmentSettings() { if (environmentSetting) environmentSetting.Open(); }
                public void CloseEnvironmentSettings() { if (environmentSetting) environmentSetting.Close(); }
                public void ToggleEnvironmentSettings()
                {
                        if (!environmentSetting) return;
                        if (environmentSetting.IsVisible) CloseEnvironmentSettings();
                        else OpenEnvironmentSettings();
                }

                public void CloseFrontUI()
                {
                        CloseEnvironmentSettings();
                        if (frontUI) frontUI.Close();
                }

                private void ReturnAfterClose()
                {
                        var action = _originalReturnClick;
                        CloseEnvironmentSettings();
                        if (frontUI) frontUI.Close(() => action?.Invoke());
                        else action?.Invoke();
                }

                private void OnDisable()
                {
                        if (environmentButtons != null)
                                foreach (var button in environmentButtons)
                                        if (button) button.onClick.RemoveListener(ToggleEnvironmentSettings);
                        if (mainMenuButton) mainMenuButton.onClick.RemoveListener(CloseFrontUI);
                        if (returnButton && returnButton.onClick == _animatedReturnClick)
                                returnButton.onClick = _originalReturnClick;
                        _originalReturnClick = null;
                        _animatedReturnClick = null;
                }
        }
}
