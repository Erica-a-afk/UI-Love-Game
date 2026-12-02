using System;
using _Members.LYG.Scripts.Agent.Player;
using _Members.LYG.Scripts.Agent.Player.Module;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.LYG.Scripts.UI
{
        public class SkillUIChange : MonoBehaviour
        {
                [SerializeField] private PlayerSkillModule skill;
                [SerializeField] private Image slot1;
                [SerializeField] private Image slot2;

                private void Start()
                {
                        skill = PlayerManager.Player.GetModule<PlayerSkillModule>();
                        skill.SkillSetChanged += ChangeSlot;
                        (Sprite, Sprite) skillIcons = skill.CurrentSkillSet.GetSkillIcons();
                        SetSlot(skillIcons.Item1, skillIcons.Item2);
                }

                private void OnDisable()
                {
                        skill.SkillSetChanged -= ChangeSlot;
                }

                public void ChangeSlot()
                {
                        (Sprite, Sprite) skillIcons = skill.CurrentSkillSet.GetSkillIcons();
                        SetSlot(skillIcons.Item1, skillIcons.Item2);
                }

                public void SetSlot(Sprite first = null, Sprite second = null)
                {
                        slot1.sprite = first;
                        slot2.sprite = second;
                }
        }
}