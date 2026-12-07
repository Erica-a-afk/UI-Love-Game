using _Members.LYG.Scripts.SceneChange;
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

                [SerializeField] private Button continueButton;
                [SerializeField] private SceneChangeHelper sceneChangeHelper;
                private bool _started;

                public bool EscapeInputEnabled => listenForEscape;

                private void OnEnable()
                {
                        if (environmentButtons != null)
                                foreach (var button in environmentButtons)
                                        if (button) button.onClick.AddListener(ToggleEnvironmentSettings);
                        if (mainMenuButton) mainMenuButton.onClick.AddListener(CloseFrontUI);
                        if (returnButton) returnButton.onClick.AddListener(CloseFrontUI);
                        if (continueButton) continueButton.onClick.AddListener(ContinueGame);
                        if (_started) RefreshContinueButton();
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

                private void Start()
                {
                        _started = true;
                        RefreshContinueButton();
                }

                private void RefreshContinueButton()
                {
                        if (continueButton)
                                continueButton.interactable = sceneChangeHelper && sceneChangeHelper.CanContinueGame;
                }

                private void ContinueGame()
                {
                        if (sceneChangeHelper) sceneChangeHelper.ContinueGame();
                }
                private void OnDisable()
                {
                        if (environmentButtons != null)
                                foreach (var button in environmentButtons)
                                        if (button) button.onClick.RemoveListener(ToggleEnvironmentSettings);
                        if (mainMenuButton) mainMenuButton.onClick.RemoveListener(CloseFrontUI);
                        if (returnButton) returnButton.onClick.RemoveListener(CloseFrontUI);
                        if (continueButton) continueButton.onClick.RemoveListener(ContinueGame);
                }
        }
}
