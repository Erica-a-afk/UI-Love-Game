using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.ENA.Like_System
{
    public class ButtonPool : MonoBehaviour
    {
        
        public GameObject[] Buttons;
        [SerializeField] public Present[] PresentSO;
        public static ButtonPool Instance;

        private void Awake()
        {
            Instance = this;
        }

        public void Start()
        {
            Instance = this;
            InitButtons(Buttons,PresentSO);
        }

        public Dictionary<string, LikeButton> ButtonPooling = new Dictionary<string, LikeButton>();

        public void InitButtons(GameObject[] buttons, Present[] presents)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                MakeButton(buttons[i].GetComponent<LikeButton>(), presents[i]);
            }
        }
        public void Count(int count, Present present)
        {
            LikeButton button = ButtonPooling[present.Name];
            MakeButton(button, present);
            button.SetCount(count);
            if (button.count > 0)
            {
                button.Enable();
                button.GetComponent<CanvasGroup>().blocksRaycasts = true;
            }
            else
            {
                button.Disable();
                button.GetComponent<CanvasGroup>().blocksRaycasts = false;
            }
        }
        public void MakeButton(LikeButton go,Present present)
        {
            go.presentData = present;
            go.sprite.sprite = present.Icon;
            go.name = go.presentData.Name;
            try
            {
                ButtonPooling[go.presentData.Name] = go;
                go.Disable();
            }
            catch (KeyNotFoundException)
            {
                ButtonPooling.Add(go.presentData.Name, go);
                go.Disable();
            }
        }
    }
}