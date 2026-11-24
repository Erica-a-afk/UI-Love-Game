using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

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
                        public Ease easingTypeToEndPos;
                        public Transform endPos;
                        public float durationToStartPos;
                        public Ease easingTypeToStartPos;
                }

                [SerializeField] private List<WindowMoveStruct> _windows = new();

                [Header("등장 후 느린 이동")]
                [Tooltip("전체 이동 거리 중 천천히 이동할 마지막 구간의 비율")]
                [SerializeField, Range(0.01f, 0.2f)]
                private float _slowMoveRatio = 0.04f;

                [SerializeField, Min(0.01f)]
                private float _slowMoveDuration = 0.65f;

                private Sequence _sequence;

                private void Update()
                {
                        if (Keyboard.current != null &&
                            Keyboard.current.upArrowKey.wasPressedThisFrame)
                        {
                                Use();
                        }
                }

                public void Use()
                {
                        StopAnimation();

                        _sequence = DOTween.Sequence();

                        foreach (var w in _windows)
                        {
                                if (w.targetObject == null ||
                                    w.startPos == null ||
                                    w.endPos == null)
                                {
                                        Debug.LogWarning(
                                                "스킬 창의 Target, Start Pos, End Pos를 확인하세요.",
                                                this);
                                        continue;
                                }

                                Transform target = w.targetObject.transform;

                                float startX = w.startPos.position.x;
                                float endX = w.endPos.position.x;

                                // 마지막 일부 거리만 느리게 이동하도록 나눈다.
                                float slowStartX = Mathf.Lerp(
                                        startX,
                                        endX,
                                        1f - _slowMoveRatio);

                                Vector3 position = target.position;
                                position.x = startX;
                                target.position = position;

                                Sequence windowSequence = DOTween.Sequence();

                                // 1. 빠르게 들어오면서 감속
                                windowSequence.Append(
                                        target.DOMoveX(
                                                        slowStartX,
                                                        Mathf.Max(0f, w.durationToEndPos))
                                                .SetEase(w.easingTypeToEndPos));

                                // 2. 거의 멈춘 것처럼 조금씩 이동
                                windowSequence.Append(
                                        target.DOMoveX(endX, _slowMoveDuration)
                                                .SetEase(Ease.Linear));

                                // 3. 다시 가속해서 화면 밖으로 퇴장
                                windowSequence.Append(
                                        target.DOMoveX(
                                                        startX,
                                                        Mathf.Max(0f, w.durationToStartPos))
                                                .SetEase(w.easingTypeToStartPos));

                                // 모든 창이 동시에 애니메이션을 시작한다.
                                _sequence.Insert(0f, windowSequence);
                        }
                }

                private void OnDisable()
                {
                        StopAnimation();
                }

                private void StopAnimation()
                {
                        _sequence?.Kill();
                        _sequence = null;
                }
        }
}