using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.ENA.Like_System
{
    public class ButtonPool : MonoBehaviour
    {
        public void Awake()
        {
            instance = this;
        }

        public static ButtonPool instance;
        public Dictionary<string, LikeButton> ButtonPooling = new Dictionary<string, LikeButton>();

        public void Count(int count, string present)
        {
            LikeButton button = ButtonPooling[present];
            button.count += count;
            if (button.count <= 0)
            {
                button.gameObject.SetActive(false);
            }
            else if (button.count > 0)
            {
                button.gameObject.SetActive(true);
            }
        }
        public void MakeButton(GameObject go,Present[] present,GameObject parent)
        {
            foreach (var i in present)
            {
                GameObject button = Instantiate(go, parent.transform);
                LikeButton data = button.GetComponent<LikeButton>();
                Button _event = button.GetComponent<Button>();
                data.presentData = i;
                data.presentData.Count = 1;
                button.name = data.presentData.Name;
                ButtonPooling.Add(data.presentData.Name, data);
            }
        }
    }
}