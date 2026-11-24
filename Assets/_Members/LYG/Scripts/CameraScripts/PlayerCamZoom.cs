using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.LYG.Scripts.CameraScripts
{
        public class PlayerCamZoom : MonoBehaviour
        {
                private const float SizeThreshold = 0.02f;
                [SerializeField] private Transform player;
                [SerializeField] private Transform boss;

                [SerializeField] private float nearDistance = 3f;
                [SerializeField] private float farDistance = 15f;
                [SerializeField] private float minSize = 5f;
                [SerializeField] private float maxSize = 9f;
                [SerializeField] private float zoomDuration = 0.25f;
                private float _lastTargetSize;

                private CinemachineCamera _zoomCamera;
                private Tweener _zoomTween;

                private void Awake()
                {
                        _zoomCamera = GetComponent<CinemachineCamera>();
                }

                private void LateUpdate()
                {
                        if (!player || !boss)
                                return;

                        var distance = Vector2.Distance(player.position, boss.position);
                        var distanceRatio = Mathf.InverseLerp(nearDistance, farDistance, distance);
                        var targetSize = Mathf.Lerp(minSize, maxSize, distanceRatio);

                        if (_zoomTween == null || !_zoomTween.IsActive())
                        {
                                _zoomTween = DOTween.To(
                                                () => _zoomCamera.Lens.OrthographicSize,
                                                size => _zoomCamera.Lens.OrthographicSize = size,
                                                targetSize,
                                                zoomDuration)
                                        .SetEase(Ease.OutQuad)
                                        .SetAutoKill(false)
                                        .SetRecyclable(false);
                        }
                        else
                        {
                                if (Mathf.Abs(targetSize - _lastTargetSize) < SizeThreshold)
                                        return;

                                _zoomTween.ChangeEndValue(targetSize, true);
                        }

                        _zoomTween.Play();

                        _lastTargetSize = targetSize;
                }

                private void OnDisable()
                {
                        ClearZoomTween();
                }

                public void SetBoss(Transform newBoss)
                {
                        boss = newBoss;
                        ClearZoomTween();
                }

                private void ClearZoomTween()
                {
                        _zoomTween?.Kill();
                        _zoomTween = null;
                }
        }
}