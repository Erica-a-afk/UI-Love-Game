using System;
using _Members.LYG.Scripts.UI;
using System.Collections.Generic;
using _Members.ENA.Like_System;
using _Members.LYG.Scripts.Agent.Player;
using _Members.LYG.Scripts.Agent.Player.Module;
using _Members.LYG.Scripts.Agent.Player.SkillData;
using DevLib.ServiceLocator;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace _Members.LYG.Scripts.UISELECT
{
        public class SelectingUI : MonoBehaviour, IPointerClickHandler
        {
                [SerializeField] private PlayerSkillModule skill;
                [SerializeField] private GameObject parent;
                [SerializeField] private Image closePanel;
                [SerializeField] private Image firstSlot;
                [SerializeField] private Image secondSlot;
                [SerializeField] private Image qSkillImage;
                [SerializeField] private TMP_Text qSkillName;
                [SerializeField] private TMP_Text qSkillDescription;
                [SerializeField] private Image eSkillImage;
                [SerializeField] private TMP_Text eSkillName;
                [SerializeField] private TMP_Text eSkillDescription;    
                [SerializeField] private Sprite none;
                [SerializeField] private UIType _ui;

                private static SelectingUI _openedSelection;
                private static int _escapeCloseFrame = -1;

                [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
                private static void ResetEscapeState()
                {
                        _openedSelection = null;
                        _escapeCloseFrame = -1;
                }

                private void OnEnable()
                {
                        if (parent && parent.activeInHierarchy)
                                _openedSelection = this;
                }

                private void OnDisable()
                {
                        if (_openedSelection == this)
                                _openedSelection = null;
                }

                private void Update()
                {
                        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                                TryCloseWithEscape();
                }

                public static bool TryCloseWithEscape()
                {
                        if (MapCanvasOpener.TryCloseWithEscape())
                                return true;
                        // 어느 Update가 먼저 실행돼도 같은 Esc로 뒤의 메뉴까지 토글하지 않습니다.
                        if (_escapeCloseFrame == Time.frameCount)
                                return true;
                        if (!_openedSelection || !_openedSelection.parent || !_openedSelection.parent.activeInHierarchy)
                                return false;
                        _escapeCloseFrame = Time.frameCount;
                        _openedSelection.Close();
                        return true;
                }

                public void OnPointerClick(PointerEventData eventData)
                {
                        if (eventData.button == PointerEventData.InputButton.Left && closePanel
                            && eventData.pointerPressRaycast.gameObject == closePanel.gameObject)
                                Close();
                }

                private void Start()
                {
                        var manager = ServiceLocator.Get<UISelectManager>();
                        if (manager)
                                manager.Load();
                        OpenSelection(_ui);
                }

                public void OpenSelection(UIType ui)
                {
                        if (skill == null)
                                skill = PlayerManager.Player.Skill;

                        var manager = ServiceLocator.Get<UISelectManager>();

                        _ui = ui;
                        List<SkillSetSO> ss = skill.GetSkillSet(manager.data);
                        firstSlot.sprite = ss.Count > 0 ? ss[0]?.GetUIIcon() : none;
                        secondSlot.sprite = ss.Count > 1 ? ss[1]?.GetUIIcon() : none;
                        SkillSetSO selectedSkillSet = skill.SavesData == null
                                ? null
                                : skill.SavesData.Find(data => data.ui == ui).skillSet;

                        qSkillImage.sprite = selectedSkillSet?.QSkill?.Icon ?? none;
                        qSkillName.text = selectedSkillSet?.QSkill?.Name ?? string.Empty;
                        qSkillDescription.text = selectedSkillSet?.QSkill?.Description ?? string.Empty;
                        eSkillImage.sprite = selectedSkillSet?.ESkill?.Icon ?? none;
                        eSkillName.text = selectedSkillSet?.ESkill?.Name ?? string.Empty;
                        eSkillDescription.text = selectedSkillSet?.ESkill?.Description ?? string.Empty;

                        parent.SetActive(true);
                        _openedSelection = this;
                }

                public void Close()
                {
                        parent.SetActive(false);
                        if (_openedSelection == this)
                                _openedSelection = null;
                }

                public void Select(int slotNum)
                {
                        var manager = ServiceLocator.Get<UISelectManager>();
                        if (!manager.CanSetData(slotNum, _ui.ToString()))
                                return;

                        var data = manager.data;
                        
                        if (slotNum == 1)
                                data.firstName = _ui.ToString();
                        else
                                data.secondName = _ui.ToString();

                        if (skill.GetSkillSet(data)[slotNum - 1] == null)
                        {
                                Debug.LogError($"{_ui}에 연결된 SkillSetSO가 없습니다. PlayerSkillModule의 SavesData를 확인하세요.", this);
                                return;
                        }

                        manager.SetData(slotNum, _ui.ToString());
                        skill.Load();
                        OpenSelection(_ui);
                }
        }
}