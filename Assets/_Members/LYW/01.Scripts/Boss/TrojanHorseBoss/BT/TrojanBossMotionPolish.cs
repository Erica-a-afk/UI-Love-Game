using UnityEngine;
using Unity.Behavior;
using KnightBoss2D;
using _Members.LYW._01.Scripts.AgentParts;
using _Members.LYW._01.Scripts.Boss;
using _Members.LYW._01.Scripts.Boss.TrojanHorseBoss;

namespace _Members.LYW.TrojanMotionPolish
{
    // 원래 보스와 BT는 그대로 두고, 별도 프리팹에서만 사용하는 이동 담당 코드.
    [DefaultExecutionOrder(-100)]
    public class TrojanBossMotionPolish : MonoBehaviour
    {
        public Transform target;
        public Animator animator;
        public SpriteRenderer right;
        public SpriteRenderer left;
        public AgentRenderer agentRenderer;
        public KnightBossLibrary motions;

        [Header("추적 가감속")]
        public float acceleration = 2.8f;
        public float deceleration = 4.5f;
        public float brakingDistance = 1.1f;
        public float turnDeadZone = 0.15f;

        [Header("공격 이동")]
        public bool limitAttackTravel = true;
        public float attackOvershoot = 0.6f;
        public float jumpHeightScale = 0.65f;

        private enum MotionMode { Hold, Idle, WalkStart, Walk, Turn, Attack }
        private MotionMode _mode;
        private Rigidbody2D _body;
        private TrojanHorseBossController _knight;
        private BossMotion _motion;
        private Transform _chaseTarget;
        private float _range;
        private float _time;
        private float _walkRate;
        private float _attackScale;
        private int _attackFacing;
        private int _visibleFacing = 1;
        private int _turnFacing = 1;
        private Vector2 _previous;
        private Quaternion _rootRotation;
        private Quaternion _visualRotation;

        public float TimeScale { get; private set; } = 1f;
        public bool Finished { get; private set; }
        public bool ChaseFinished { get; private set; }
        public string MotionName => _motion == null ? "" : _motion.name;
        public float MotionTime => _time;
        public int Facing => _knight.Facing;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _knight = GetComponent<TrojanHorseBossController>();
            _rootRotation = transform.localRotation;
            _visualRotation = animator.transform.localRotation;
        }

        private void Start()
        {
            var graph = GetComponentInChildren<BehaviorGraphAgent>();
            graph.SetVariableValue<BossController>("BossController", _knight);
            graph.SetVariableValue("Self", graph.gameObject);
            if (target != null) graph.SetVariableValue("Target", target.gameObject);
            if (_motion == null) Play("Idle");
        }

        public void SetTimeScale(float scale)
        {
            animator.speed *= scale / TimeScale;
            TimeScale = scale;
        }

        public void Hold()
        {
            CancelLift();
            _mode = MotionMode.Hold;
            _body.linearVelocity = Vector2.zero;
            animator.speed = 0;
        }

        public bool BeginTurn(Transform nextTarget)
        {
            target = nextTarget;
            float dx = target.position.x - _body.position.x;
            if (Mathf.Abs(dx) < turnDeadZone) return true;
            _turnFacing = dx < 0 ? -1 : 1;
            if (_turnFacing == Facing) return true;
            Begin("Turn180", MotionMode.Turn);
            return false;
        }

        public void BeginChase(Transform nextTarget, float range)
        {
            target = nextTarget;
            _chaseTarget = nextTarget;
            // BT의 거리 판정과 맞추고, 사거리 경계보다 조금 안쪽에서 정지한다.
            float height = target.position.y - GetComponentInChildren<BehaviorGraphAgent>().transform.position.y;
            _range = Mathf.Max(0.1f, Mathf.Sqrt(Mathf.Max(0.04f, range * range - height * height)) - 0.15f);
            ChaseFinished = false;
            if (Mathf.Abs(target.position.x - _body.position.x) <= _range)
            {
                ChaseFinished = true;
                return;
            }
            // 실제 추적을 시작할 때 발을 내딛는 구간과 위치 이동을 함께 시작한다.
            _walkRate = 1f;
            Begin("IdleToMoveForward", MotionMode.WalkStart, WalkStartTime);
        }

        public void Play(string name)
        {
            if (name == "IdleToMoveForward")
            {
                Begin(name, MotionMode.Idle);
                return;
            }
            if (name == "Idle")
            {
                if (_mode != MotionMode.Idle || MotionName != name) Begin(name, MotionMode.Idle);
                return;
            }
            // 걷기는 Chase 노드가 실제 거리를 확인한 뒤 시작한다.
            if (name == "MoveForward" || name == "MoveBackward") return;
            Begin(name, MotionMode.Attack);
            _attackFacing = Facing;
            float totalTravel = Mathf.Abs(_motion.travel) * ScaleX;
            float distance = target == null ? totalTravel : Mathf.Abs(target.position.x - _body.position.x);
            _attackScale = limitAttackTravel && totalTravel > 0.01f
                ? Mathf.Clamp((distance + attackOvershoot) / totalTravel, 0.18f, 1f) : 1f;
        }

        private float WalkStartTime => motions.Find("IdleToMoveForward").duration - 0.6f;

        private float ScaleX => Mathf.Abs(transform.lossyScale.x);
        private float ScaleY => Mathf.Abs(transform.lossyScale.y);

        private void Begin(string name, MotionMode mode, float startTime = 0)
        {
            // 도약 중 취소했을 때 데이터로 더했던 높이만 되돌린다.
            CancelLift();
            _motion = motions.Find(name);
            _mode = mode;
            _time = startTime;
            _previous = Sample(_motion, startTime);
            Finished = false;
            _body.linearVelocity = Vector2.zero;
            CommitFacing();
            animator.speed = TimeScale;
            animator.Play(name, 0, startTime / _motion.duration);
            animator.Update(0);
            ShowFacing();
        }

        private void CommitFacing()
        {
            _visibleFacing = Facing;
            float angle = Facing == 1 ? 0 : 180;
            // 물리/발사체 방향은 루트로 표현하고, 그림의 추가 반전은 Visual에서 상쇄한다.
            transform.localRotation = _rootRotation * Quaternion.Euler(0, angle, 0);
            animator.transform.localRotation = _visualRotation * Quaternion.Euler(0, angle, 0);
        }

        private void CancelLift()
        {
            if (_mode == MotionMode.Attack && _motion != null && _motion.name == "Heavy_LeapSlam")
            {
                _body.position -= Vector2.up * (_previous.y * ScaleY * jumpHeightScale);
                _previous.y = 0;
            }
        }

        private void FixedUpdate()
        {
            if (_motion == null || _mode == MotionMode.Hold || Finished) return;
            float dt = Time.fixedDeltaTime * TimeScale;
            float rate = 1;
            float remaining = float.PositiveInfinity;
            if (_mode == MotionMode.Walk || _mode == MotionMode.WalkStart)
            {
                remaining = Mathf.Abs(_chaseTarget.position.x - _body.position.x) - _range;
                float wanted = Mathf.Sqrt(Mathf.Clamp01(remaining / brakingDistance));
                _walkRate = Mathf.MoveTowards(_walkRate, wanted, dt * (wanted > _walkRate ? acceleration : deceleration));
                rate = _walkRate;
                animator.speed = rate * TimeScale;
                if (remaining <= 0.08f && _walkRate < 0.08f)
                {
                    ChaseFinished = true;
                    Begin("Idle", MotionMode.Idle);
                    return;
                }
            }
            _time += dt * rate;
            float sampleTime = _motion.loop ? _time % _motion.duration : Mathf.Min(_time, _motion.duration);
            Vector2 position = Sample(_motion, sampleTime);
            if (_motion.loop)
                position += new Vector2(_motion.travel * Mathf.Floor(_time / _motion.duration), 0);
            if (_mode == MotionMode.WalkStart && _time > _motion.duration)
            {
                var walk = motions.Find("MoveForward");
                position += Sample(walk, 0.6f + _time - _motion.duration) - Sample(walk, 0.6f);
            }
            Vector2 delta = position - _previous;
            _previous = position;
            if (_mode == MotionMode.Walk || _mode == MotionMode.WalkStart)
            {
                int direction = _chaseTarget.position.x < _body.position.x ? -1 : 1;
                // 뒤로 넘어간 플레이어를 따라 발 방향이 갑자기 뒤집히지 않는다.
                if (direction != Facing) { ChaseFinished = true; Hold(); return; }
                float dx = Mathf.Max(0, delta.x * ScaleX);
                dx = Mathf.Min(dx, Mathf.Max(0, remaining));
                _body.MovePosition(_body.position + new Vector2(dx * Facing, 0));
            }
            else if (_mode == MotionMode.Attack)
            {
                float dy = _motion.name == "Heavy_LeapSlam" ? delta.y * ScaleY * jumpHeightScale : 0;
                _body.MovePosition(_body.position + new Vector2(delta.x * ScaleX * _attackScale * _attackFacing, dy));
            }
            if (_mode == MotionMode.WalkStart && _time >= _motion.duration)
            {
                Begin("MoveForward", MotionMode.Walk, 0.6f + _time - _motion.duration);
                animator.speed = _walkRate * TimeScale;
                return;
            }
            if (_mode == MotionMode.Idle && _motion.name == "IdleToMoveForward" && _time >= WalkStartTime)
            {
                // 호흡까지만 대기하고, BT가 추적을 골라야 다음 발걸음을 재생한다.
                Finished = true;
                animator.Play(_motion.name, 0, (WalkStartTime) / _motion.duration);
                animator.Update(0);
                animator.speed = 0;
                return;
            }
            if (!_motion.loop && _time >= _motion.duration)
            {
                Finished = true;
                if (_mode == MotionMode.Turn)
                    _knight.SetFacing(_turnFacing);
                animator.Play(_motion.name, 0, 0.9999f);
                animator.Update(0);
                // 다음 동작이 시작될 때까지 회전 전 트랙의 마지막 자세를 유지한다.
                animator.speed = 0;
            }
        }

        public Vector2 Sample(BossMotion motion, float time)
        {
            float frame = Mathf.Clamp(time * motions.fps, 0, motion.frames.Length - 1);
            int i = Mathf.FloorToInt(frame);
            int j = Mathf.Min(i + 1, motion.frames.Length - 1);
            return Vector2.Lerp(new Vector2(motion.frames[i].x, motion.frames[i].y),
                new Vector2(motion.frames[j].x, motion.frames[j].y), frame - i);
        }

        private void LateUpdate() => ShowFacing();

        private void ShowFacing()
        {
            right.enabled = _visibleFacing == 1;
            left.enabled = _visibleFacing == -1;
            agentRenderer.SetSpriteRenderer(_visibleFacing == 1 ? right : left);
        }
    }
}
