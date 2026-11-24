using UnityEngine;

namespace _Members.LYW._01.Scripts.UI
{
    public class RectTransformAnchor : MonoBehaviour
    {
        [SerializeField] private RectTransform original;

        private void LateUpdate()
        {
            if (original == null) return;

            transform.SetPositionAndRotation(
                original.position,
                original.rotation
            );
        }
    }
}
