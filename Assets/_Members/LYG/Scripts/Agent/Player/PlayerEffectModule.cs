using System;
using _Members.All._Interface;
using DevLib.ModuleSystem;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerEffectModule : AbstractEffectModule
        {
                [Header("Volume")]
                [SerializeField] private Volume globalVolume;
                
                [HideInInspector]public ChromaticAberration chromaticAberration;
                
                public IRenderer Renderer { get; private set; }
                public PlayerHealthModule Health { get; private set; }
                public CinemachineImpulseSource CameraMove { get; private set; }
                public Material OriginMaterial { get; private  set; }
                public Material CurMaterial { get; set; }
                
                public bool IsInvincible => Health?.IsInvincible ?? false;
                
                public GameObject Attacker { get; set; }
                
                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        Renderer = owner.GetModule<IRenderer>();
                        CameraMove = GetComponent<CinemachineImpulseSource>();
                        Health = owner.GetModule<PlayerHealthModule>();

                        OriginMaterial = Renderer.SRenderer.material;
                        globalVolume.profile.TryGet(out chromaticAberration);
                }

                protected override void Update()
                {
                        base.Update();
                        
                        if (Renderer.SRenderer.material != CurMaterial && CurMaterial is not null)
                                Renderer.SRenderer.material = CurMaterial;

                }
        }
}