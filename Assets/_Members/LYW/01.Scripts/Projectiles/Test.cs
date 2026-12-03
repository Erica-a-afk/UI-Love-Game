using System;
using _Members.LYW._01.Scripts.Projectiles;
using LYW.ScreenSlashFX;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test : MonoBehaviour
{
    [SerializeField] private Transform player;
    
    [SerializeField] private GameObject LS;
    [SerializeField] private GameObject VM;
    [SerializeField] private ScreenSlashEffect SSE;

    private void Awake()
    {
        //Time.timeScale = 10;
    }

    void Update()
    {
        if (Mouse.current == null || Keyboard.current == null) return;
        
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            var mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            mousePos.z = 0;
            Instantiate(LS, mousePos, Quaternion.identity);
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            var mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            mousePos.z = 0;
            var vm = Instantiate(VM, mousePos, Quaternion.identity);
            vm.GetComponent<VirusMeteor>().Init(player.position);
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            SSE.PlaySlash();
        }
    }
}
