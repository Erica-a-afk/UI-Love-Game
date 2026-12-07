using System.Collections;
using System.Collections.Generic;
using _Members.All._Interface;
using _Members.All._GameModule;
using DevLib.ModuleSystem;
using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYG.Scripts.Weaks
{
        public class StackManager : MonoBehaviour
        {
                [SerializeField, Min(1)] private int stackLimit = 5;
                [SerializeField] private GameObject orbitCenter;
                [Tooltip("대상 없는 기존 AddStack/SpendStack 호출에 사용할 기본 대상입니다.")]
                [SerializeField] private Transform targetTrm;
                [SerializeField] private Vector2 offset;
                [SerializeField] private GameObject _stackPrefabs;
                [SerializeField] private GameObject stackGainEffect;
                [SerializeField, Min(0f)] private float orbitRadius = 0.6f;
                [Tooltip("초당 회전 각도. 음수면 시계 방향으로 회전합니다.")]
                [SerializeField] private float rotationSpeed = 90f;
                [SerializeField] private float startAngle = 90f;
                [SerializeField, Min(0f)] private float disappearDuration = 0.3f;

                private sealed class TargetStack
                {
                        public Component Target;
                        public int Count;
                        public Transform Center;
                        public readonly List<GameObject> Objects = new();
                }

                private static readonly int WipeBounds = Shader.PropertyToID("_WipeBounds");
                private static readonly int WipeProgress = Shader.PropertyToID("_WipeProgress");
                private static readonly int MainTex = Shader.PropertyToID("_MainTex");
                private readonly Dictionary<Component, TargetStack> _targets = new();
                private readonly List<Component> _removedTargets = new();
                private Material _wipeMaterial;
                private float _orbitAngle;
                private Quaternion OrbitRotation => orbitCenter ? orbitCenter.transform.rotation : Quaternion.identity;
                public int Stack => GetStack(targetTrm);

                private void Awake()
                {
                        if (!stackGainEffect)
                                stackGainEffect = Resources.Load<GameObject>("StackGainEffect");
                        ServiceLocator.Register(this);
                }

                public Component ResolveTarget(Component source)
                {
                        if (!source)
                                return null;
                        var attackSource = source.GetComponentInParent<AttackSource>();
                        if (attackSource && attackSource.Attacker)
                                source = attackSource.Attacker.transform;
                        var receiver = source.GetComponentInParent<IDamageable>() as Component;
                        if (receiver)
                                return receiver;

                        var owner = source.GetComponentInParent<ModuleOwner>();
                        return owner ? owner.GetComponentInChildren<IDamageable>() as Component : null;
                }

                public int GetStack(Component target)
                {
                        var key = ResolveTarget(target);
                        return key && _targets.TryGetValue(key, out var data) ? data.Count : 0;
                }

                public bool CanAddStack(Component target)
                {
                        return ResolveTarget(target) && GetStack(target) < Mathf.Max(1, stackLimit);
                }

                public void AddStack(Component target, int amount = 1)
                {
                        var key = ResolveTarget(target);
                        if (!key || !key.gameObject.activeInHierarchy || amount <= 0)
                                return;
                        if (!_targets.TryGetValue(key, out var data))
                        {
                                data = new TargetStack { Target = key };
                                _targets.Add(key, data);
                        }
                        data.Count = Mathf.Min(data.Count + amount, Mathf.Max(1, stackLimit));
                        RefreshDisplay(data);
                }

                public void SpendStack(Component target, int amount = 1)
                {
                        var key = ResolveTarget(target);
                        if (!key || amount <= 0 || !_targets.TryGetValue(key, out var data))
                                return;
                        data.Count = Mathf.Max(data.Count - amount, 0);
                        RefreshDisplay(data);
                }

                public void AddStack(int amount = 1) => AddStack(targetTrm, amount);
                public void SpendStack(int amount = 100) => SpendStack(targetTrm, amount);

                private void LateUpdate()
                {
                        _orbitAngle = Mathf.Repeat(_orbitAngle + rotationSpeed * Time.deltaTime, 360f);
                        _removedTargets.Clear();
                        foreach (var pair in _targets)
                        {
                                var data = pair.Value;
                                if (!data.Target || !data.Target.gameObject.activeInHierarchy)
                                {
                                        if (data.Center) Destroy(data.Center.gameObject);
                                        _removedTargets.Add(pair.Key);
                                        continue;
                                }
                                if (!data.Center)
                                        continue;
                                data.Center.position = data.Target.transform.position + (Vector3)offset;
                                float step = data.Objects.Count > 0 ? 360f / data.Objects.Count : 0f;
                                for (int i = 0; i < data.Objects.Count; i++)
                                        if (data.Objects[i])
                                                data.Objects[i].transform.position = GetOrbitPosition(data, startAngle + _orbitAngle + step * i);
                        }
                        foreach (var key in _removedTargets)
                                _targets.Remove(key);
                }

                private Vector3 GetOrbitPosition(TargetStack data, float angle)
                {
                        float radians = angle * Mathf.Deg2Rad;
                        Vector3 local = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0f) * Mathf.Max(0f, orbitRadius);
                        return data.Center.position + OrbitRotation * local;
                }

                private void RefreshDisplay(TargetStack data)
                {
                        if (!data.Center)
                        {
                                data.Center = new GameObject($"Stack Orbit Center ({data.Target.name})").transform;
                                data.Center.SetParent(transform, false);
                                data.Center.position = data.Target.transform.position + (Vector3)offset;
                        }
                        while (data.Objects.Count > data.Count)
                        {
                                int last = data.Objects.Count - 1;
                                if (data.Objects[last])
                                        StartCoroutine(Disappear(data.Objects[last], data));
                                data.Objects.RemoveAt(last);
                        }
                        if (!_stackPrefabs)
                                return;
                        while (data.Objects.Count < data.Count)
                        {
                                float angle = startAngle + _orbitAngle + 360f / data.Count * data.Objects.Count;
                                Vector3 position = GetOrbitPosition(data, angle);
                                var item = Instantiate(_stackPrefabs, position,
                                        _stackPrefabs.transform.rotation, data.Center);
                                data.Objects.Add(item);
                                if (!stackGainEffect)
                                        continue;

                                var effect = Instantiate(stackGainEffect, position, Quaternion.identity, data.Center);
                                var source = item.GetComponentInChildren<SpriteRenderer>();
                                if (!source)
                                        continue;
                                foreach (var renderer in effect.GetComponentsInChildren<ParticleSystemRenderer>())
                                {
                                        renderer.sortingLayerID = source.sortingLayerID;
                                        renderer.sortingOrder = source.sortingOrder + 20 + renderer.sortingOrder;
                                }
                        }
                }

                private IEnumerator Disappear(GameObject item, TargetStack data)
                {
                        var renderers = item.GetComponentsInChildren<SpriteRenderer>();
                        if (disappearDuration <= 0f || renderers.Length == 0)
                        {
                                Destroy(item);
                                yield break;
                        }
                        if (!_wipeMaterial)
                        {
                                var shader = Resources.Load<Shader>("StackDiagonalWipe");
                                if (!shader || !shader.isSupported)
                                {
                                        Destroy(item);
                                        yield break;
                                }
                                _wipeMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
                        }
                        foreach (var renderer in renderers)
                                renderer.sharedMaterial = _wipeMaterial;
                        Vector3 relative = Quaternion.Inverse(OrbitRotation) * (item.transform.position - data.Center.position);
                        float angleOffset = Mathf.Atan2(relative.y, relative.x) * Mathf.Rad2Deg - _orbitAngle;
                        var properties = new MaterialPropertyBlock();
                        float elapsed = 0f;
                        while (item && data.Target && data.Target.gameObject.activeInHierarchy && data.Center && elapsed < disappearDuration)
                        {
                                item.transform.position = GetOrbitPosition(data, angleOffset + _orbitAngle);
                                Bounds bounds = new Bounds(item.transform.position, Vector3.zero);
                                bool hasBounds = false;
                                foreach (var renderer in renderers)
                                {
                                        if (!renderer || !renderer.sprite) continue;
                                        if (!hasBounds) { bounds = renderer.bounds; hasBounds = true; }
                                        else bounds.Encapsulate(renderer.bounds);
                                }
                                foreach (var renderer in renderers)
                                {
                                        if (!renderer || !renderer.sprite) continue;
                                        renderer.GetPropertyBlock(properties);
                                        properties.SetTexture(MainTex, renderer.sprite.texture);
                                        properties.SetVector(WipeBounds, new Vector4(bounds.min.x, bounds.min.y,
                                                Mathf.Max(bounds.size.x, 0.00001f), Mathf.Max(bounds.size.y, 0.00001f)));
                                        properties.SetFloat(WipeProgress, Mathf.Clamp01(elapsed / disappearDuration));
                                        renderer.SetPropertyBlock(properties);
                                }
                                elapsed += Time.deltaTime;
                                yield return null;
                        }
                        if (item) Destroy(item);
                }

                private void OnDestroy()
                {
                        StopAllCoroutines();
                        foreach (var data in _targets.Values)
                                if (data.Center) Destroy(data.Center.gameObject);
                        _targets.Clear();
                        if (_wipeMaterial) Destroy(_wipeMaterial);
                        if (ServiceLocator.Get<StackManager>() == this)
                                ServiceLocator.Unregister<StackManager>();
                }
        }
}
