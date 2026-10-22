using UnityEngine;

namespace _Members.All._Interface
{
        public interface IGroundChecker
        {
                bool IsOnGround { get; }
                Vector2 CheckSize { get; }
                LayerMask WhatIsGround { get; }
                
                bool CheckGround();
        }
}