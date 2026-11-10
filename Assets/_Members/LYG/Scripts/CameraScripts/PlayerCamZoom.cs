using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.LYG.Scripts.CameraScripts
{
        public class PlayerCamZoom : MonoBehaviour
        {
                [SerializeField] private Transform player;
                [SerializeField] private Transform boss;

                [SerializeField] private float nearDistance = 3f;
                [SerializeField] private float farDistance = 15f;
                [SerializeField] private float minSize = 5f;
                [SerializeField] private float maxSize = 9f;
                [SerializeField] private float zoomDuration = 0.25f;

                private const float SizeThreshold = 0.02f;

                private CinemachineCamera _zoomCamera;
                private Tweener _zoomTween;
                private float _lastTargetSize;

                private void Awake()
                {
                        _zoomCamera = GetComponent<CinemachineCamera>();
                }

                private void LateUpdate()
                {
                        if (!player || !boss)
                                return;

                        float distance = Vector2.Distance(player.position, boss.position);
                        float distanceRatio = Mathf.InverseLerp(nearDistance, farDistance, distance);
                        float targetSize = Mathf.Lerp(minSize, maxSize, distanceRatio);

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

                                _zoomTween.ChangeEndValue(targetSize, snapStartValue: true);
                        }

                        _zoomTween.Play();

                        _lastTargetSize = targetSize;
                }

                public void SetBoss(Transform newBoss)
                {
                        boss = newBoss;
                        ClearZoomTween();
                }

                private void OnDisable()
                {
                        ClearZoomTween();
                }

                private void ClearZoomTween()
                {
                        _zoomTween?.Kill();
                        _zoomTween = null;
                }
        }
}
