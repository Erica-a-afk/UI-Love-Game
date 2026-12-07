using DevLib.ServiceLocator;
using DevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _Members.LYW._01.Scripts
{
    public class SoundManager : MonoBehaviour
    {
        [SerializeField] private SoundClipSO sceneBgm;

        private void Awake()
        {
            ServiceLocator.Register(this);
        }

        private void Start()
        {
            if (!sceneBgm) return;
            var audio = ServiceLocator.Get<IAudioService>();
            if (audio == null)
            {
                Debug.LogError($"{gameObject.scene.name}: BGM을 재생할 AudioService가 없습니다.", this);
                return;
            }
            audio.PlayBgm(sceneBgm);
        }

        private void OnDestroy()
        {
            if (ServiceLocator.Get<SoundManager>() == this)
                ServiceLocator.Unregister<SoundManager>();
        }
    }
}
