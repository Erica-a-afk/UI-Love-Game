using System;
using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Player.FSM;
using DevLib.FsmSystem.Runtime;
using DevLib.ModuleSystem;
using UnityEngine;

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

                private bool _isInvincible;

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
                        
                        Input.SetEnable();

                        Mover.SetCanMove(true);
                        Dash.SetCanDash(true);
                }

                protected override void AfterInitializeModules()
                {
                        base.AfterInitializeModules();
                        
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

                public void SetInvincible(bool value)
                {
                        _isInvincible = value;
                }

                private void Start()
                {
                        ChangeState(PlayerState.IDLE);
                }

                private void Update()
                {
                        StateMachine?.UpdateMachine();
                        Debug.Log(StateMachine?.CurrentState);

                        if (!Mathf.Approximately(Mover.Rigidbody.linearVelocityX, 0))
                                Renderer.SetParam("MoveX", Mover.Rigidbody.linearVelocityX);
                        if (!Mathf.Approximately(Mover.Rigidbody.linearVelocityY, 0))
                                Renderer.SetParam("MoveY", Mover.Rigidbody.linearVelocityY);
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
                        if (_isInvincible) return;
                        Debug.Log(damageData.Attacker.name);
                        Health.GetDamage(damageData.Damage);
                }
        }
}