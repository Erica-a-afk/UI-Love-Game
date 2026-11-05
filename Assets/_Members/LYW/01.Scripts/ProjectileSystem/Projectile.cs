using _Members.LYW._01.Scripts.AgentParts;
using _Members.LYW._01.Scripts.Boss;
using _Members.LYW._01.Scripts.SO;
using DevLib.ModuleSystem;

namespace _Members.LYW._01.Scripts.ProjectileSystem
{
    public abstract class Projectile : ModuleOwner
    {
        protected AgentCombat agentCombat;
        protected ProjectileDataSO projectileData;
        protected ActionType _actionType = ActionType.Default;
        
        public virtual void Init(ProjectileDataSO projectileD, ActionType actionT)
        {
            projectileData = projectileD;
            _actionType = actionT;
            
            GetModule<AgentMovement>().MoveToX(projectileData.speed, projectileData.moveDir);
            
            agentCombat = GetModule<AgentCombat>();
        }

        protected virtual void Update()
        {
            agentCombat.Attack(_actionType);
        }
    }
}