using System;
using System.Collections;
using System.Collections.Generic;
using _Members.LYG.Scripts.Agent.Player;
using _Members.LYG.Scripts.Agent.Player.Module;
using _Members.LYG.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.LYG.Scripts.UI
{
        public class UISkillUseWindow : MonoBehaviour
        {
                [Serializable]
                private struct WindowMoveStruct
                {
                        public GameObject targetObject;
                        public Transform startPos;
                        public float durationToEndPos;
                        public AnimationCurve toEndCurve;
                        public Transform endPos;
                        public float durationToStartPos;
                        public AnimationCurve toStartCurve;
                }

                [Serializable]
                private struct UIStruct
                {
                        public string name;
                        public Image uiImage;
                }

                [SerializeField] private PlayerSkillModule skill;
                [SerializeField] private Image _uiImage;
                [SerializeField] private TextMeshProUGUI _skillText;
                [SerializeField] private List<WindowMoveStruct> _windows = new();
                [SerializeField] private HologramSkillSlot _projection;
                [SerializeField, Min(0f)] private float _displayDuration = 0.7f;
                [SerializeField] private Color _projectionColor = new(0.1f, 0.95f, 1f, 0.9f);

                private readonly List<Coroutine> _runningCoroutines = new();
                private PlayerSkillModule _boundSkill;
                private UnityEngine.UI.Image _projectionImage;
                private bool _started;
                private static readonly int FrameColorId = Shader.PropertyToID("_FrameColor");

                private void Start()
                {
                        _started = true;
                        BindSkill();
                        PrepareProjection();
                }

                private void OnEnable()
                {
                        if (!_started)
                                return;
                        BindSkill();
                        PrepareProjection();
                }

                private void BindSkill()
                {
                        if (_boundSkill != null)
                                _boundSkill.OnSkillUsed -= Use;
                        if (skill == null && PlayerManager.Player != null)
                                skill = PlayerManager.Player.Skill;
                        _boundSkill = skill;
                        if (_boundSkill != null)
                                _boundSkill.OnSkillUsed += Use;
                }

                private void PrepareProjection()
                {
                        if (_projection == null)
                                return;
                        _projectionImage = _projection.GetComponent<Image>();
                        _projection.SetSnapshot(true, 1f);
                }

                private void LateUpdate()
                {
                        if (_projectionImage == null)
                                return;
                        bool line = _projection.State == HologramSkillSlot.DisplayState.LineRising || _projection.State == HologramSkillSlot.DisplayState.LineFalling;
                        Color color = line ? _projectionColor : Color.clear;
                        _projectionImage.material.SetColor(FrameColorId, color);
                        Material rendered = _projectionImage.materialForRendering;
                        if (rendered != null && rendered != _projectionImage.material)
                                rendered.SetColor(FrameColorId, color);
                }

                private void Use()
                {
                        if (skill == null || skill.CurrentSkillSet == null)
                                return;
                        Use(skill.CurrentSkillSet.GetUIIcon(), skill.CurrentSkillSet.GetSkillName());
                }

                public void Use(Sprite uiImage, string text)
                {
                        StopAnimation();

                        if (uiImage != null && _uiImage != null)
                                _uiImage.sprite = uiImage;

                        if (_skillText != null)
                                _skillText.text = text;

                        if (_projection != null)
                        {
                                PrepareProjection();
                                _runningCoroutines.Add(StartCoroutine(PlayProjection()));
                                return;
                        }

                        foreach (var window in _windows)
                        {
                                // 투사 컴포넌트가 없는 구형 프리팹만 이전 슬라이드 방식을 사용합니다.
                                if (window.targetObject == null || window.startPos == null || window.endPos == null)
                                        continue;
                                _runningCoroutines.Add(StartCoroutine(PlayWindow(window)));
                        }
                }

                private IEnumerator PlayProjection()
                {
                        _projection.PlayStartup();
                        while (_projection != null && _projection.State != HologramSkillSlot.DisplayState.Ready)
                                yield return null;
                        float elapsed = 0f;
                        while (elapsed < _displayDuration)
                        {
                                elapsed += Time.unscaledDeltaTime;
                                yield return null;
                        }
                        if (_projection == null)
                                yield break;
                        _projection.PlayShutdown(true);
                        _projection.SetCharge(1f);
                        while (_projection != null && _projection.State != HologramSkillSlot.DisplayState.Cooling)
                                yield return null;
                        _runningCoroutines.Clear();
                }

                private IEnumerator PlayWindow(WindowMoveStruct window)
                {
                        Transform target = window.targetObject.transform;

                        float startX = window.startPos.position.x;
                        float endX = window.endPos.position.x;

                        SetPositionX(target, startX);

                        yield return MoveX(target, startX, endX, window.durationToEndPos, window.toEndCurve);

                        if (target == null)
                                yield break;

                        yield return MoveX(target, endX, startX, window.durationToStartPos, window.toStartCurve);
                }

                private IEnumerator MoveX(Transform target, float fromX, float toX, float duration, AnimationCurve curve)
                {
                        float elapsed = 0f;
                        duration = Mathf.Max(0.01f, duration);

                        while (elapsed < duration)
                        {
                                if (target == null)
                                        yield break;

                                float normalizedTime = elapsed / duration;
                                float progress = curve.Evaluate(normalizedTime);

                                float positionX = Mathf.LerpUnclamped(fromX, toX, progress);

                                SetPositionX(target, positionX);

                                yield return null;

                                elapsed += Time.unscaledDeltaTime;
                        }

                        if (target != null)
                                SetPositionX(target, toX);
                }

                private static void SetPositionX(Transform target, float positionX)
                {
                        Vector3 position = target.position;
                        position.x = positionX;
                        target.position = position;
                }

                private void OnDisable()
                {
                        StopAnimation();
                        if (_boundSkill != null)
                                _boundSkill.OnSkillUsed -= Use;
                        _boundSkill = null;
                }

                private void StopAnimation()
                {
                        foreach (var coroutine in _runningCoroutines)
                        {
                                if (coroutine != null)
                                        StopCoroutine(coroutine);
                        }

                        _runningCoroutines.Clear();
                }
        }
}
