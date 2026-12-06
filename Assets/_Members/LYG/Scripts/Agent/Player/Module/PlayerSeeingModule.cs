using System;
using System.Collections.Generic;
using _Members.LYG.Scripts.Weaks;
using DevLib.ModuleSystem;
using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        [DisallowMultipleComponent]
        public class PlayerSeeingModule : MonoModule
        {
                [SerializeField] private StackManager stackManager;
                [SerializeField, Min(0.01f)] private float chargeInterval = 1.5f;
                [SerializeField] private LayerMask bossLayer;
                [SerializeField, Min(0.1f)] private float focusDistance = 100f;

                private readonly Plane[] _frustum = new Plane[6];
                private readonly List<RaycastHit2D> _focusHits = new(16);
                private PlayerController _player;
                private Component _chargeTarget;
                private Component _readyTarget;
                private float _chargeTime;
                private bool _isSeeing;
                private bool _canCharge;

                public event Action OnSeeingReady;
                public event Action<bool> OnMovementLockRequested;
                public Collider2D FocusTarget { get; private set; }
                public bool IsFocusing => (_canCharge || _isSeeing) && CanKeepCharging();
                public bool ShouldStopMoving => IsHoldingShift && (!stackManager || !FocusTarget
                        || stackManager.CanAddStack(FocusTarget));

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        _player = owner as PlayerController;
                        _chargeTime = 0f;
                        _isSeeing = false;
                        _canCharge = false;
                        _chargeTarget = _readyTarget = null;
                        FocusTarget = null;
                        if (bossLayer.value == 0)
                                bossLayer = LayerMask.GetMask("Boss");
                }

                private void Start()
                {
                        if (!stackManager)
                                stackManager = ServiceLocator.Get<StackManager>();
                        if (!stackManager)
                                Debug.LogWarning($"{name}: StackManager를 연결해주세요.", this);
                }

                private bool IsHoldingShift => _player && _player.Input.IsLookHeld && !_player.Health.IsDead;

                private void Update()
                {
                        bool holding = (_canCharge || _isSeeing) && IsHoldingShift;
                        if (holding)
                                RefreshFocusTarget();
                        else
                                FocusTarget = null;
                        if (_canCharge && IsHoldingShift)
                                OnMovementLockRequested?.Invoke(ShouldStopMoving);
                        if (_player && _player.Effecter)
                        {
                                if (IsFocusing) _player.Effecter.Execute(PlayerEffectType.Seeing);
                                else _player.Effecter.EndEffect(PlayerEffectType.Seeing);
                        }

                        var target = stackManager ? stackManager.ResolveTarget(FocusTarget) : null;
                        if (target != _chargeTarget)
                        {
                                _chargeTarget = target;
                                _chargeTime = 0f;
                                _readyTarget = null;
                        }
                        // Seeing 애니메이션 중에는 다음 스택의 충전 시간을 누적하지 않습니다.
                        if (!_canCharge || _isSeeing || !CanKeepCharging())
                        {
                                _chargeTime = 0f;
                                _readyTarget = null;
                                return;
                        }
                        float interval = Mathf.Max(0.01f, chargeInterval);
                        _chargeTime = Mathf.Min(_chargeTime + Time.deltaTime, interval);
                        if (_chargeTime >= interval)
                        {
                                _readyTarget = _chargeTarget;
                                OnSeeingReady?.Invoke();
                        }
                }

                public void RefreshFocusTarget()
                {
                        FocusTarget = IsHoldingShift ? FindVisibleBoss() : null;
                }

                private Collider2D FindVisibleBoss()
                {
                        var camera = _player.Effecter.MainCam;
                        if (!camera || !stackManager || !_player.Input.TryGetWorldMousePosition(_player.transform.position.z, out var mouse))
                                return null;
                        Vector2 origin = _player.Renderer.SRenderer.bounds.center;
                        Vector2 direction = (Vector2)mouse - origin;
                        if (direction.sqrMagnitude < 0.000001f)
                                return null;
                        var filter = new ContactFilter2D { useTriggers = true };
                        filter.SetLayerMask(bossLayer);
                        Physics2D.Raycast(origin, direction.normalized, filter, _focusHits, focusDistance);
                        GeometryUtility.CalculateFrustumPlanes(camera, _frustum);
                        Collider2D selected = null;
                        float closest = float.PositiveInfinity;
                        foreach (var hit in _focusHits)
                        {
                                var target = hit.collider;
                                if (!target || !stackManager.ResolveTarget(target)
                                    || (camera.cullingMask & (1 << target.gameObject.layer)) == 0
                                    || !GeometryUtility.TestPlanesAABB(_frustum, target.bounds))
                                        continue;
                                // 앞의 다른 적이 광선을 가려도 커서로 가리킨 적을 우선합니다.
                                float distance = (target.ClosestPoint(mouse) - (Vector2)mouse).sqrMagnitude;
                                if (distance >= closest) continue;
                                closest = distance;
                                selected = target;
                        }
                        return selected;
                }

                private bool CanFocus()
                {
                        return IsHoldingShift && FocusTarget
                                && FocusTarget.enabled && FocusTarget.gameObject.activeInHierarchy;
                }

                private bool CanKeepCharging()
                {
                        return stackManager && CanFocus() && stackManager.CanAddStack(FocusTarget);
                }

                public void SetCanCharge(bool canCharge) => _canCharge = canCharge;

                public bool CanSeeing()
                {
                        return _canCharge && !_isSeeing && _readyTarget && CanKeepCharging()
                                && _chargeTime >= Mathf.Max(0.01f, chargeInterval);
                }

                public void Seeing()
                {
                        if (_isSeeing || !_readyTarget || !CanKeepCharging())
                                return;
                        _isSeeing = true;
                        _chargeTime = 0f;
                        stackManager.AddStack(_readyTarget, 1);
                        _readyTarget = null;
                }

                public void EndSeeing()
                {
                        _isSeeing = false;
                        _chargeTime = 0f;
                }

                private void OnDisable()
                {
                        _chargeTime = 0f;
                        _isSeeing = _canCharge = false;
                        _chargeTarget = _readyTarget = null;
                        FocusTarget = null;
                        if (_player && _player.Effecter)
                                _player.Effecter.EndEffect(PlayerEffectType.Seeing);
                }
        }
}
