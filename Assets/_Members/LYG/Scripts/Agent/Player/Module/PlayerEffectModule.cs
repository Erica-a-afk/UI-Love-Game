using System;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Module;
using _Members.LYG.Scripts.Agent.Player.EffectActions;
using _Members.LYG.Scripts.Agent.Player.SkillActions;
using _Members.LYG.Scripts.CameraScripts;
using DevLib.ModuleSystem;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        public class PlayerEffectModule : AbstractEffectModule
        {
                [SerializeField] private Volume globalVolume;
                [SerializeField] private PlayerCamZoom playerCamZoom;

                [HideInInspector] public ChromaticAberration chromaticAberration;

                public IRenderer Renderer { get; private set; }
                public PlayerHealthModule Health { get; private set; }
                public CinemachineImpulseSource CameraMove { get; private set; }
                public Material OriginMaterial { get; private set; }
                public Material CurMaterial { get; set; }
                
                public bool StopScreenZoom { get; set; }

                public bool IsInvincible => Health?.IsInvincible ?? false;

                public GameObject Attacker { get; set; }
                public Camera MainCam
                {
                        get
                        {
                                if (_mainCam == null)
                                {
                                        _mainCam = Camera.main;
                                }

                                return _mainCam;
                        }
                }
                private Camera _mainCam;
                private AgentStatModule _stats;

                public float CamSize { get; private set; }

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);
                        Renderer = owner.GetModule<IRenderer>();
                        CameraMove = GetComponent<CinemachineImpulseSource>();
                        Health = owner.GetModule<PlayerHealthModule>();
                        _stats = owner.GetModule<AgentStatModule>();

                        OriginMaterial = Renderer.SRenderer.material;
                        if (globalVolume == null) globalVolume = FindAnyObjectByType<Volume>();
                        globalVolume.profile.TryGet(out chromaticAberration);

                        _mainCam = Camera.main;
                        CamSize = MainCam.orthographicSize;

                        if(playerCamZoom == null) playerCamZoom = FindAnyObjectByType<PlayerCamZoom>();
                }

                protected override void Update()
                {
                        base.Update();
                        if (Renderer.SRenderer.material != CurMaterial && CurMaterial is not null)
                                Renderer.SRenderer.material = CurMaterial;
                }

                private void LateUpdate()
                {
                        if (!StopScreenZoom)
                                playerCamZoom?.ScreenZoom();
                }
        }
}
