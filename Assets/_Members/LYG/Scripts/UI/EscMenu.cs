using System;
using System.Collections.Generic;
using _Members.LYG.Scripts.Agent.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using _Members.LYG.Scripts.UISELECT;

namespace _Members.LYG.Scripts.UI
{
        [Serializable]
        public struct EscBtn
        {
                public Button btn;
                public UnityEvent bindAction;
        }
        public class EscMenu : MonoBehaviour
        {
                [SerializeField] private List<EscBtn> btns = new();
                [SerializeField] private List<GameObject> openCloseGameObjects = new();

                [SerializeField] private bool isOpened;

#if UNITY_EDITOR
                
                private void OnValidate()
                {
                        foreach (var btn in btns)
                        {
                                if (btn.bindAction == null)
                                        continue;
                                
                                btn.btn.onClick.AddListener(btn.bindAction.Invoke);
                        }
                }
                
#endif

                private void Update()
                {
                        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame
                            && !SelectingUI.TryCloseWithEscape())
                                OpenClose();
                }

                public void OpenClose()
                {
                        if (isOpened)
                                Close();
                        else
                                Open();
                }

                public void Close()
                {
                        isOpened = false;
                        UDTime.SetPause(false);
                        if (PlayerManager.Player != null)
                                PlayerManager.MovePlayer();
                        foreach (var go in openCloseGameObjects)
                        {
                                go.SetActive(isOpened);
                        }
                        
                        Time.timeScale = 1f;
                }

                public void Open()
                {
                        isOpened = true;
                        UDTime.SetPause(true);
                        if (PlayerManager.Player != null)
                                PlayerManager.StopPlayer();
                        foreach (var go in openCloseGameObjects)
                        {
                                go.SetActive(isOpened);
                        }

                        Time.timeScale = 0f;
                }
        }
}