using System;
using DG.Tweening;
using UnityEngine;

namespace _Members.ENA.Like_System
{
    public class LikeUIManager : MonoBehaviour
    {
        public Key_Input input;
        public GameObject ui;
        public Transform pos;
        public Vector2 startPos;
        public bool isStart=true;

        private void Start()
        {
            input.OnTabPressed += OnTabHandler;
            input.OnEscPressed += OnEscHandler;
            input.OnSpacePressed += OnSpaceHandler;
            startPos = ui.transform.position;
        }

        private void Update()
        {
            input.OnEsc();
            input.OnSpace();
            input.OnTab();
        }

        private void OnSpaceHandler()
        {
            Debug.Log("OnSpaceHandler");
        }

        private void OnEscHandler()
        {
            Debug.Log("OnEscHandler");
        }

        private void OnTabHandler()
        {
         MoveUI();   
        }

        public void MoveUI()
        {
            if (isStart)
            {
                   
                ui.transform.DOMove(pos.position, 0.5f);
                isStart = false;
            }
            else
            {
                ui.transform.DOMove(startPos, 0.5f);
                isStart = true;
            }
        }
    }
}