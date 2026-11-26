using UnityEngine;

namespace _Members.LYW._01.Scripts.Boss.TrojanHorseBoss
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class TrojanHorseBossController : BossController
    {
        public int Facing { get; private set; } = 1;
        public void SetFacing(int facing) => this.Facing = facing;
        
    }
}