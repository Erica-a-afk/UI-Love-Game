using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using _01._Scripts.TextBoxScripts.Structs;
using _Members.LYG.Scripts.SaveSystem;
using _Members.LYG.Scripts.Settings;
using _Members.LYW._01.Scripts.NewGame;
using Cysharp.Threading.Tasks;
using DevLib.ServiceLocator;
using TMPro;
using UnityEngine;

namespace _01._Scripts.TextBoxScripts
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TextPrinter : MonoBehaviour
    {
        [SerializeField] private float waveAmplitude = 5f;
        [SerializeField] private float waveSpeed = 3f;
        [SerializeField] private float waveSpacing = 0.5f;
        [SerializeField] private float rainbowSpeed = 0.3f;
        [SerializeField] private float rainbowSpacing = 0.08f;
    
        [Flags]
        private enum Effect { None = 0, Wave = 1, Rainbow = 2 }

        private struct EffectRange
        {
            public int start, length;
            public Effect effect;
        }

        // 태그 중첩은 지원하지 않음. 여러 효과는 wave,rainbow로 지정.
        private static readonly Regex FxRegex = new Regex(
            @"<fx=(wave|rainbow|wave,rainbow|rainbow,wave)>(.*?)</fx>",
            RegexOptions.Singleline); // 텍스트를 나눌 규칙

        private readonly Dictionary<string, Effect> effects =
            new Dictionary<string, Effect>(); // 일단 뭔지는 모르겠는데 string 값을 키로 Effect 를 반환함
        private readonly List<EffectRange> ranges = new List<EffectRange>(); // 범위들과 효과를 저장

        private TMP_Text text;
        private TMP_MeshInfo[] originalMesh;

        private void Awake() => text = GetComponent<TMP_Text>();

        private void Start()
        {
            text.maxVisibleCharacters = 0;
        }
    
        private void OnEnable()
        {
            text.OnPreRenderText += CaptureAndApply;
            text.havePropertiesChanged = true;
        }

        private void OnDisable()
        {
            text.OnPreRenderText -= CaptureAndApply;
            originalMesh = null;
            ranges.Clear();
            // 이 컴포넌트만 꺼도 TMP가 원래 모양으로 다시 그리도록 요청.
            text.havePropertiesChanged = true;
            text.SetVerticesDirty();
        }

        public async UniTask Print(float duration, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            var saves = ServiceLocator.Get<SaveManager>();
            var settings = ServiceLocator.Get<EnvironmentSettingsManager>();
            string speed = settings ? settings.Data.textSpeed : null;
            if (saves && saves.CanLoad<EnvironmentSettingsManager.SettingsData>("EnvironmentSettings"))
            {
                var saved = saves.Load<EnvironmentSettingsManager.SettingsData>("EnvironmentSettings");
                if (saved.version == 1) speed = saved.textSpeed;
            }

            float interval = TextInterval(speed, duration);
            void ChangeSpeed(EnvironmentSettingsManager.SettingsData data) => interval = TextInterval(data.textSpeed, duration);
            if (settings) settings.SettingsChanged += ChangeSpeed;
            text.ForceMeshUpdate();
            int count = text.textInfo.characterCount;
            int visible = 0;
            float elapsed = 0f;
            text.maxVisibleCharacters = 0;
            
            try
            {
                while (visible < count)
                {
                    token.ThrowIfCancellationRequested();
                    if (interval <= 0f)
                    {
                        text.maxVisibleCharacters = count;
                        return;
                    }

                    elapsed += Time.deltaTime;
                    int next = (int)(elapsed / interval);
                    if (next > 0)
                    {
                        visible = Math.Min(visible + next, count);
                        text.maxVisibleCharacters = visible;
                        elapsed -= next * interval;
                    }
                    if (visible < count) await UniTask.Yield(cancellationToken: token);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                text.maxVisibleCharacters = text.textInfo.characterCount;
            }
            finally
            {
                if (settings) settings.SettingsChanged -= ChangeSpeed;
            }
        }

        private static float TextInterval(string speed, float fallback)
        {
            switch (speed?.Trim())
            {
                case "매우 느림": case "매우 느리게": return 0.1f;
                case "느림": case "느리게": return 0.07f;
                case "보통": return 0.04f;
                case "빠름": case "빠르게": return 0.02f;
                case "즉시": return 0f;
                default: return fallback;
            }
        }
        
        public void SetText(TextData data)
        {
            effects.Clear();
            ranges.Clear();
            originalMesh = null;

            text.maxVisibleCharacters = 0;
            
            // 커스텀 태그를 TMP가 이해하는 link 태그로 변환.
            string parsed = FxRegex.Replace(data.text ?? string.Empty, match => // null 이면 "" 넣고 아니면?
            {
                string id = "__dialogue_fx_" + effects.Count;
                string names = match.Groups[1].Value;
                Effect effect = Effect.None;

                if (names.Contains("wave")) effect |= Effect.Wave;
                if (names.Contains("rainbow")) effect |= Effect.Rainbow;

                effects.Add(id, effect);
                return "<link=\"" + id + "\">" + match.Groups[2].Value + "</link>";
            });

            text.richText = true;
            var saves = ServiceLocator.Get<SaveManager>();
            string playerName = saves && saves.CanLoad<ConstPlayerData>("ConstPlayerData")
                ? saves.Load<ConstPlayerData>("ConstPlayerData").Name : "플레이어";
            if (string.IsNullOrWhiteSpace(playerName)) playerName = "플레이어";
            parsed = parsed.Replace("<Player>", playerName);
            text.text = parsed;
            // 실제 재생성은 다음 TMP 갱신이나 호출자의 ForceMeshUpdate에서 수행.
        }

        // TMP가 메시를 새로 생성했을 때 호출됨.
        private void CaptureAndApply(TMP_TextInfo info)
        {
            originalMesh = info.CopyMeshInfoVertexData();
            ranges.Clear();

            for (int i = 0; i < info.linkCount; i++)
            {
                TMP_LinkInfo link = info.linkInfo[i];
                if (!effects.TryGetValue(link.GetLinkID(), out Effect effect))
                    continue;

                ranges.Add(new EffectRange
                {
                    start = link.linkTextfirstCharacterIndex,
                    length = link.linkTextLength,
                    effect = effect
                });
            }

            ApplyEffects(info);
            // 이 이벤트 뒤에 TMP가 직접 업로드하므로 여기서는 업로드하지 않음.
        }

        private void LateUpdate()
        {
            // 타이핑이나 레이아웃 변경이 있으면 먼저 TMP 데이터를 갱신.
            if (text.havePropertiesChanged)
                text.ForceMeshUpdate();

            if (originalMesh == null || ranges.Count == 0)
                return;

            ApplyEffects(text.textInfo);
            text.UpdateVertexData(
                TMP_VertexDataUpdateFlags.Vertices |
                TMP_VertexDataUpdateFlags.Colors32);
        }

        private void ApplyEffects(TMP_TextInfo info)
        {
            if (originalMesh == null) return;

            // 이전 프레임의 변형이 누적되지 않도록 원본으로 복원.
            for (int m = 0; m < info.meshInfo.Length; m++)
            {
                if (originalMesh[m].vertices == null) continue;

                Array.Copy(originalMesh[m].vertices,
                    info.meshInfo[m].vertices, originalMesh[m].vertices.Length);
                Array.Copy(originalMesh[m].colors32,
                    info.meshInfo[m].colors32, originalMesh[m].colors32.Length);
            }

            float time = Time.unscaledTime;

            foreach (EffectRange range in ranges)
            {
                int end = Mathf.Min(range.start + range.length, info.characterCount);
                for (int i = range.start; i < end; i++)
                {
                    TMP_CharacterInfo character = info.characterInfo[i];
                    // 공백, 줄바꿈, 아직 타이핑되지 않은 글자는 건너뜀.
                    if (!character.isVisible || i >= text.maxVisibleCharacters)
                        continue;

                    int m = character.materialReferenceIndex;
                    int v = character.vertexIndex;
                    int localIndex = i - range.start;
                    Vector3[] vertices = info.meshInfo[m].vertices;
                    Color32[] colors = info.meshInfo[m].colors32;

                    if ((range.effect & Effect.Wave) != 0)
                    {
                        float y = Mathf.Sin(time * waveSpeed +
                                            localIndex * waveSpacing) * waveAmplitude;
                        for (int j = 0; j < 4; j++)
                            vertices[v + j] += Vector3.up * y;
                    }

                    if ((range.effect & Effect.Rainbow) != 0)
                    {
                        float hue = Mathf.Repeat(time * rainbowSpeed +
                                                 localIndex * rainbowSpacing, 1f);
                        Color32 rainbow = Color.HSVToRGB(hue, 1f, 1f);

                        for (int j = 0; j < 4; j++)
                        {
                            // 기존 color/alpha 태그의 투명도는 유지.
                            rainbow.a = originalMesh[m].colors32[v + j].a;
                            colors[v + j] = rainbow;
                        }
                    }
                }
            }
        }
    }
}
