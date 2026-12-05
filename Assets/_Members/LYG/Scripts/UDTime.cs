using UnityEngine;

namespace _Members.LYG.Scripts
{
        public static class UDTime
        {
                public static bool IsPaused { get; private set; }

                public static float Timer =>
                        IsPaused ? 0f : Time.unscaledDeltaTime;

                public static void SetPause(bool isPaused)
                {
                        IsPaused = isPaused;
                }
        }
}