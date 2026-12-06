using System;
using System.Collections.Generic;
using _Members.All._GameModule;
using _Members.All._Interface;
using UnityEngine;

namespace _Members.LYW.TrojanMotionPolish
{
    [RequireComponent(typeof(Animator))]
    public class TrojanSwordHitbox : MonoBehaviour
    {
        public int damage = 10;
        [Min(0.01f)] public float bladeWidth = 0.08f;
        public LayerMask playerLayer;
        // 실제 스프라이트에서 자동 추출한 좌표. 애니메이션이 이 두 값을 갱신한다.
        [HideInInspector] public Vector2 hilt, tip;

        private TrojanBossMotionPolish _motion;
        private Animator _animator;
        private string _attackName;
        private bool _attacking, _hasPrevious;
        private Vector2 _previousHilt, _previousTip;
        private readonly Collider2D[] _results = new Collider2D[16];
        private readonly HashSet<IDamageable> _hit = new HashSet<IDamageable>();

        private void Awake()
        {
            _motion = GetComponentInParent<TrojanBossMotionPolish>();
            _animator = GetComponent<Animator>();
        }

        // 애니메이션 이벤트에서 호출한다. 한 타격 구간에 같은 대상은 한 번만 맞는다.
        public void OnAttackStart()
        {
            _attackName = _animator.GetCurrentAnimatorClipInfo(0)[0].clip.name;
            _hit.Clear();
            _hasPrevious = false;
            _attacking = true;
        }

        public void OnAttackEnd() => _attacking = false;
        private void OnDisable() => OnAttackEnd();

        private void LateUpdate()
        {
            if (!_attacking) return;
            var state = _animator.GetCurrentAnimatorStateInfo(0);
            if (!state.IsName(_attackName) || _animator.speed == 0)
            {
                OnAttackEnd();
                return;
            }

            if (hilt == tip) { _hasPrevious = false; return; }
            Transform boss = _motion.transform;
            Vector2 worldHilt = boss.TransformPoint(hilt), worldTip = boss.TransformPoint(tip);
            Vector2 direction = (tip - hilt).normalized;
            Vector2 normal = boss.TransformVector(Vector2.Perpendicular(direction) * bladeWidth);
            float width = Mathf.Abs(Vector2.Dot(normal, Vector2.Perpendicular((worldTip - worldHilt).normalized)));

            if (!_hasPrevious) { _previousHilt = worldHilt; _previousTip = worldTip; }
            // 빠른 베기도 플레이어를 건너뛰지 않도록 이전 검 위치부터 이어서 검사한다.
            float distance = Mathf.Max(Vector2.Distance(_previousHilt, worldHilt), Vector2.Distance(_previousTip, worldTip));
            int steps = Mathf.Max(1, Mathf.CeilToInt(distance / (width * 0.5f)));
            for (int step = 1; step <= steps; step++)
                CheckHit(Vector2.Lerp(_previousHilt, worldHilt, step / (float)steps), Vector2.Lerp(_previousTip, worldTip, step / (float)steps), width);
            _previousHilt = worldHilt; _previousTip = worldTip; _hasPrevious = true;
        }

        private void CheckHit(Vector2 hilt, Vector2 tip, float width)
        {
            Vector2 direction = tip - hilt;
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = playerLayer, useTriggers = true };
            int count = Physics2D.OverlapCapsule((hilt + tip) * 0.5f, new Vector2(direction.magnitude + width, width),
                CapsuleDirection2D.Horizontal, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg, filter, _results);
            for (int i = 0; i < count; i++)
            {
                if (_results[i].transform.IsChildOf(_motion.transform)) continue;
                var receiver = _results[i].GetComponentInParent<IDamageable>();
                if (receiver != null && _hit.Add(receiver))
                    receiver.ApplyDamage(new DamageData(_motion.gameObject, damage));
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            var boss = GetComponentInParent<TrojanBossMotionPolish>();
            if (boss == null || hilt == tip) return;

            Vector3 a = boss.transform.TransformPoint(hilt);
            Vector3 b = boss.transform.TransformPoint(tip);

            Vector2 direction = ((Vector2)(b - a)).normalized;
            Vector2 normal = Vector2.Perpendicular(direction);

            Vector2 localNormal = Vector2.Perpendicular((tip - hilt).normalized);
            Vector2 scaledNormal = boss.transform.TransformVector(localNormal * bladeWidth);

            float radius = Mathf.Abs(Vector2.Dot(scaledNormal, normal)) * 0.5f;
            Vector3 offset = (Vector3)normal * radius;

            UnityEditor.Handles.color = _attacking ? Color.red : Color.yellow;

            // 캡슐 양옆
            UnityEditor.Handles.DrawLine(a + offset, b + offset);
            UnityEditor.Handles.DrawLine(a - offset, b - offset);

            // 캡슐 양 끝의 반원
            UnityEditor.Handles.DrawWireArc(
                a, Vector3.forward, normal, 180f, radius);

            UnityEditor.Handles.DrawWireArc(
                b, Vector3.forward, -normal, 180f, radius);
        }
#endif
    }
}
