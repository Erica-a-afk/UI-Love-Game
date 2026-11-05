using System;
using _Members.LYW._01.Scripts.SO;
using DevLib.ModuleSystem;
using DG.Tweening;
using UnityEngine;

namespace _Members.LYW._01.Scripts
{
    public class AgentMovement : MonoModule
    {
        private Rigidbody2D rb;

        private Tween moveTween;

        public Vector2 Position => rb.position;
        
        public Vector2 FacingDirection => rb.transform.right;
        
        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            rb = Owner.GetComponent<Rigidbody2D>();
        }
        
        private void Start()
        {
            if (rb == null) Debug.LogError(this.GetType().Name + " 의 Rigidbody2D가 null 입니다.");
        }

        public void MoveToX(float speed, Vector2 dir)
        {
            dir = dir.normalized;
            rb.linearVelocityX = speed * dir.x;
            Flip(dir);
        }

        public void Jump(float power)
        {
            rb.AddForceY(power, ForceMode2D.Impulse);
        }

        public void StopAll()
        {
            CancelMoveTween();

            if (rb != null)
                rb.linearVelocity = Vector2.zero;
        }
        
        public void Flip(Vector2 dir)
        {
            if (dir.x == 0f) return;

            transform.parent.transform.rotation = Quaternion.Euler(
                0f,
                dir.x > 0f ? 0f : 180f,
                0f
            );
        }
        
        public void ExecuteMove(MoveDataSO moveData, Vector2 destination)
        {
            if (rb == null || moveData == null)
                return;
            
            CancelMoveTween();

            Vector2 direction = destination - rb.position;

            switch (moveData.moveType)
            {
                case MoveType.Rigidbody2D:
                {
                    if (moveData.normalize)
                        direction = direction.normalized;

                    switch (moveData.rigidbody2DForceType)
                    {
                        case Rigidbody2DForceType.AddForce:
                            rb.AddForce(direction * moveData.force, moveData.forceMode);
                            break;

                        case Rigidbody2DForceType.LinearVelocity:
                            rb.linearVelocity = direction * moveData.speed;
                            break;
                    }

                    break;
                }

                case MoveType.DOTween:
                {
                    rb.linearVelocity = Vector2.zero;

                    if (moveData.duration <= 0f)
                    {
                        rb.position = destination;
                        return;
                    }

                    moveTween = rb.DOMove(destination, moveData.duration).SetUpdate(UpdateType.Fixed);

                    if (moveData.DOTweenEaseType == DOTweenEaseType.Custom
                        && moveData.easeCurve != null)
                    {
                        moveTween.SetEase(moveData.easeCurve);
                    }
                    else
                    {
                        moveTween.SetEase(moveData.ease);
                    }

                    break;
                }
            }
        }

        private void CancelMoveTween()
        {
            moveTween?.Kill();
            moveTween = null;
        }

        private void OnDisable()
        {
            CancelMoveTween();
        }
    }
}