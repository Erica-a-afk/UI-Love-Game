using System.Collections.Generic;
using DevLib.SoundSystem.Runtime;
using UnityEngine;

namespace DevLib.ServiceLocator
{
        public class AudioService : MonoBehaviour, IAudioService
        {
                [SerializeField] private GameObject soundPlayerPrefab;
                private readonly Dictionary<int, SoundPlayer> _playerDict = new();
                private SoundPlayer _bgmPlayer;

                private void Awake()
                {
                        ServiceLocator.Register<IAudioService>(this);
                        _bgmPlayer = Instantiate(soundPlayerPrefab, transform).GetComponent<SoundPlayer>();
                }

                private void OnDestroy()
                {
                        _playerDict.Clear();
                        if (ReferenceEquals(ServiceLocator.Get<IAudioService>(), this))
                                ServiceLocator.Unregister<IAudioService>();
                }

                public void PlaySfx(SoundClipSO clipData, int channel = 0)
                {
                        if (channel > 0) StopSfx(channel);
                        var player = Instantiate(soundPlayerPrefab, transform).GetComponent<SoundPlayer>();
                        player.OnSoundFinished += HandleSoundFinish;
                        if (channel > 0) _playerDict[channel] = player;
                        player.PlaySound(clipData);
                }

                private void HandleSoundFinish(SoundPlayer player) => SetDisableSoundPlayer(player);

                private void SetDisableSoundPlayer(SoundPlayer player)
                {
                        // 자연 종료·중단·교체 모두 같은 경로로 채널과 플레이어를 정리합니다.
                        int channel = 0;
                        foreach (var pair in _playerDict)
                        {
                                if (!ReferenceEquals(pair.Value, player)) continue;
                                channel = pair.Key;
                                break;
                        }
                        if (channel > 0) _playerDict.Remove(channel);
                        if (!player) return;
                        player.OnSoundFinished -= HandleSoundFinish;
                        player.ForceStopSound();
                        Destroy(player.gameObject);
                }

                public void StopSfx(int channel)
                {
                        if (_playerDict.TryGetValue(channel, out var player))
                                SetDisableSoundPlayer(player);
                }

                public void PlayBgm(SoundClipSO bgmSound)
                {
                        _bgmPlayer.ForceStopSound();
                        _bgmPlayer.PlaySound(bgmSound);
                }

                public void StopBgm() => _bgmPlayer.ForceStopSound();
        }
}
