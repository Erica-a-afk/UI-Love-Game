using System;
using _Members.All._Interface;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent
{
        public abstract class AbstractRenderer : MonoModule, IRenderer
        {
                public SpriteRenderer SRenderer { get; protected set; }
                public Animator Animator { get; protected set; }

                public event Action OnAnimationEndHandled;

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        SRenderer = GetComponent<SpriteRenderer>();
                        Animator = GetComponent<Animator>();
                }

                public void SetParam(string param, float value)
                {
                        Animator.SetFloat(param, value);
                }

                public void SetParam(string param, bool value)
                {
                        Animator.SetBool(param, value);
                }

                public void SetParam(string param)
                {
                        Animator.SetTrigger(param);
                }

                public virtual void PlayAnimation(int animHash)
                {
                        Animator?.Play(animHash);
                }

                public virtual void OnAnimationEnd()
                {       
                        OnAnimationEndHandled?.Invoke();
                }
        }
}