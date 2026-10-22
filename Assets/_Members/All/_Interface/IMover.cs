using UnityEngine;

namespace _Members.All._Interface
{
        public interface IMover
        {
                float Speed { get; }
                bool CanMove { get; }
                Vector2 MoveDir { get; }
                Rigidbody2D Rigidbody { get; }

                void SetCanMove(bool value);
                void Move();
                void SetDirection(Vector2 moveDir);
                void SetSpeed(float speed);
                void StopImmediately();
        }
}