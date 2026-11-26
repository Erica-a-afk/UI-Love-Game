using System;
using System.Collections;
using System.Collections.Generic;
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

                [SerializeField] private Image _uiImage;
                [SerializeField] private TextMeshProUGUI _skillText;
                [SerializeField] private List<WindowMoveStruct> _windows = new();

                private readonly List<Coroutine> _runningCoroutines = new();

                private void Update()
                {
                        if (Keyboard.current != null && Keyboard.current.upArrowKey.wasPressedThisFrame)
                        {
                                Use(null, "LeeMilk");
                        }
                }

                public void Use(Image uiImage, string text)
                {
                        StopAnimation();

                        if (!isActiveAndEnabled || _windows == null)
                                return;

                        if (uiImage != null)
                                _uiImage = uiImage;

                        _skillText.text = text;

                        foreach (var window in _windows)
                        {
                                _runningCoroutines.Add(StartCoroutine(PlayWindow(window)));
                        }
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

                                elapsed += Time.deltaTime;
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