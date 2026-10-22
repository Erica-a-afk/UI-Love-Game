using System;
using UnityEngine;

namespace _Members.All._Interface
{
        public interface IRenderer
        {
                public Animator Animator { get; }

                public event Action OnAnimationEndHandled;

                public void PlayAnimation(int animHash);

                public void OnAnimationEnd();
        }
}