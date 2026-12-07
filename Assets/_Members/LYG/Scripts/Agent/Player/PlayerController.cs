using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Player.FSM;
using _Members.LYG.Scripts.Agent.Player.Module;
using DevLib.FsmSystem.Runtime;
using DevLib.ModuleSystem;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerController : ModuleOwner, IDamageable
        {
                [field: SerializeField] public PlayerInputSO Input { get; private set; }
                [field: SerializeField] public StateListSO StateList { get; private set; }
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
                public PlayerInteractModule Interact { get; private set; }
                public PlayerSeeingModule Seeing { get; private set; }

                private void Start()
                {
                        ChangeState(PlayerState.IDLE);
                }

                private void Update()
                {
                        if (Mover.CanMove)
                        {
                                Renderer.SetParam("MoveX", Input.LastMoveDir.x);
                                Renderer.SetDir(Input.LastMoveDir.x);
                        }
                        StateMachine?.UpdateMachine();
                        
                        Mover.SetDirection(Input.MoveDir);
                        
                        Debug.Log($"Current State: {StateMachine?.CurrentState}");
                        
                        if (!Mathf.Approximately(PlayerManager.GetStat(StatType.Shield), 0f))
                                Debug.Log("ShieldShield");
                }

                private void FixedUpdate()
                {
                        Mover.Move();
                        bool groundCheck = GroundChecker.CheckGround();
                        Jump.IsGround = groundCheck;
                        Jump.SetCanJump(!groundCheck);
                        Jump.TryResetJumpCount(groundCheck);
                }
                
                private void OnDestroy()
                {
                        Effecter.Execute(PlayerEffectType.Start);
                        Input.SetDisable();
                }

                public void ApplyDamage(DamageData damageData)
                {
                        if (Health.IsDead)
                                return;
                        if (!Health.CanDamage(damageData)) return;
                        if (!Mathf.Approximately(PlayerManager.GetStat(StatType.Shield), 0f))
                        {
                                PlayerManager.RemoveBuff("Main Q");
                                return;
                        }

                        Health.GetDamage(damageData);
                        Effecter.Attacker = damageData.Attacker;
                        ChangeState(Health.IsDead ? PlayerState.DEAD : PlayerState.HIT);
                        Debug.Log(damageData.Attacker.name);
                }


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
                        Interact = GetModule<PlayerInteractModule>();
                        Seeing = GetModule<PlayerSeeingModule>();

                        Input.SetEnable();
                }

                protected override void AfterInitializeModules()
                {
                        base.AfterInitializeModules();
                        
                        Effecter.Execute(PlayerEffectType.Start);

                        Mover.SetCanMove(true);
                        Dash.SetCanDash(true);

                        Skill.ResetSkill();

                        StateMachine ??= new StateMachine(gameObject, StateList.states);

                        Input.StartOnQSkillHandled -= Skill.UseQSkill;
                        Input.StartOnESkillHandled -= Skill.UseESkill;
                        Input.OnRotateHandled -= Skill.ChangeSkill;
                        Input.OnInteractHandled -= Interact.Interact;

                        Input.StartOnQSkillHandled += Skill.UseQSkill;
                        Input.StartOnESkillHandled += Skill.UseESkill;
                        Input.OnRotateHandled += Skill.ChangeSkill;
                        Input.OnInteractHandled += Interact.Interact;

                        Jump.SetCanJump(true);
                }

                public void ChangeState(PlayerState newState)
                {
                        StateMachine?.ChangeState((int)newState);
                }

                public void StopInput()
                {
                        Input.Stop();
                }

                public void PlayInput()
                {
                        if (Health == null || Health.IsDead) return;
                        Input.Play();
                }
        }
}