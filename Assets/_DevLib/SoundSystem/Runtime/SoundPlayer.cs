using System;
using System.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

namespace DevLib.SoundSystem.Runtime
{
        [RequireComponent(typeof(AudioSource))]
        public class SoundPlayer : MonoBehaviour
        {
                [SerializeField] private AudioMixerGroup sfxGroup;
                [SerializeField] private AudioMixerGroup musicGroup;
                
                private AudioSource _audioSource;
                private CancellationTokenSource _playbackCancellation;
                
                public event Action<SoundPlayer> OnSoundFinished;

                private void Awake()
                {
                        _audioSource = GetComponent<AudioSource>();
                }

                public void PlaySound(SoundClipSO clipData)
                {
                        ForceStopSound();
                        if (clipData.audioType == AudioType.Sfx)
                        {
                                _audioSource.outputAudioMixerGroup = sfxGroup;
                        }
                        else if (clipData.audioType == AudioType.Music)
                        {
                                _audioSource.outputAudioMixerGroup = musicGroup;
                        }
                        
                        _audioSource.volume = clipData.volume;
                        _audioSource.pitch = clipData.pitch;

                        if (clipData.randomizePitch)
                        {
                                _audioSource.pitch += Random.Range(-clipData.pitch, clipData.pitch);
                        }
                        
                        _audioSource.clip = clipData.clip;
                        _audioSource.loop = clipData.isLoop;
                        
                        float startTime = clipData.startTime;
                        float endTime = clipData.endTime;
                        
                        _audioSource.timeSamples = Mathf.RoundToInt(startTime * clipData.clip.frequency);
                        _audioSource.Play();

                        if (!clipData.isLoop)
                        {
                                float duration = (endTime - startTime) / Mathf.Max(0.01f, Mathf.Abs(_audioSource.pitch));
                                _playbackCancellation = new CancellationTokenSource();
                        _ = DisableSoundTimer(Mathf.Max(0f, duration) + 0.2f, _playbackCancellation.Token);
                        }
                }

                private async Task DisableSoundTimer(float time, CancellationToken token)
                {
                        try
                        {
                                await Awaitable.WaitForSecondsAsync(time, token);
                                if (!this || !_audioSource) return;
                                _audioSource.Stop();
                                OnSoundFinished?.Invoke(this);
                        }
                        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
                }

                public void ForceStopSound()
                {
                        CancelPlaybackTimer();
                        if (_audioSource) _audioSource.Stop();
                }

                private void CancelPlaybackTimer()
                {
                        var cancellation = _playbackCancellation;
                        _playbackCancellation = null;
                        if (cancellation == null) return;
                        cancellation.Cancel();
                        cancellation.Dispose();
                }

                private void OnDisable() => ForceStopSound();
                private void OnDestroy() => CancelPlaybackTimer();
        }
}