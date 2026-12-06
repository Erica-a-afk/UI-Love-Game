using System;
using UnityEngine;

namespace _Members.All._Interface
{
        public interface IRenderer
        {
                public SpriteRenderer SRenderer { get; }
                public Animator Animator { get; }

                public event Action OnAnimationEndHandled;
                public int Dir { get;  }

                public void SetParam(string param, float value);
                public void SetParam(string param, bool value);
                public void SetParam(string param);

                public void PlayAnimation(int animHash);
                public void PlayAnimation(int animHash, int layerNum, float startPos);

                public void OnAnimationEnd();

                public void SetDir(float dir);
        }
}