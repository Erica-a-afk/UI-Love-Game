using System;
using System.Collections.Generic;
using _Members.LYG.Scripts.Agent;
using _Members.LYG.Scripts.Agent.Module;
using _Members.LYG.Scripts.Agent.Player;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.LYG.Scripts.UI
{
        [DisallowMultipleComponent]
        public class PlayerBuffUI : MonoBehaviour
        {
                [Serializable]
                private struct BuffIcon
                {
                        public string buffName;
                        public Sprite icon;
                        public bool matchStat;
                        public StatType stat;
                }

                [SerializeField] private AgentStatModule stats;
                [SerializeField] private List<BuffIcon> icons = new();
                [SerializeField] private Sprite defaultIcon;
                [SerializeField] private Vector2 iconSize = new(48f, 48f);

                private readonly Dictionary<(string, Sprite), UnityEngine.UI.Image> _visible = new();
                [SerializeField] private Color timerColor = new(0f, 0f, 0f, 0.7f);

                private readonly Dictionary<(string, Sprite), UnityEngine.UI.Image> _timerMasks = new();
                private readonly Dictionary<(string, Sprite), float> _durations = new();
                private readonly Dictionary<(string, Sprite), float> _remaining = new();
                private readonly HashSet<(string, Sprite)> _required = new();
                private readonly List<(string, Sprite)> _expired = new();
                private AgentStatModule _boundStats;
                private bool _started;

                private void Start()
                {
                        _started = true;
                        Bind();
                }

                private void OnEnable()
                {
                        if (_started)
                                Bind();
                }

                private void Bind()
                {
                        _boundStats = stats ? stats : PlayerManager.Stat;
                        if (!_boundStats)
                        {
                                Debug.LogWarning($"{name}: 플레이어의 AgentStatModule을 연결해주세요.", this);
                                return;
                        }
                        _boundStats.OnBuffsChanged += Refresh;
                        Refresh();
                }

                private Sprite ResolveIcon(BuffStatData buff)
                {
                        Sprite fallback = defaultIcon;
                        foreach (var entry in icons)
                        {
                                if (entry.buffName != buff.name || !entry.icon)
                                        continue;
                                if (!entry.matchStat)
                                {
                                        fallback = entry.icon;
                                        continue;
                                }
                                if (buff.statDatas == null)
                                        continue;
                                foreach (var stat in buff.statDatas)
                                        if (stat.name == entry.stat)
                                                return entry.icon;
                        }
                        return fallback;
                }

                private void Refresh()
                {
                        _required.Clear();
                        foreach (var buff in _boundStats.Buffs)
                        {
                                if (buff.cooldown <= 0f)
                                        continue;
                                var sprite = ResolveIcon(buff);
                                if (!sprite)
                                        continue;
                                var key = (buff.name, sprite);
                                _required.Add(key);
                                _durations.TryGetValue(key, out float duration);
                                _durations[key] = Mathf.Max(duration, buff.cooldown);
                                if (_visible.ContainsKey(key))
                                        continue;
                                var item = new GameObject($"Buff Icon - {buff.name}", typeof(RectTransform),
                                        typeof(CanvasRenderer), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
                                item.layer = gameObject.layer;
                                item.transform.SetParent(transform, false);
                                var image = item.GetComponent<UnityEngine.UI.Image>();
                                image.sprite = sprite;
                                image.preserveAspect = true;
                                image.raycastTarget = false;
                                image.rectTransform.sizeDelta = iconSize;
                                var layout = item.GetComponent<LayoutElement>();
                                layout.preferredWidth = iconSize.x;
                                layout.preferredHeight = iconSize.y;
                                layout.flexibleWidth = 0f;
                                layout.flexibleHeight = 0f;
                                _visible.Add(key, image);
                                var maskObject = new GameObject("Duration Mask", typeof(RectTransform),
                                        typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
                                maskObject.layer = gameObject.layer;
                                maskObject.transform.SetParent(item.transform, false);
                                var mask = maskObject.GetComponent<UnityEngine.UI.Image>();
                                mask.rectTransform.anchorMin = Vector2.zero;
                                mask.rectTransform.anchorMax = Vector2.one;
                                mask.rectTransform.offsetMin = Vector2.zero;
                                mask.rectTransform.offsetMax = Vector2.zero;
                                mask.sprite = sprite;
                                mask.preserveAspect = true;
                                mask.raycastTarget = false;
                                mask.color = timerColor;
                                mask.type = UnityEngine.UI.Image.Type.Filled;
                                mask.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
                                mask.fillOrigin = (int)UnityEngine.UI.Image.Origin360.Top;
                                mask.fillClockwise = true;
                                mask.fillAmount = 0f;
                                _timerMasks.Add(key, mask);
                        }

                        _expired.Clear();
                        foreach (var pair in _durations)
                                if (!_required.Contains(pair.Key))
                                        _expired.Add(pair.Key);
                        foreach (var key in _expired)
                        {
                                if (_visible.TryGetValue(key, out var expiredIcon) && expiredIcon)
                                {
                                        expiredIcon.gameObject.SetActive(false);
                                        Destroy(expiredIcon.gameObject);
                                }
                                _visible.Remove(key);
                                _timerMasks.Remove(key);
                                _durations.Remove(key);
                        }
                }

                private void Update()
                {
                        if (!_boundStats || _visible.Count == 0)
                                return;

                        _remaining.Clear();
                        foreach (var buff in _boundStats.Buffs)
                        {
                                var key = (buff.name, ResolveIcon(buff));
                                if (!_visible.ContainsKey(key))
                                        continue;
                                _remaining.TryGetValue(key, out float remaining);
                                _remaining[key] = Mathf.Max(remaining, buff.cooldown);
                        }
                        foreach (var pair in _timerMasks)
                        {
                                if (!pair.Value)
                                        continue;
                                _remaining.TryGetValue(pair.Key, out float remaining);
                                float duration = _durations[pair.Key];
                                pair.Value.fillAmount = duration > 0f
                                        ? 1f - Mathf.Clamp01(remaining / duration) : 1f;
                        }
                }

                private void OnDisable()
                {
                        if (_boundStats)
                                _boundStats.OnBuffsChanged -= Refresh;
                        _boundStats = null;
                        foreach (var image in _visible.Values)
                                if (image)
                                {
                                        image.gameObject.SetActive(false);
                                        Destroy(image.gameObject);
                                }
                        _visible.Clear();
                        _timerMasks.Clear();
                        _remaining.Clear();
                }
        }
}