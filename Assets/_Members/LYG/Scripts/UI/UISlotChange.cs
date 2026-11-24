using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.LYG.Scripts.UI
{
    public class UISlotChange : MonoBehaviour
    {
        [SerializeField] private Image slot1;
        [SerializeField] private Image slot2;
        
        [SerializeField] private Transform pos1;
        [SerializeField] private Transform pos2;
        [SerializeField] private Transform pos3;

        [SerializeField] private float duration;

        [SerializeField] private Vector2 unselectSize;
        [SerializeField] private Vector2 selectSize;

        private int _currentSlot = 1;

        private void Update()
        {
            if(Keyboard.current.rKey.wasPressedThisFrame)
                ChangeSlot();
        }

        public void ChangeSlot()
        {
            if (_currentSlot == 1)
            {
                slot1.gameObject.transform.DOMove(pos1.position, duration);
                slot1.rectTransform.DOSizeDelta(unselectSize, duration);
                slot2.gameObject.transform.DOMove(pos2.position, duration);
                slot2.rectTransform.DOSizeDelta(selectSize, duration);
                _currentSlot = 2;
            }
            else if (_currentSlot == 2)
            {
                slot1.gameObject.transform.DOMove(pos2.position, duration);
                slot1.rectTransform.DOSizeDelta(selectSize, duration);
                slot2.gameObject.transform.DOMove(pos3.position, duration);
                slot2.rectTransform.DOSizeDelta(unselectSize, duration);
                _currentSlot = 1;
            }
        }
    }
}
