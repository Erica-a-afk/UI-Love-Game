using System.Collections.Generic;
using _Members.LYW._01.Scripts.Boss;
using _Members.LYW._01.Scripts.ProjectileSystem;
using _Members.LYW._01.Scripts.SO;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYW._01.Scripts.AgentParts
{
    public class AgentActionHandler : MonoModule
    {
        [SerializeField] private List<ActionType> actionType = new List<ActionType>();
        [SerializeField] private List<ActionDataSO> actionDatas = new List<ActionDataSO>();

        [Header("Target")]
        [SerializeField] private Transform target;
        
        private AgentRenderer agentRenderer;
        private AgentMovement agentMovement;

        private void Start()
        {
            agentRenderer = Owner.GetModule<AgentRenderer>();
            agentMovement = Owner.GetModule<AgentMovement>();
            
            if (actionType.Count == 0 || actionDatas.Count == 0) Debug.LogError("attackType또는 skillDatas 가 비어 있습니다.");
            if (agentRenderer == null) Debug.LogError("agentRenderer 가 null 입니다.");
            if (agentMovement == null) Debug.LogError("agentMovement 가 null 입니다.");
            if (target == null) Debug.LogError("AgentSkillCaster 의 target이 비어 있습니다.");
            
            agentRenderer.OnActionUse += Action;
        }
        
        private ActionDataSO GetSkillData(ActionType actionT)
        {
            for (int i = 0; i < actionType.Count; i++)
            {
                if (actionType[i] == actionT)
                {
                    return actionDatas[i];
                }
            }
            return null;
        }
        
        private void ProjectileFactory(List<ProjectileDataSO> projectileDatas, ActionType actionT)
        {
            foreach (var projectileData in projectileDatas)
            {
                var item = Instantiate(
                    projectileData.projectile, 
                    projectileData.position == Vector3.zero ? transform.position + projectileData.offset : projectileData.position + projectileData.offset, 
                    projectileData.rotation
                );

                projectileData.moveDir = Owner.GetModule<AgentMovement>().FacingDirection;
                
                var projectile = item.GetComponent<ProjectileSystem.Projectile>();
                projectile.Init(projectileData, actionT);
            }
        }

        private void MoveCommandHandler(MoveDataSO moveData)
        {
            if (moveData == null || agentMovement == null)
                return;

            Vector2 destination;

            switch (moveData.chaseType)
            {
                case ChaseType.None:
                    destination = agentMovement.transform.position;
                    break;

                case ChaseType.Target:
                    if (target == null)
                    {
                        Debug.LogWarning("이동 타깃이 지정되지 않았습니다.", this);
                        return;
                    }

                    destination = target.position;
                    break;

                case ChaseType.Position:
                    destination = moveData.dirVec;
                    break;

                default:
                    return;
            }

            var _offset = new Vector2(moveData.offset.x * agentMovement.FacingDirection.x, moveData.offset.y);

            destination += _offset;

            agentMovement.ExecuteMove(moveData, destination);
        }
        
        private void Action(ActionType actionT)
        {
            var skillData = GetSkillData(actionT);
            if (skillData == null)
            {
                Debug.LogError($"{actionT} : 스킬 없는 액션.");
                return;
            }
            ProjectileFactory(skillData.projectiles, actionT);
            
            if (skillData.moving == null)
            {
                Debug.LogError($"{actionT} : 동작 없는 액션.");
                return;
            }
            MoveCommandHandler(skillData.moving);

            switch (skillData.spriteEffectType)
            {
                case SpriteEffectType.None:
                    break;

                case SpriteEffectType.AfterImage:
                {
                    agentRenderer.afterImage = true;
                    break;
                }
            }
        }
    }
}