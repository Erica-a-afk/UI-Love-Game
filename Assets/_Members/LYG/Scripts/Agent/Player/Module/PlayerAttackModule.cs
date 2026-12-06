using System.Collections;
using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Module;
using _Members.LYG.Scripts.Weaks;
using DevLib.ModuleSystem;
using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        public class PlayerAttackModule : MonoModule
        {
                [SerializeField] private Vector2 attackSize;
                [SerializeField] private Vector2 attackOffset;
                [SerializeField] private float attackDelay;
                [SerializeField] private float attackTime;
                [SerializeField] private float attackCooldown;
                [SerializeField] private float attackNumResetTime;
                [SerializeField] private LayerMask whatIsTarget;

                [Header("Weakness Slash")]
                [SerializeField, Min(0.1f)] private float weaknessSlashRange = 6f;
                [SerializeField, Min(1f)] private float weaknessSlashDamageMultiplier = 1.5f;
                [SerializeField, Min(0f)] private float weaknessSlashWindup = 0.04f;
                [SerializeField, Min(0.02f)] private float weaknessSlashDashDuration = 0.12f;
                [SerializeField, Min(0f)] private float weaknessSlashRecovery = 0.22f;
                [SerializeField, Min(0.1f)] private float weaknessSlashHitRange = 0.8f;
                [SerializeField] private LayerMask weaknessSlashObstacles;

                [SerializeField] private StackManager stackManager;

                private bool _canAttack;
                private Coroutine _co;
                private PlayerEffectModule _effects;
                private PlayerMover _mover;
                private PlayerHealthModule _health;
                private float _cooldown;
                private float _attackNumResetTime;
                private int _curAttackNum;
                private bool _isAttack;
                private bool _isWeaknessSlash;
                private bool _previousCanMove;
                private int _weaknessPreviousAnimation;
                private static readonly int AttackAnimation = Animator.StringToHash("Attack");

                public bool IsEnd { get; set; }
                public bool IsWeaknessSlashing => _isWeaknessSlash;
                public IRenderer Renderer { get; set; }
                public Vector2 WeaknessSlashPoint { get; private set; }
                public Vector2 WeaknessSlashDirection { get; private set; }

                private void Start()
                {
                        if (!stackManager)
                                stackManager = ServiceLocator.Get<StackManager>();
                }

                private void Update()
                {
                        _cooldown = Mathf.Max(_cooldown - Time.deltaTime, 0f);
                        _attackNumResetTime = Mathf.Max(_attackNumResetTime - Time.deltaTime, 0f);
                        if (_attackNumResetTime <= 0f)
                                _curAttackNum = 0;
                        if (_canAttack)
                        {
                                int direction = Renderer?.Dir ?? 1;
                                Vector2 hitboxCenter = (Vector2)transform.position + new Vector2(attackOffset.x * direction, attackOffset.y);
                                var targets = Physics2D.OverlapBoxAll(hitboxCenter, attackSize, 0, whatIsTarget);
                                if (targets is { Length: > 0 })
                                {
                                        var damageData = new DamageData(Owner.gameObject, Mathf.RoundToInt(PlayerManager.GetStat(StatType.Damage)));
                                        foreach (var target in targets)
                                        {
                                                if (!target.TryGetComponent(out IDamageable damage))
                                                        continue;
                                                damage.ApplyDamage(damageData);
                                        }
                                        _canAttack = false;
                                }
                        }
                }

                private void OnDrawGizmosSelected()
                {
                        Gizmos.color = Color.red;
                        Gizmos.DrawWireCube((Vector2)transform.position + new Vector2(attackOffset.x * (Renderer?.Dir ?? 1), attackOffset.y), attackSize);
                }

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        Renderer = Owner.GetModule<IRenderer>();
                        _effects = Owner.GetModule<PlayerEffectModule>();
                        _mover = Owner.GetModule<PlayerMover>();
                        _health = Owner.GetModule<PlayerHealthModule>();
                        if (weaknessSlashObstacles.value == 0)
                                weaknessSlashObstacles = LayerMask.GetMask("Ground");
                }

                public bool CanAttack()
                {
                        return !_isAttack && _cooldown <= 0f;
                }

                public void Attack()
                {
                        if (!CanAttack())
                                return;
                        StopAttack();
                        _co = StartCoroutine(AttackCoroutine());
                }

                private IEnumerator AttackCoroutine()
                {
                        Renderer.SetParam("AttackNum", _curAttackNum + 1);
                        _attackNumResetTime = attackNumResetTime;
                        IsEnd = false;
                        _isAttack = true;
                        yield return new WaitForSeconds(attackDelay);
                        _canAttack = true;
                        yield return new WaitForSeconds(attackTime);
                        if (_curAttackNum + 1 == 2)
                                _cooldown = attackCooldown;
                        _curAttackNum = ((_curAttackNum + 1) % 2);
                        _canAttack = false;
                        _isAttack = false;
                        IsEnd = true;
                }

                public bool CanWeaknessSlash()
                {
                        return CanAttack() && stackManager && Time.timeScale > 0f
                                && FindWeaknessTarget(out _, out _);
                }

                public void WeaknessSlash()
                {
                        if (!CanWeaknessSlash() || !FindWeaknessTarget(out var target, out var damage))
                                return;

                        StopAttack();
                        _previousCanMove = _mover.CanMove;
                        _isWeaknessSlash = true;
                        _isAttack = true;
                        IsEnd = false;
                        _mover.SetCanMove(false);
                        _mover.StopImmediately();
                        _health.OnHealthChanged += OnWeaknessHealthChanged;
                        _co = StartCoroutine(WeaknessSlashCoroutine(target, damage));
                }

                private bool FindWeaknessTarget(out Collider2D target, out IDamageable damage)
                {
                        target = null;
                        damage = null;
                        
                        Vector2 origin = _mover.Rigidbody.worldCenterOfMass;
                        
                        float nearest = float.PositiveInfinity;
                        
                        foreach (var candidate in Physics2D.OverlapCircleAll(origin, weaknessSlashRange, whatIsTarget))
                        {
                                if (candidate.transform.IsChildOf(Owner.transform))
                                        continue;
                                
                                var receiver = candidate.GetComponentInParent<IDamageable>();
                                
                                if (!(receiver is Component component) || !component || component.transform.IsChildOf(Owner.transform))
                                        continue;
                                
                                var bodyTarget = component.GetComponent<Collider2D>();
                                
                                if (!bodyTarget || !bodyTarget.enabled || !bodyTarget.gameObject.activeInHierarchy)
                                        bodyTarget = candidate;
                                
                                Vector2 point = bodyTarget.ClosestPoint(origin);
                                
                                float distance = (point - origin).sqrMagnitude;
                                
                                if (stackManager.GetStack(candidate) <= 0 || distance >= nearest || IsObstructed(origin, point))
                                        continue;
                                
                                nearest = distance;
                                target = bodyTarget;
                                damage = receiver;
                        }
                        
                        return target != null;
                }

                private IEnumerator WeaknessSlashCoroutine(Collider2D target, IDamageable damage)
                {
                        try
                        {
                                Vector2 origin = _mover.Rigidbody.worldCenterOfMass;
                                Vector2 direction = ((Vector2)target.bounds.center - origin).normalized;
                                
                                if (direction.sqrMagnitude < 0.001f)
                                        direction = Vector2.right * Renderer.Dir;
                                
                                WeaknessSlashDirection = direction;
                                
                                if (Mathf.Abs(direction.x) > 0.001f)
                                        Renderer.SetDir(direction.x);
                                
                                _weaknessPreviousAnimation = Renderer.Animator ? Renderer.Animator.GetCurrentAnimatorStateInfo(0).fullPathHash : 0;
                                
                                Renderer.SetParam("AttackNum", 1f);
                                Renderer.PlayAnimation(AttackAnimation);
                                
                                yield return new WaitForSeconds(weaknessSlashWindup);
                                
                                if (!target || !target.gameObject.activeInHierarchy)
                                        yield break;

                                float support = _mover.GetBodySupport(direction);
                                
                                yield return _mover.Approach(target, direction, weaknessSlashDashDuration, weaknessSlashObstacles);

                                if (target && target.gameObject.activeInHierarchy && damage is Component receiver && receiver)
                                {
                                        origin = _mover.Rigidbody.worldCenterOfMass;
                                        Vector2 point = target.ClosestPoint(origin);
                                        
                                        if (stackManager && stackManager.GetStack(receiver) > 0
                                            && Vector2.Distance(origin, point) <= support + weaknessSlashHitRange && !IsObstructed(origin, point))
                                        {
                                                WeaknessSlashPoint = point;
                                                int amount = Mathf.RoundToInt(PlayerManager.GetStat(StatType.Damage) * weaknessSlashDamageMultiplier);
                                                damage.ApplyDamage(new DamageData(Owner.gameObject, amount, point));
                                                stackManager.SpendStack(receiver, 1);
                                                _effects.Execute(PlayerEffectType.WeaknessSlash);
                                        }
                                }
                                yield return new WaitForSecondsRealtime(weaknessSlashRecovery);
                        }
                        finally
                        {
                                FinishWeaknessSlash();
                        }
                }

                private bool IsObstructed(Vector2 start, Vector2 end)
                {
                        return (end - start).sqrMagnitude > 0.000001f && Physics2D.Linecast(start, end, weaknessSlashObstacles).collider != null;
                }

                private void OnWeaknessHealthChanged(bool damaged)
                {
                        if (damaged && _isWeaknessSlash)
                                StopAttack();
                }

                private void FinishWeaknessSlash()
                {
                        if (!_isWeaknessSlash)
                                return;
                        
                        _isWeaknessSlash = false;
                        
                        if (_health)
                                _health.OnHealthChanged -= OnWeaknessHealthChanged;
                        
                        if (_mover)
                                _mover.StopImmediately();
                        
                        if (_mover != null && _health && !_health.IsDead)
                                _mover.SetCanMove(_previousCanMove);
                        
                        if (_weaknessPreviousAnimation != 0 && Renderer?.Animator && Renderer.Animator.GetCurrentAnimatorStateInfo(0).shortNameHash == AttackAnimation)
                                Renderer.PlayAnimation(_weaknessPreviousAnimation);
                        
                        _weaknessPreviousAnimation = 0;
                        _canAttack = false;
                        _isAttack = false;
                        IsEnd = true;
                        _co = null;
                }

                public void StopAttack()
                {
                        bool wasWeaknessSlash = _isWeaknessSlash;
                        
                        if (_co != null)
                                StopCoroutine(_co);
                        
                        _co = null;
                        
                        FinishWeaknessSlash();
                        
                        if (wasWeaknessSlash && _effects)
                                _effects.EndEffect(PlayerEffectType.WeaknessSlash);
                        
                        _canAttack = false;
                        _isAttack = false;
                        IsEnd = true;
                }

                private void OnDisable()
                {
                        StopAttack();
                        if (_effects)
                                _effects.EndEffect(PlayerEffectType.WeaknessSlash);
                }
        }
}
