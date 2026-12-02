using System.Collections.Generic;
using _Members.All._GameModule;
using _Members.All._Interface;
using UnityEngine;

namespace LYW.SkywardBeamFX
{
    [RequireComponent(typeof(SkywardBeamEffect))]
    public class SkywardBeamHitbox : MonoBehaviour
    {
        public int damage = 10;
        public LayerMask playerLayer;
        [Min(0.01f)] public float hitInterval = 0.2f;
        [Range(0.1f, 1f)] public float widthRatio = 0.9f;
        public PolygonCollider2D area;

        private SkywardBeamEffect effect;
        private readonly List<Collider2D> contacts = new List<Collider2D>();
        private readonly Dictionary<IDamageable, float> nextHit = new Dictionary<IDamageable, float>();
        private readonly float[] heights = { 0, 0.02f, 0.05f, 0.1f, 0.2f, 0.4f, 0.65f, 0.85f, 0.94f, 0.98f, 1 };
        private readonly Vector2[] outline = new Vector2[20];

        private void Awake()
        {
            effect = GetComponent<SkywardBeamEffect>();
            effect.Played += ResetHits;
            area.enabled = false;
        }

        private void OnDestroy()
        {
            if (effect) effect.Played -= ResetHits;
        }

        private void OnDisable()
        {
            if (area) area.enabled = false;
            ResetHits();
        }

        private void ResetHits() => nextHit.Clear();
        private void LateUpdate() => CheckHits(Time.time);

        private void CheckHits(float time)
        {
            Vector3 scale = effect.beam.transform.localScale;
            area.enabled = effect.IsPlaying && effect.ShotAge >= 0 && scale.x > 0.001f && scale.y > 0.001f;
            if (!area.enabled) return;

            // Follow the solid beam's rounded profile; the surrounding glow is harmless.
            float aspect = scale.y / scale.x;
            float cap = Mathf.Lerp(0.018f, Mathf.Clamp(0.55f / aspect, 0.015f, 0.24f), Mathf.Clamp01(effect.ShotAge / 0.18f));
            for (int i = 0; i < heights.Length; i++)
            {
                float y = heights[i];
                float neck = Mathf.Clamp01(y * aspect * 3);
                float radius = (0.54f + Mathf.Pow(2, -Mathf.Pow((y - 0.13f) * 9, 2)) * 0.15f);
                radius *= Mathf.Sqrt(neck * (2 - neck)) * (1 - y * 0.1f);
                float tip = Mathf.Max((y - 1 + cap) / cap, 0);
                radius *= Mathf.Sqrt(Mathf.Max(1 - tip * tip, 0)) * 0.5f * widthRatio;
                outline[i] = new Vector2(-radius, y);
                if (i > 0 && i < heights.Length - 1)
                    outline[outline.Length - i] = new Vector2(radius, y);
            }
            area.SetPath(0, outline);
            Physics2D.SyncTransforms();
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = playerLayer, useTriggers = true };
            area.Overlap(filter, contacts);
            foreach (var contact in contacts)
            {
                if (contact.transform.IsChildOf(transform)) continue;
                var target = contact.GetComponentInParent<IDamageable>();
                if (target == null || (nextHit.TryGetValue(target, out float next) && time < next)) continue;
                nextHit[target] = time + hitInterval;
                target.ApplyDamage(new DamageData(gameObject, damage));
            }
        }
    }
}
