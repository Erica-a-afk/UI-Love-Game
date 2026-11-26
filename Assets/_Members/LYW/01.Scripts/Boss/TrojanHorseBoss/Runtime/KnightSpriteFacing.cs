using _Members.LYW._01.Scripts;
using _Members.LYW._01.Scripts.AgentParts;
using _Members.LYW._01.Scripts.Boss.TrojanHorseBoss;
using UnityEngine;

namespace _Members.LYW.KnightSpriteAnimations
{
    // 좌우를 각각 캡처했으므로 현재 방향에 맞는 SpriteRenderer만 보여 준다.
    public class KnightSpriteFacing : MonoBehaviour
    {
        public TrojanHorseBossController knight;
        [SerializeField] private AgentRenderer ar;
        public SpriteRenderer right;
        public SpriteRenderer left;

        private void LateUpdate()
        {
            if (ar.anim.GetCurrentAnimatorStateInfo(0).IsName("Turn180"))
                return;
            
            right.enabled = knight.Facing == 1;
            left.enabled = knight.Facing == -1;
            
            ar.SetSpriteRenderer(knight.Facing == 1 ? right : left);
        }
    }
}
