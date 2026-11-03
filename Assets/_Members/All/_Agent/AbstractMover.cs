using _Members.All._Interface;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.All._Agent
{
        public abstract class AbstractMover:MonoModule, IMover
        {
                [Header("Move Settings")]
                [Min(0)] [field:SerializeField] public float Speed { get; protected set; }
                public bool CanMove { get; protected set; }
                public Vector2 MoveDir { get; protected set; }
                public Rigidbody2D Rigidbody { get; protected set; }
                
                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        Rigidbody = owner.GetComponent<Rigidbody2D>();
                }
                
                public void SetCanMove(bool value)
                {
                        CanMove = value;
                }
                
                public virtual void Move()
                {
                        if (!CanMove) return;
                        
                        Rigidbody.linearVelocity = MoveDir * Speed;
                }

                public virtual void SetDirection(Vector2 moveDir)
                        => MoveDir = moveDir;

                public virtual void SetSpeed(float speed)
                        => Speed = speed;

                public virtual void StopImmediately()
                {
                        Rigidbody.linearVelocity = Vector2.zero;
                        SetDirection(Vector2.zero);
                }
        }
}