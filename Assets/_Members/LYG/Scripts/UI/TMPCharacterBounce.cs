using TMPro;
using UnityEngine;

namespace _Members.LYG.Scripts.UI
{
        [DisallowMultipleComponent]
        [RequireComponent(typeof(TMP_Text))]
        public class TMPCharacterBounce : MonoBehaviour
        {
                [SerializeField, Min(0f)] private float height = 10f;
                [SerializeField, Min(0.02f)] private float characterDuration = 0.4f;
                [SerializeField, Min(0f)] private float characterDelay = 0.06f;
                [SerializeField] private bool loop = true;
                [SerializeField, Min(0f)] private float loopPause = 0.5f;
                [SerializeField] private bool useUnscaledTime = true;
                [SerializeField] private AnimationCurve bounceCurve = new AnimationCurve(
                        new Keyframe(0f, 0f, 0f, 5f), new Keyframe(0.3f, 1f, 0f, 0f),
                        new Keyframe(0.65f, 0f, -4f, 2f), new Keyframe(0.82f, 0.18f, 0f, 0f),
                        new Keyframe(1f, 0f, -1f, 0f));

                private TMP_Text _text;
                private TMP_MeshInfo[] _original;
                private string _lastText;
                private int _visibleCount;
                private float _elapsed;
                private bool _playing;

                private void OnEnable()
                {
                        _text = GetComponent<TMP_Text>();
                        _text.OnPreRenderText += CacheMesh;
                        Play();
                }

                private void OnDisable()
                {
                        if (!_text)
                                return;
                        _text.OnPreRenderText -= CacheMesh;
                        Stop();
                        _original = null;
                }

                public void Play()
                {
                        if (!_text || !isActiveAndEnabled)
                                return;
                        _elapsed = 0f;
                        _playing = true;
                        _text.ForceMeshUpdate();
                }

                public void Stop()
                {
                        _playing = false;
                        _elapsed = 0f;
                        if (_text && _text.isActiveAndEnabled)
                                _text.ForceMeshUpdate();
                }

                private void CacheMesh(TMP_TextInfo info)
                {
                        if (_lastText != _text.text)
                        {
                                _lastText = _text.text;
                                _elapsed = 0f;
                        }
                        _original = info.CopyMeshInfoVertexData();
                        _visibleCount = 0;
                        for (int i = 0; i < info.characterCount; i++)
                                if (info.characterInfo[i].isVisible)
                                        _visibleCount++;
                        ApplyBounce(info);
                }

                private void LateUpdate()
                {
                        if (!_playing)
                                return;
                        _elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
                        if (_text.havePropertiesChanged)
                                _text.ForceMeshUpdate();
                        if (_original == null || _visibleCount == 0)
                                return;
                        if (!loop && _elapsed >= SequenceDuration())
                        {
                                Stop();
                                return;
                        }
                        ApplyBounce(_text.textInfo);
                        _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
                }

                private float SequenceDuration()
                {
                        return Mathf.Max(0, _visibleCount - 1) * Mathf.Max(0f, characterDelay)
                                + Mathf.Max(0.02f, characterDuration);
                }

                private void ApplyBounce(TMP_TextInfo info)
                {
                        if (!_playing || _original == null)
                                return;
                        float time = loop ? _elapsed % (SequenceDuration() + Mathf.Max(0f, loopPause)) : _elapsed;
                        int order = 0;
                        for (int i = 0; i < info.characterCount; i++)
                        {
                                var character = info.characterInfo[i];
                                if (!character.isVisible)
                                        continue;
                                float t = (time - order++ * Mathf.Max(0f, characterDelay)) / Mathf.Max(0.02f, characterDuration);
                                float offset = t > 0f && t < 1f && bounceCurve != null ? bounceCurve.Evaluate(t) * height : 0f;
                                var original = _original[character.materialReferenceIndex].vertices;
                                var vertices = info.meshInfo[character.materialReferenceIndex].vertices;
                                // 항상 원본을 기준으로 계산하여 글자가 위로 누적 이동하지 않게 합니다.
                                for (int corner = 0; corner < 4; corner++)
                                {
                                        int vertex = character.vertexIndex + corner;
                                        vertices[vertex] = original[vertex] + Vector3.up * offset;
                                }
                        }
                }
        }
}
