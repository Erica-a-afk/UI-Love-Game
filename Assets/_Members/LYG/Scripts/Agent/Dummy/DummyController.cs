using System;
using _Members.All._GameModule;
using _Members.All._Interface;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Dummy
{
        public class DummyController : ModuleOwner, IDamageable
        {
                [SerializeField] private Transform targetTrm;

                private const string Idle = "Idle";
                private const string Hit = "Hit";
                private const string Breaking = "Breaking";
                
                private readonly int _idleHash = Animator.StringToHash(Idle);
                private readonly int _hitHash = Animator.StringToHash(Hit);
                private readonly int _breakingHash = Animator.StringToHash(Breaking);
                
                public IRenderer Renderer { get; private set; }

                protected override void InitializeModules()
                {
                        base.InitializeModules();

                        Renderer = GetModule<IRenderer>();
                }

                protected override void AfterInitializeModules()
                {
                        base.AfterInitializeModules();

                        Renderer.OnAnimationEndHandled -= OnAnimationEnd;
                        Renderer.OnAnimationEndHandled += OnAnimationEnd;
                }

                private void Update()
                {
                        if ((targetTrm.position - transform.position).x < -0.0001f)
                        {
                                transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y,
                                        transform.localScale.z);
                        }
                }

                private void OnDestroy()
                {
                        Renderer.OnAnimationEndHandled -= OnAnimationEnd;
                }

                public void ApplyDamage(DamageData damageData)
                {
                        Renderer.PlayAnimation(_hitHash, 0, 0f);
                }

                public void Break()
                {
                        Renderer.PlayAnimation(_breakingHash);
                }

                public void OnAnimationEnd()
                {
                        AnimatorStateInfo animSI = Renderer.Animator.GetCurrentAnimatorStateInfo(0);

                        if (animSI.IsName(Hit))
                        {
                                Renderer.PlayAnimation(_idleHash);
                        }
                        else if (animSI.IsName(Breaking))
                        {
                                
                        }
                }
        }
}