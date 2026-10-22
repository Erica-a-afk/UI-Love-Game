using System;
using _Members.All._Interface;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent
{
        public abstract class AbstractRenderer : MonoModule, IRenderer
        {
                public Animator Animator { get; protected set; }

                public event Action OnAnimationEndHandled;

                public virtual void PlayAnimation(int animHash)
                {
                        Animator.Play(animHash);
                }

                public virtual void OnAnimationEnd()
                {       
                        OnAnimationEndHandled?.Invoke();
                }
        }
}