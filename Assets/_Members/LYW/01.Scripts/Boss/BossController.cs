using System;
using DevLib.ModuleSystem;
using DevLib.ServiceLocator;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

namespace _Members.LYW._01.Scripts.Boss
{
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public abstract class BossController : ModuleOwner
    {
        //화면 흔들림, 파티클, 사운드, 움직임
        [Header("Effects")]
        private CinemachineImpulseSource cineImpulse;
        private ParticleManager particleManager;
        private SoundManager soundManager;
        
        protected override void Awake()
        {
            base.Awake();
        }

        private void Start()
        {
            //Get To use ServiceLocator
            particleManager = ServiceLocator.Get<ParticleManager>();
            soundManager = ServiceLocator.Get<SoundManager>();
            
            //Get To use GetComponent
            cineImpulse = GetComponent<CinemachineImpulseSource>();
            
            if (cineImpulse == null) Debug.LogError(this.GetType().Name + " 의 CinemachineImpulseSource가 null 입니다.");
            if (particleManager == null) Debug.LogError(this.GetType().Name + " 의 ParticleManager가 null 입니다.");
            if (soundManager == null) Debug.LogError(this.GetType().Name + " 의 SoundManager가 null 입니다.");
        }
    }
}
