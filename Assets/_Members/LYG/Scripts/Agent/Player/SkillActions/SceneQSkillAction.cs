using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using _Members.LYG.Scripts.Agent.Player.EffectActions;
using _Members.LYG.Scripts.Agent.Player.Module;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Scene Q", menuName = "Eric/Skill/Scene Q", order = 5)]
        public class SceneQSkillAction : SkillActionSO
        {
                [SerializeField, Min(0.01f)] private float _wipeDuration = 0.24f;

                private PlayerEffectModule _activeEffectModule;
                private SceneQSpriteWipeEffectAction _activeEffect;
                private GameObject _activeOwner;
                private float _previousTimeScale;
                private int _castVersion;
                private bool _castActive;
                private bool _ownsTimeScale;

                public override bool CanExecute()
                {
                        return !IsCooldown && !IsUsing && !_castActive;
                }

                public override void Execute(GameObject owner)
                {
                        if (!CanExecute() || !owner)
                                return;

                        Camera camera = Camera.main;
                        Mouse mouse = Mouse.current;
                        if (!camera || mouse == null || !owner.activeInHierarchy ||
                            !owner.TryGetComponent(out Rigidbody2D body) || !body.simulated ||
                            !owner.TryGetComponent(out CapsuleCollider2D capsule) || !capsule.enabled || capsule.isTrigger)
                                return;

                        Ray mouseRay = camera.ScreenPointToRay(mouse.position.ReadValue());
                        var playerPlane = new Plane(Vector3.forward, owner.transform.position);
                        if (!playerPlane.Raycast(mouseRay, out float distance))
                                return;
                        Vector2 worldPos = mouseRay.GetPoint(distance);
                        int castVersion = ++_castVersion;
                        _activeOwner = owner;
                        _castActive = true;
                        IsUsing = true;
                        try
                        {
                                base.Execute(owner);
                        }
                        catch
                        {
                                if (IsCurrentCast(castVersion))
                                        EndCast();
                                throw;
                        }
                        if (IsCurrentCast(castVersion))
                                PlaySkill(owner, worldPos, castVersion).Forget();
                }

                private async UniTask PlaySkill(GameObject owner, Vector2 destination, int castVersion)
                {
                        try
                        {
                                if (!IsCurrentCast(castVersion) || !owner || !owner.activeInHierarchy)
                                        return;
                                PlayerEffectModule effects = owner.TryGetComponent(out PlayerController player) ? player.Effecter : null;
                                var effect = effects && effects.isActiveAndEnabled
                                        ? effects.EffectStructs?.Find(static entry => entry.efEnum == PlayerEffectType.SceneQ).action
                                                as SceneQSpriteWipeEffectAction
                                        : null;
                                if (!effect)
                                {
                                        Teleport(owner, destination);
                                        return;
                                }

                                _activeEffectModule = effects;
                                _activeEffect = effect;
                                effect.SetDuration(_wipeDuration);
                                effects.Execute(PlayerEffectType.SceneQ);

                                if (effect.CanRender)
                                {
                                        // 슬로우 도중 텔레포트해도 느린 값을 복구 기준으로 남기지 않습니다.
                                        effects.EndEffect(PlayerEffectType.WeaknessSlash);
                                        effects.EndEffect(PlayerEffectType.Hit);
                                        effects.EndEffect(PlayerEffectType.Parry);
                                        _previousTimeScale = Time.timeScale;
                                        _ownsTimeScale = true;
                                        Time.timeScale = 0f;
                                        if (!await WaitForWipe(effect, castVersion))
                                                return;

                                        Teleport(owner, destination);
                                        effect.StartReveal();
                                        if (!await WaitForWipe(effect, castVersion))
                                                return;
                                }
                                else
                                {
                                        Teleport(owner, destination);
                                }
                        }
                        finally
                        {
                                if (IsCurrentCast(castVersion))
                                        EndCast();
                        }
                }

                private async UniTask<bool> WaitForWipe(SceneQSpriteWipeEffectAction effect, int castVersion)
                {
                        while (true)
                        {
                                if (!IsCurrentCast(castVersion) || !_activeOwner || !_activeOwner.activeInHierarchy || !_activeEffectModule ||
                                    !_activeEffectModule.isActiveAndEnabled || !effect || !effect.CanRender)
                                        return false;
                                if (effect.IsPhaseComplete)
                                        return true;

                                Time.timeScale = 0f;
                                await UniTask.NextFrame(PlayerLoopTiming.LastPreLateUpdate);
                        }
                }

                private bool IsCurrentCast(int castVersion)
                {
                        return _castActive && castVersion == _castVersion;
                }

                private void Teleport(GameObject owner, Vector2 destination)
                {
                        if (!owner.TryGetComponent(out Rigidbody2D body) || !body.simulated ||
                            !owner.TryGetComponent(out CapsuleCollider2D capsule) || !capsule.enabled || capsule.isTrigger)
                                return;

                        Physics2D.SyncTransforms();
                        int obstacleLayers = Physics2D.GetLayerCollisionMask(capsule.gameObject.layer);
                        obstacleLayers |= capsule.includeLayers.value | body.includeLayers.value;
                        obstacleLayers &= ~(capsule.excludeLayers.value | body.excludeLayers.value);

                        Vector2 landing = new LandingSearch(capsule, body.position, obstacleLayers)
                                .FindNearest(destination, body.position);
                        body.position = landing;
                        Transform playerTransform = owner.transform;
                        playerTransform.position = new Vector3(landing.x, landing.y, playerTransform.position.z);
                }

                public override void StopImmediately()
                {
                        if (!_castActive)
                        {
                                IsUsing = false;
                                return;
                        }

                        ++_castVersion;
                        EndCast();
                }

                private void EndCast()
                {
                        var effects = _activeEffectModule;
                        var effect = _activeEffect;
                        bool restoreTimeScale = _ownsTimeScale;
                        float previousTimeScale = _previousTimeScale;
                        _activeEffectModule = null;
                        _activeEffect = null;
                        _activeOwner = null;
                        _castActive = false;
                        _ownsTimeScale = false;
                        IsUsing = false;
                        try
                        {
                                if (effects)
                                        effects.EndEffect(PlayerEffectType.SceneQ);
                                else if (effect)
                                        effect.EndEffect();
                        }
                        finally
                        {
                                if (restoreTimeScale)
                                        Time.timeScale = previousTimeScale;
                                SkillEnd();
                        }
                }

                private void OnDisable()
                {
                        StopImmediately();
                }

                private sealed class LandingSearch
                {
                        private const float Clearance = 0.02f;
                        private const float SearchStep = 0.08f;
                        private const int DirectionCount = 32;
                        private const float AngleStep = 2f * Mathf.PI / DirectionCount;

                        private readonly PhysicsScene2D _physicsScene;
                        private readonly CapsuleCollider2D _capsule;
                        private readonly Rigidbody2D _body;
                        private readonly ContactFilter2D _filter;
                        private readonly Vector2 _centerOffset;
                        private readonly Vector2 _size;
                        private readonly CapsuleDirection2D _capsuleDirection;
                        private readonly float _rotation;
                        private readonly List<Collider2D> _overlaps = new(16);
                        private readonly List<GroundOutline> _outlines = new();

                        public LandingSearch(CapsuleCollider2D capsule, Vector2 origin, int obstacleLayers)
                        {
                                _capsule = capsule;
                                _body = capsule.attachedRigidbody;
                                Transform transform = capsule.transform;
                                _physicsScene = capsule.gameObject.scene.GetPhysicsScene2D();
                                _centerOffset = (Vector2)transform.TransformPoint(capsule.offset) - origin;
                                Vector3 scale = transform.lossyScale;
                                _size = Vector2.Scale(capsule.size, new Vector2(Mathf.Abs(scale.x), Mathf.Abs(scale.y)))
                                        + Vector2.one * (Clearance * 2f);
                                _capsuleDirection = capsule.direction;
                                _rotation = transform.eulerAngles.z;

                                var filter = new ContactFilter2D { useTriggers = false };
                                filter.SetLayerMask(obstacleLayers);
                                _filter = filter;

                                foreach (var composite in Object.FindObjectsByType<CompositeCollider2D>(FindObjectsSortMode.None))
                                {
                                        if (!composite.enabled || composite.isTrigger ||
                                            composite.geometryType != CompositeCollider2D.GeometryType.Outlines ||
                                            (obstacleLayers & (1 << composite.gameObject.layer)) == 0 ||
                                            composite.gameObject.scene.GetPhysicsScene2D() != _physicsScene ||
                                            (composite.attachedRigidbody && !composite.attachedRigidbody.simulated) ||
                                            !IsObstacle(composite))
                                                continue;

                                        _outlines.Add(new GroundOutline(composite));
                                }
                        }

                        public Vector2 FindNearest(Vector2 destination, Vector2 origin)
                        {
                                if (CanLand(destination))
                                        return destination;

                                float limit = Vector2.Distance(destination, origin);
                                if (!CanLand(origin))
                                        limit = Mathf.Max(limit, _size.magnitude);

                                float previousRadius = 0f;
                                while (previousRadius < limit)
                                {
                                        float radius = Mathf.Min(limit, previousRadius + Mathf.Max(SearchStep, previousRadius * 0.12f));
                                        float bestDistance = float.PositiveInfinity;
                                        float bestAngle = 0f;
                                        for (int i = 0; i < DirectionCount; i++)
                                        {
                                                float angle = i * AngleStep;
                                                Vector2 direction = GetDirection(angle);
                                                if (!CanLand(destination + direction * radius))
                                                        continue;

                                                float distance = RefineDistance(destination, direction, previousRadius, radius);
                                                if (distance >= bestDistance)
                                                        continue;

                                                bestDistance = distance;
                                                bestAngle = angle;
                                        }

                                        if (bestDistance < float.PositiveInfinity)
                                                return RefineAngle(destination, bestAngle, bestDistance);

                                        previousRadius = radius;
                                }

                                return origin;
                        }

                        private Vector2 RefineAngle(Vector2 destination, float angle, float distance)
                        {
                                float step = AngleStep * 0.5f;
                                for (int i = 0; i < 3; i++, step *= 0.5f)
                                {
                                        float centerAngle = angle;
                                        for (int side = -1; side <= 1; side += 2)
                                        {
                                                float testAngle = centerAngle + side * step;
                                                Vector2 direction = GetDirection(testAngle);
                                                if (!CanLand(destination + direction * distance))
                                                        continue;

                                                float testDistance = RefineDistance(destination, direction, 0f, distance);
                                                if (testDistance >= distance)
                                                        continue;

                                                distance = testDistance;
                                                angle = testAngle;
                                        }
                                }

                                return destination + GetDirection(angle) * distance;
                        }

                        private float RefineDistance(Vector2 destination, Vector2 direction, float inner, float outer)
                        {
                                for (int i = 0; i < 8; i++)
                                {
                                        float midpoint = (inner + outer) * 0.5f;
                                        if (CanLand(destination + direction * midpoint))
                                                outer = midpoint;
                                        else
                                                inner = midpoint;
                                }

                                return outer;
                        }

                        private bool CanLand(Vector2 position)
                        {
                                Vector2 center = position + _centerOffset;
                                int count = _physicsScene.OverlapCapsule(center, _size, _capsuleDirection, _rotation, _filter, _overlaps);
                                for (int i = 0; i < count; i++)
                                {
                                        if (IsObstacle(_overlaps[i]))
                                                return false;
                                }

                                foreach (var outline in _outlines)
                                {
                                        if (outline.Contains(center))
                                                return false;
                                }

                                return true;
                        }

                        private bool IsObstacle(Collider2D collider)
                        {
                                if (!collider || collider == _capsule || (_body && collider.attachedRigidbody == _body))
                                        return false;
                                return !Physics2D.GetIgnoreCollision(_capsule, collider);
                        }

                        private static Vector2 GetDirection(float angle)
                        {
                                return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                        }
                }

                private sealed class GroundOutline
                {
                        private readonly Bounds _bounds;
                        private readonly Vector2[][] _paths;

                        public GroundOutline(CompositeCollider2D collider)
                        {
                                _bounds = collider.bounds;
                                _paths = new Vector2[collider.pathCount][];
                                var points = new List<Vector2>();
                                for (int i = 0; i < _paths.Length; i++)
                                {
                                        int count = collider.GetPath(i, points);
                                        Vector2[] worldPath = new Vector2[count];
                                        for (int j = 0; j < count; j++)
                                                worldPath[j] = collider.transform.TransformPoint(points[j]);
                                        _paths[i] = worldPath;
                                }
                        }

                        public bool Contains(Vector2 point)
                        {
                                if (!_bounds.Contains(new Vector3(point.x, point.y, _bounds.center.z)))
                                        return false;

                                bool inside = false;
                                foreach (Vector2[] path in _paths)
                                {
                                        for (int i = 0, previous = path.Length - 1; i < path.Length; previous = i++)
                                        {
                                                Vector2 start = path[previous];
                                                Vector2 end = path[i];
                                                if ((start.y > point.y) == (end.y > point.y))
                                                        continue;

                                                float crossing = start.x + (point.y - start.y) * (end.x - start.x) / (end.y - start.y);
                                                if (point.x < crossing)
                                                        inside = !inside;
                                        }
                                }

                                return inside;
                        }
                }
        }
}
