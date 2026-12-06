using System.Collections.Generic;
using _Members.LYG.Scripts.Agent.Player;
using _Members.LYG.Scripts.Agent.Player.Module;
using _Members.LYG.Scripts.Agent.Player.SkillData;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.LYG.Scripts.UI
{
    public class UISlotChange : MonoBehaviour
    {
        [SerializeField] private PlayerSkillModule skill;
        [SerializeField] private Image slot1;
        [SerializeField] private Image slot2;
        
        [SerializeField] private Transform pos1;
        [SerializeField] private Transform pos2;
        [SerializeField] private Transform pos3;

        [SerializeField] private float duration;

        [SerializeField] private Vector2 unselectSize;
        [SerializeField] private Vector2 selectSize;

        private int _currentSlot = 1;
        private Sequence _slotChange;
        private bool _started;

        private void Start()
        {
            _started = true;
            skill = PlayerManager.Player.GetModule<PlayerSkillModule>();
            List<SkillSetSO> skillSets = skill.SkillSets;
            SetSlot(
                skillSets.Count > 0 ? skillSets[0]?.GetUIIcon() : null,
                skillSets.Count > 1 ? skillSets[1]?.GetUIIcon() : null);
            skill.UINumChanged -= ChangeSlot;
            skill.UINumChanged += ChangeSlot;
            skill.SkillSetChanged -= RefreshSlots;
            skill.SkillSetChanged += RefreshSlots;
            ChangeSlot(skill.CurrentUINum);
        }

        private void OnEnable()
        {
            if (!_started || skill == null)
                return;

            skill.UINumChanged += ChangeSlot;
            skill.SkillSetChanged += RefreshSlots;
            RefreshSlots();
            ChangeSlot(skill.CurrentUINum);
        }

        private void OnDisable()
        {
            if (skill != null)
            {
                skill.UINumChanged -= ChangeSlot;
                skill.SkillSetChanged -= RefreshSlots;
            }
            StopSlotChange();
        }

        private void RefreshSlots()
        {
            List<SkillSetSO> skillSets = skill.SkillSets;
            Sprite first = skillSets.Count > 0 ? skillSets[0]?.GetUIIcon() : null;
            Sprite second = skillSets.Count > 1 ? skillSets[1]?.GetUIIcon() : null;
            if (slot1.sprite != first || slot2.sprite != second
                || slot1.gameObject.activeSelf != (first != null)
                || slot2.gameObject.activeSelf != (second != null))
                SetSlot(first, second);
        }

        private void StopSlotChange()
        {
            _slotChange?.Kill(false);
            _slotChange = null;
        }

        public void ChangeSlot(int curSlotNum)
        {
            if (!slot1.sprite || !slot2.sprite)
            {
                StopSlotChange();
                var onlySlot = slot1.sprite ? slot1 : slot2;
                if (onlySlot.sprite)
                {
                    onlySlot.transform.position = pos2.position;
                    onlySlot.rectTransform.sizeDelta = selectSize;
                }
                return;
            }
            if (curSlotNum != 1 && curSlotNum != 2)
                return;

            _slotChange?.Kill(false);

            _slotChange = DOTween.Sequence();

            if (curSlotNum == 2)
            {
                _slotChange.Join(slot1.transform.DOMove(pos1.position, duration));
                _slotChange.Join(slot1.rectTransform.DOSizeDelta(unselectSize, duration));
                _slotChange.Join(slot2.transform.DOMove(pos2.position, duration));
                _slotChange.Join(slot2.rectTransform.DOSizeDelta(selectSize, duration));
                _currentSlot = 1;
            }
            else
            {
                _slotChange.Join(slot1.transform.DOMove(pos2.position, duration));
                _slotChange.Join(slot1.rectTransform.DOSizeDelta(selectSize, duration));
                _slotChange.Join(slot2.transform.DOMove(pos3.position, duration));
                _slotChange.Join(slot2.rectTransform.DOSizeDelta(unselectSize, duration));
                _currentSlot = 2;
            }
        }

        public void SetSlot(Sprite first = null, Sprite second = null)
        {
            StopSlotChange();

            slot1.sprite = first;
            slot2.sprite = second;
            slot1.gameObject.SetActive(first != null);
            slot2.gameObject.SetActive(second != null);
            
            _currentSlot = 1;
            
            slot1.gameObject.transform.position = pos2.position;
            slot1.rectTransform.sizeDelta = selectSize;
            slot2.gameObject.transform.position = pos3.position;
            slot2.rectTransform.sizeDelta = first ? unselectSize : selectSize;
            if (!first && second)
                slot2.transform.position = pos2.position;
        }
    }
}
