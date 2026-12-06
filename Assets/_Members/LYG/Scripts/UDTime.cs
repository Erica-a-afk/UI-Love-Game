using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Members.LYG.Scripts
{
        public static class UDTime
        {
                public static bool IsPaused { get; private set; }

                public static float Timer =>
                        IsPaused ? 0f : Time.unscaledDeltaTime;

                // Domain Reload를 꺼도 이전 실행의 일시정지 상태와 이벤트 구독을 초기화합니다.
                [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
                private static void Initialize()
                {
                        IsPaused = false;
                        SceneManager.sceneLoaded -= OnSceneLoaded;
                        SceneManager.sceneLoaded += OnSceneLoaded;
                }

                private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                {
                        // 추가 씬 로딩은 현재 메뉴의 일시정지를 유지합니다.
                        if (mode == LoadSceneMode.Single)
                                IsPaused = false;
                }
                public static void SetPause(bool isPaused)
                {
                        IsPaused = isPaused;
                }
        }
}