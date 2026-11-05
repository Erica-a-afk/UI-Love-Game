using System.Collections.Generic;
using _Members.LYW._01.Scripts.Boss;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYW._01.Scripts.AgentParts
{
    public class AgentCombat : MonoModule
    {
        [SerializeField] private List<ActionType> attackType = new List<ActionType>();
        [SerializeField] private List<AttackRangeMarker> attackRangeMarkers = new List<AttackRangeMarker>();

        private AgentRenderer agentRenderer;

        private void Start()
        {
            if (attackType.Count == 0 || attackRangeMarkers.Count == 0) Debug.LogError("attackType또는 attackRangeMarkers 가 비어 있습니다.");
            
            agentRenderer = Owner.GetModule<AgentRenderer>();
            
            agentRenderer.OnDamageCast += Attack;
        }

        private AttackRangeMarker GetAttackType(ActionType actionT)
        {
            for (int i = 0; i < attackType.Count; i++)
            {
                if (attackType[i] == actionT)
                {
                    return attackRangeMarkers[i];
                }
            }
            return null;
        }
        
        public Collider2D Attack(ActionType actionT)
        {
            var item = GetAttackType(actionT);
            var attack = item.Attack();
            return attack;
        }
    }
}