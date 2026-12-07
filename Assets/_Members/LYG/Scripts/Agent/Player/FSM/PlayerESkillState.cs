using DevLib.FsmSystem.Runtime;
using _Members.LYG.Scripts.Agent.Player.SkillActions;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.FSM
{
        public class PlayerESkillState : AbstractPlayerState
        {
                private bool _isEnd;
                private SkillActionSO _castingSkill;

                public PlayerESkillState(GameObject owner, StateSO stateData) : base(owner, stateData)
                {
                }

                public override void Enter()
                {
                        base.Enter();
                        _isEnd = false;
                        Player.Input.EndOnESkillHandled += IsEnd;
                        _castingSkill = Player.Skill.CurrentSkillSet.ESkill;
                        if (_castingSkill) _castingSkill.SkillEndHandled += IsEnd;
                }

                protected override bool OnUpdate()
                {
                        base.OnUpdate();

                        if (_isEnd && Player.Input.MoveDir.x >= MOVE_THRESHOLD)
                        {
                                Player.ChangeState(PlayerState.MOVE);
                                return false;
                        }

                        if (_isEnd && Player.Input.MoveDir.x < MOVE_THRESHOLD)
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
                        Player.Input.EndOnESkillHandled -= IsEnd;
                        if (_castingSkill) _castingSkill.SkillEndHandled -= IsEnd;
                        _castingSkill = null;
                }
        }
}