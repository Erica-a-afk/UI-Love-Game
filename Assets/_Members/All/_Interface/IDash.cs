using System;
using UnityEngine;

namespace _Members.All._Interface
{
        public interface IDash
        {
                float DashSpeed { get; }
                bool CanDash { get; }
                bool IsDashing { get; }
                float DashCooldown { get; }
                float DashDuration { get; }

                Action OnDashEnd { get; set; }
                
                void Dash(Vector2 dashDir);
                void SetCanDash(bool canDash);
        }
}