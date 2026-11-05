using System;
using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Player.FSM;
using DevLib.FsmSystem.Runtime;
using DevLib.ModuleSystem;
using Unity.Cinemachine;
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
                public CinemachineImpulseSource CameraMove { get; private set; }
                
                [Header("HitState")]
                [SerializeField] private Material hitMaterial;
                [SerializeField] private float invincibleTimeWhenTakeDamage;
                [SerializeField] private float kbForce;
                [SerializeField] private float cantMoveTimeAfterTakeDamage; 

                private bool _isInvincible;
                private bool InvincibleTimeLeft => _invincibleTime > 0f;
                private float _invincibleTime;

                private Material _originMaterial;
                private Material _myMaterial;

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
                        CameraMove = GetComponent<CinemachineImpulseSource>();
                        
                        Input.SetEnable();
                }

                protected override void AfterInitializeModules()
                {
                        base.AfterInitializeModules();

                        Mover.SetCanMove(true);
                        Dash.SetCanDash(true);

                        _originMaterial = Renderer.SRenderer.material;
                        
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
                        _invincibleTime = Mathf.Max(_invincibleTime - Time.deltaTime, 0f);

                        if (!Mathf.Approximately(Mover.Rigidbody.linearVelocityX, 0f))
                                Renderer.SetParam("MoveX", Mover.Rigidbody.linearVelocityX);
                        Renderer.SetParam("MoveY", Mover.Rigidbody.linearVelocityY);

                        Material material = InvincibleTimeLeft ? hitMaterial : _originMaterial;
                        if (Renderer.SRenderer.material != material)
                                Renderer.SRenderer.material = material;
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
                        if (_isInvincible || InvincibleTimeLeft) return;
                        CameraMove.Invoke("GenerateImpulse", 0f);
                        int dir = (damageData.Attacker.transform.position - transform.position).x >= 0.0001f ? 1 : -1;
                        Mover.AddForce(Vector2.right * dir, kbForce, cantMoveTimeAfterTakeDamage);
                        _invincibleTime = invincibleTimeWhenTakeDamage;
                        Debug.Log(damageData.Attacker.name);
                        
                        Health.GetDamage(damageData.Damage);
                }
        }
}