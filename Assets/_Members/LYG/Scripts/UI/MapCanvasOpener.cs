using _Members.LYG.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.LYG.Scripts.UI
{
        public sealed class MapCanvasOpener : MonoBehaviour
        {
                [SerializeField] private GameObject mapCanvas;

                private HologramSkillSlot _projection;
                private bool _isClosing;
                private static MapCanvasOpener _activeOpener;
                private static int _escapeCloseFrame = -1;

                [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
                private static void ResetEscapeState()
                {
                        _activeOpener = null;
                        _escapeCloseFrame = -1;
                }

                private void Awake()
                {
                        if (mapCanvas)
                                _projection = mapCanvas.GetComponentInChildren<HologramSkillSlot>(true);
                }

                private void OnEnable() => _activeOpener = this;

                private void OnDisable()
                {
                        if (_activeOpener == this)
                                _activeOpener = null;
                        if (_isClosing)
                                FinishClose();
                }

                private void Update()
                {
                        if (_isClosing)
                        {
                                if (!mapCanvas || !mapCanvas.activeInHierarchy || !_projection
                                    || !_projection.isActiveAndEnabled || _projection.State == HologramSkillSlot.DisplayState.Cooling)
                                        FinishClose();
                                else if (_projection.State == HologramSkillSlot.DisplayState.Ready)
                                        _projection.PlayShutdown(true);
                        }

                        var keyboard = Keyboard.current;
                        if (keyboard == null)
                                return;
                        if (keyboard.escapeKey.wasPressedThisFrame && TryCloseWithEscape())
                                return;
                        if (keyboard.mKey.wasPressedThisFrame)
                                Toggle();
                }

                public void Open()
                {
                        if (!mapCanvas)
                                return;
                        if (_isClosing)
                        {
                                _isClosing = false;
                                if (_projection && _projection.isActiveAndEnabled)
                                        _projection.PlayStartup();
                        }
                        mapCanvas.SetActive(true);
                }

                public void Close()
                {
                        if (_isClosing || !mapCanvas || !mapCanvas.activeInHierarchy)
                                return;
                        if (!_projection || !_projection.isActiveAndEnabled)
                        {
                                FinishClose();
                                return;
                        }
                        _isClosing = true;
                        // 펼침 도중 닫기를 누르면 펼침을 마친 뒤 접어 시각적인 튐을 막습니다.
                        if (_projection.State == HologramSkillSlot.DisplayState.Ready)
                                _projection.PlayShutdown(true);
                }

                private void FinishClose()
                {
                        _isClosing = false;
                        if (mapCanvas)
                                mapCanvas.SetActive(false);
                }

                public void Toggle()
                {
                        if (!mapCanvas)
                                return;
                        if (_isClosing || !mapCanvas.activeSelf)
                                Open();
                        else
                                Close();
                }

                public static bool TryCloseWithEscape()
                {
                        // 접히는 동안에도 Esc가 뒤의 메뉴에 전달되지 않게 합니다.
                        if (_escapeCloseFrame == Time.frameCount)
                                return true;
                        if (!_activeOpener || !_activeOpener.mapCanvas || !_activeOpener.mapCanvas.activeInHierarchy)
                                return false;
                        _escapeCloseFrame = Time.frameCount;
                        _activeOpener.Close();
                        return true;
                }
        }
}
