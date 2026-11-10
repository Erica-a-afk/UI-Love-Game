using System;
using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Player.FSM;
using DevLib.FsmSystem.Runtime;
using DevLib.ModuleSystem;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerController: ModuleOwner, IDamageable
        {
                [field:SerializeField] public PlayerInputSO Input { get; private set; }
                [field:SerializeField] public StateListSO StateList { get; private set; }
                public StateMachine StateMachine { get; private set; }
                
                public IMover Mover { get; private set; } 
                public IDash Dash { get; private set; }
                public IJump Jump { get; private set; }
                public IGroundChecker GroundChecker { get; private set; }
                public IRenderer Renderer { get; private set; }
                public PlayerSkillModule Skill { get; private set; }
                public PlayerAttackModule Attack { get; private set; }
                public PlayerHealthModule Health { get; private set; }
                public PlayerEffectModule Effecter { get; private set; }
                

                protected override void InitializeModules()
                {
                        base.InitializeModules();
                        
                        Mover = GetModule<IMover>();
                        Dash = GetModule<IDash>();
                        Jump = GetModule<IJump>();
                        GroundChecker = GetModule<IGroundChecker>();
                        Renderer = GetModule<IRenderer>();
                        Skill = GetModule<PlayerSkillModule>();
                        Attack = GetModule<PlayerAttackModule>();
                        Health = GetModule<PlayerHealthModule>();
                        Effecter = GetModule<PlayerEffectModule>();
                        
                        Input.SetEnable();
                }

                protected override void AfterInitializeModules()
                {
                        base.AfterInitializeModules();

                        Mover.SetCanMove(true);
                        Dash.SetCanDash(true);

                        
                        Skill.ResetSkill();

                        if (StateMachine == null)
                                StateMachine = new StateMachine(gameObject, StateList.states);

                        Input.StartOnQSkillHandled -= Skill.UseQSkill;
                        Input.StartOnESkillHandled -= Skill.UseESkill;
                        Input.OnRotateHandled -= Skill.ChangeSkill;
                        
                        Input.StartOnQSkillHandled += Skill.UseQSkill;
                        Input.StartOnESkillHandled += Skill.UseESkill;
                        Input.OnRotateHandled += Skill.ChangeSkill;
                }

                private void Start()
                {
                        ChangeState(PlayerState.IDLE);
                }

                private void Update()
                {
                        Renderer.SetParam("MoveX", Input.LastMoveDir.x);
                        StateMachine?.UpdateMachine();
                        Debug.Log(StateMachine?.CurrentState);
                        
                }

                public void ChangeState(PlayerState newState) => StateMachine?.ChangeState((int)newState);

                private void FixedUpdate()
                {
                        Mover.Move();
                        Jump.TryResetJumpCount(GroundChecker.CheckGround());
                        Jump.SetCanJump(!GroundChecker.CheckGround());
                }

                private void OnDestroy()
                {
                        Input.SetDisable();
                }

                public void ApplyDamage(DamageData damageData)
                {
                        if (Health.IsInvincible) return;
                        ChangeState(PlayerState.HIT);
                        Effecter.Attacker = damageData.Attacker;
                        Effecter.Execute(0);
                        Debug.Log(damageData.Attacker.name);
                        Health.GetDamage(damageData.Damage);
                }
        }
}