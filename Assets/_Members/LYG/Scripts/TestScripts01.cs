using System;
using DevLib.ServiceLocator;
using DevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts
{
        public class TestScripts01:MonoBehaviour
        {
                public SoundClipSO sound;
                private void Start()
                {
                        ServiceLocator.Get<IAudioService>().PlaySfx(sound);
                }
        }
}