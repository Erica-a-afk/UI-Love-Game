using UnityEngine;
using UnityEngine.UI;

namespace _Members.LYW.Ending
{
    [ExecuteAlways]
    public class EndingWaterReflection : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera, reflectionCamera;
        [SerializeField] private SpriteRenderer water;
        [SerializeField] private RectMask2D uiMask;

        private MaterialPropertyBlock properties;

        private void OnEnable() => LateUpdate();

        private void LateUpdate()
        {
            if (!viewCamera || !reflectionCamera || !water) return;

            float surface = water.bounds.max.y;
            var view = viewCamera.transform.position;
            var position = new Vector3(view.x, 2f * surface - view.y, -view.z);
            var rotation = Quaternion.Euler(180f, 0f, 0f);
            if (reflectionCamera.transform.position != position || reflectionCamera.transform.rotation != rotation)
                reflectionCamera.transform.SetPositionAndRotation(position, rotation);
            reflectionCamera.orthographicSize = viewCamera.orthographicSize;
            reflectionCamera.aspect = viewCamera.aspect;

            properties ??= new MaterialPropertyBlock();
            water.GetPropertyBlock(properties);
            properties.SetVector("_ViewRect", new Vector4(view.x, view.y,
                2f * viewCamera.orthographicSize * viewCamera.aspect, 2f * viewCamera.orthographicSize));
            water.SetPropertyBlock(properties);

            if (uiMask && uiMask.enabled)
            {
                var rect = (RectTransform)uiMask.transform;
                var padding = uiMask.padding;
                padding.y = Mathf.Max(0f, (surface - rect.position.y) / rect.lossyScale.y - rect.rect.yMin);
                if (padding != uiMask.padding) uiMask.padding = padding;
            }
        }
    }
}
