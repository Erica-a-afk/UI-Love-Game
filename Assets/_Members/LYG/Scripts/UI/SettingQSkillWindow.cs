using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.LYG.Scripts.UI
{
        public class SettingQSkillWindow : MonoBehaviour
        {
                [SerializeField] private List<Image> _fadeThings;
                [SerializeField] private float _fadeDuration;
                [SerializeField] private Ease _fadeEasing;
                [SerializeField] private float _waitForSlider;
                [SerializeField] private Slider slider;
                [SerializeField] private Ease _sliderEasing;
                [SerializeField] private float _sliderDuration;
                [SerializeField] private float _waitForDisappear;
                [SerializeField] private float _disappearDuration;
                [SerializeField] private Ease _disappearEasing;

                private Sequence _seq;

                private void Update()
                {
                        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
                                 Use();
                }

                public void Use()
                {
                        _seq?.Kill();
                        _seq = null;
                        _seq = DOTween.Sequence();
                        
                        foreach (var fadeThing in _fadeThings)
                        {
                                _seq.InsertCallback(0f,()=>  fadeThing.color = new Color(fadeThing.color.r, fadeThing.color.g, fadeThing.color.b, 0f));
                                _seq.Insert(0f,fadeThing.DOFade(1f, _fadeDuration).SetEase(_fadeEasing));
                        }

                        slider.value = 0;
                        _seq.Insert(_fadeDuration + _waitForSlider, slider.DOValue(1f, _sliderDuration).SetEase(_sliderEasing));

                        foreach (var fadeThing in _fadeThings)
                        {
                                _seq.InsertCallback(_fadeDuration + _waitForSlider + _waitForDisappear, () => { fadeThing.color = new Color(fadeThing.color.r, fadeThing.color.g, fadeThing.color.b, 1f); });
                                _seq.Insert(_fadeDuration + _waitForSlider+_waitForDisappear,fadeThing.DOFade(0f, _fadeDuration).SetEase(_fadeEasing));
                        }

                        _seq.Play();
                }
        }
}