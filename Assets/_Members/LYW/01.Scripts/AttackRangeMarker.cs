using _Members.All._GameModule;
using _Members.All._Interface;
using UnityEngine;

namespace _Members.LYW._01.Scripts
{
    public enum AttackShapeType
    {
        Box,
        Circle,
        Point
    }
    
    public class AttackRangeMarker : MonoBehaviour
    {
        [SerializeField] private Color gizmoColor;
        [SerializeField] private AttackShapeType attackShapeType;
        [SerializeField] private LayerMask mask;
        [SerializeField] private int damage;
        
        [Header("Box")]
        [SerializeField] private Vector2 attackBoxSize;
        private readonly float attackBoxAngle = 0;
        
        [Header("Circle")]
        [SerializeField] private float attackRange;

        public Collider2D Attack()
        {
            Collider2D obj;
            switch (attackShapeType)
            {
                case AttackShapeType.Box:
                    obj = Physics2D.OverlapBox(transform.position, attackBoxSize, attackBoxAngle, mask);
                    break;
                case AttackShapeType.Circle:
                    obj = Physics2D.OverlapCircle(transform.position, attackRange, mask);
                    break;
                case AttackShapeType.Point:
                    obj = Physics2D.OverlapPoint(transform.position, mask);
                    break; 
                default:
                    obj = Physics2D.OverlapCircle(transform.position, attackRange, mask);
                    break;
            }
            
            if (obj != null && obj.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.ApplyDamage(
                    new DamageData(transform.parent.parent.gameObject, damage));
            }

            return obj;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = gizmoColor;
            
            switch (attackShapeType)
            {
                case AttackShapeType.Box:
                    Gizmos.DrawWireCube(transform.position, attackBoxSize);
                    break;
                case AttackShapeType.Circle:
                    Gizmos.DrawWireSphere(transform.position, attackRange);
                    break;
                case AttackShapeType.Point:
                    Gizmos.DrawSphere(transform.position, 0.1f);
                    break; 
                default:
                    Gizmos.DrawWireSphere(transform.position, attackRange);
                    break;
            }
        }
    }
}