using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "Key_Input", menuName = "Present/Key_Input")]
public class Key_Input : ScriptableObject
{
    public event Action OnTabPressed;
    public event Action OnSpacePressed;
    public event Action OnEscPressed;

    public void OnTab()
    {
        if(Keyboard.current.tabKey.wasPressedThisFrame)
            OnTabPressed?.Invoke();
    }

    public void OnSpace()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
            OnSpacePressed?.Invoke();
    }

    public void OnEsc()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
            OnEscPressed?.Invoke();
    }
}
