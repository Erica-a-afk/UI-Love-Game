using System.Collections.Generic;
using _Members.LYW._01.Scripts.AgentParts;
using UnityEngine;

namespace _Members.LYW._01.Scripts.SO
{
    [CreateAssetMenu(fileName = "ActionDataSO", menuName = "SO/ActionDataSO", order = 0)]
    public class ActionDataSO : ScriptableObject
    {
        public List<ProjectileDataSO> projectiles;
        public MoveDataSO moving;
        public SpriteEffectType spriteEffectType;
    }
}