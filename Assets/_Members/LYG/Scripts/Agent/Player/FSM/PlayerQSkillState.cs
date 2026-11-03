using System;
using DevLib.FsmSystem.Runtime;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerQSkillState : AbstractPlayerState
        {
                private bool _isEnd;
                
                public PlayerQSkillState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        _isEnd = false;
                        Player.Input.EndOnQSkillHandled += IsEnd;
                        Player.Skill.CurrentSkillSet.QSkill.SkillEndHandled += IsEnd;
                }

                protected override bool OnUpdate()
                {
                        if (_isEnd && Player.Input.MoveDir.x >= MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.MOVE);
                                return false;
                        }
                        else if (_isEnd && Player.Input.MoveDir.x < MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.IDLE);
                                return false;
                        }
                        
                        return true;
                }

                private void IsEnd()
                {
                        _isEnd = true;
                }

                public override void Exit()
                {
                        base.Exit();
                        Player.Input.EndOnQSkillHandled -= IsEnd;
                        Player.Skill.CurrentSkillSet.QSkill.SkillEndHandled -= IsEnd;
                }
        }
}