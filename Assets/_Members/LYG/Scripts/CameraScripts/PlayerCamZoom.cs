using _Members.LYG.Scripts.Agent.Player;
using _Members.LYW._01.Scripts.Boss;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Members.LYG.Scripts.CameraScripts
{
        public class PlayerCamZoom : MonoBehaviour
        {
                private const float DistanceThreshold = 0.02f;
                private const float TargetSearchInterval = 1f;

                [SerializeField] private Transform player;
                [SerializeField] private Transform boss;
                [SerializeField] private float nearDistance = 3f;
                [SerializeField] private float farDistance = 15f;
                [FormerlySerializedAs("minSize")]
                [Tooltip("플레이어와 보스가 가까울 때의 카메라 거리. 7이면 Follow Offset Z는 -7입니다.")]
                [SerializeField, Min(0.01f)] private float nearCameraDistance = 5f;
                [FormerlySerializedAs("maxSize")]
                [Tooltip("플레이어와 보스가 멀 때의 카메라 거리. 12이면 Follow Offset Z는 -12입니다.")]
                [SerializeField, Min(0.01f)] private float farCameraDistance = 9f;
                [SerializeField] private float zoomDuration = 0.25f;

                private CinemachineFollow _follow;
                private float _zoomVelocity;
                private float _nextTargetSearchTime;
                private int _lastUpdatedFrame = -1;
                private bool _findBossAutomatically;

                private void Awake()
                {
                        _follow = GetComponent<CinemachineFollow>();
                        _findBossAutomatically = boss == null;
                        if (!_follow)
                                Debug.LogError("PlayerCamZoom에는 Cinemachine Follow 컴포넌트가 필요합니다.", this);
                }

                private void Start()
                {
                        ResolveTargets();
                }

                public void ScreenZoom()
                {
                        if (!isActiveAndEnabled || !_follow || !_follow.enabled)
                        {
                                ResetSmoothing();
                                return;
                        }

                        ResolveTargets();
                        if (!player || !boss || !player.gameObject.activeInHierarchy || !boss.gameObject.activeInHierarchy
                            || Time.deltaTime <= 0f)
                        {
                                ResetSmoothing();
                                return;
                        }

                        // 외부 LateUpdate에서 한 프레임에 여러 번 호출되어도 한 번만 보간합니다.
                        if (_lastUpdatedFrame == Time.frameCount)
                                return;
                        if (_lastUpdatedFrame != Time.frameCount - 1)
                                _zoomVelocity = 0f;
                        _lastUpdatedFrame = Time.frameCount;

                        float near = Mathf.Max(0f, nearDistance);
                        float far = Mathf.Max(near + 0.01f, farDistance);
                        float ratio = Mathf.InverseLerp(near, far, Vector2.Distance(player.position, boss.position));
                        float minimum = Mathf.Max(0.01f, nearCameraDistance);
                        float targetZ = -Mathf.Lerp(minimum, Mathf.Max(minimum, farCameraDistance), ratio);
                        Vector3 offset = _follow.FollowOffset;

                        if (zoomDuration <= 0f || Mathf.Abs(targetZ - offset.z) < DistanceThreshold)
                        {
                                offset.z = targetZ;
                                _zoomVelocity = 0f;
                        }
                        else
                        {
                                offset.z = Mathf.SmoothDamp(offset.z, targetZ, ref _zoomVelocity,
                                        zoomDuration, Mathf.Infinity, Time.deltaTime);
                        }

                        // Cinemachine이 위치를 덮어쓰므로 Transform 대신 Follow의 Z만 변경합니다.
                        _follow.FollowOffset = offset;
                }

                private void ResolveTargets()
                {
                        if (!player && PlayerManager.Player != null)
                                player = PlayerManager.Player.transform;
                        if (boss || !_findBossAutomatically || Time.unscaledTime < _nextTargetSearchTime)
                                return;

                        _nextTargetSearchTime = Time.unscaledTime + TargetSearchInterval;
                        foreach (var candidate in FindObjectsByType<BossController>(FindObjectsSortMode.None))
                        {
                                if (!candidate.isActiveAndEnabled)
                                        continue;
                                boss = candidate.transform;
                                break;
                        }
                }

                public void SetBoss(Transform newBoss)
                {
                        boss = newBoss;
                        _findBossAutomatically = false;
                        ResetSmoothing();
                }

                private void OnDisable()
                {
                        ResetSmoothing();
                }

                private void ResetSmoothing()
                {
                        _zoomVelocity = 0f;
                        _lastUpdatedFrame = -1;
                }
        }
}
