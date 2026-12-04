using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Player.FSM;
using _Members.LYG.Scripts.Agent.Player.Module;
using DevLib.FsmSystem.Runtime;
using DevLib.ModuleSystem;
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
                        Jump.SetCanJump(!GroundChecker.CheckGround());
                        Jump.TryResetJumpCount(GroundChecker.CheckGround());
                }
                
                private void OnDestroy()
                {
                        Input.SetDisable();
                }

                public void ApplyDamage(DamageData damageData)
                {
                        if (!Health.CanDamage(damageData)) return;
                        if (!Mathf.Approximately(PlayerManager.GetStat(StatType.Shield), 0f))
                        {
                                PlayerManager.RemoveBuff("Main Q");
                                return;
                        }

                        ChangeState(PlayerState.HIT);
                        Effecter.Attacker = damageData.Attacker;
                        Effecter.Execute(PlayerEffectType.Hit);
                        Debug.Log(damageData.Attacker.name);
                        Health.GetDamage(damageData);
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

                        Input.SetEnable();
                }

                protected override void AfterInitializeModules()
                {
                        base.AfterInitializeModules();

                        Mover.SetCanMove(true);
                        Dash.SetCanDash(true);


                        Skill.ResetSkill();

                        StateMachine ??= new StateMachine(gameObject, StateList.states);

                        Input.StartOnQSkillHandled -= Skill.UseQSkill;
                        Input.StartOnESkillHandled -= Skill.UseESkill;
                        Input.OnRotateHandled -= Skill.ChangeSkill;
                        Health.OnHealthZero -= Dead;

                        Input.StartOnQSkillHandled += Skill.UseQSkill;
                        Input.StartOnESkillHandled += Skill.UseESkill;
                        Input.OnRotateHandled += Skill.ChangeSkill;
                        Health.OnHealthZero += Dead;
                }

                private void Dead()
                {
                       ChangeState(PlayerState.DEAD);
                }

                public void ChangeState(PlayerState newState)
                {
                        StateMachine?.ChangeState((int)newState);
                }

                public void Stop()
                {
                        throw new System.NotImplementedException();
                }

                public void Play()
                {
                        throw new System.NotImplementedException();
                }
        }
}