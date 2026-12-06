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
                        var current = skill ? skill.CurrentSkillSet : null;
                        SetSlot(current?.QSkill?.Icon, current?.ESkill?.Icon);
                }

                private void OnDisable()
                {
                        if (skill)
                                skill.SkillSetChanged -= ChangeSlot;
                }

                public void ChangeSlot()
                {
                        var current = skill ? skill.CurrentSkillSet : null;
                        SetSlot(current?.QSkill?.Icon, current?.ESkill?.Icon);
                }

                public void SetSlot(Sprite first = null, Sprite second = null)
                {
                        slot1.sprite = first;
                        slot2.sprite = second;
                }
        }
}