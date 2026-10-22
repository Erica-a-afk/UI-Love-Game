using _Members.All._Interface;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.All._Agent
{
        public class GroundChecker: MonoModule, IGroundChecker
        {
                public bool IsOnGround => CheckGround();
                [field:SerializeField] public Vector2 CheckSize { get; private set; }
                [field:SerializeField] public LayerMask WhatIsGround { get; private set; }
                
                public bool CheckGround()
                {
                        var ground = Physics2D.OverlapBox(transform.position, CheckSize, 0f, WhatIsGround);
                        Debug.Log(ground != null);
                        return ground != null;
                }

                private void OnDrawGizmos()
                {
                        Gizmos.color = Color.red;
                        Gizmos.DrawWireCube(transform.position, CheckSize);
                }
        }
}