using System;
using _Members.All._GameModule;
using _Members.All._Interface;
using DG.Tweening;
using UnityEngine;

namespace _Members.LYW._01.Scripts.Projectiles
{
    public class VirusMeteor : MonoBehaviour
    {
        [SerializeField] private Vector2 movePoint;
        
        public void Init(Vector2 mp)
        {
            movePoint = mp;
            S();
        }

        private void S()
        {
            Sequence seq = DOTween.Sequence().SetLink(gameObject, LinkBehaviour.KillOnDestroy);

            seq.Append(transform.DOMove(movePoint, 0.75f));
            seq.AppendCallback(() =>
            {
                Destroy(gameObject);
            });

            transform.DORotate(new Vector3(0, 0, 10f), 1f, RotateMode.LocalAxisAdd).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject, LinkBehaviour.KillOnDestroy);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (other.TryGetComponent(out IDamageable damageable))
                {
                    damageable.ApplyDamage(new DamageData(gameObject, 10));
                }
            }
        }
    }
}
