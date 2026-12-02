using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LYW.ScreenSlashFX
{
    public class ScreenSlashEffect : MonoBehaviour
    {
        public RawImage overlay;
        public float angle = -12;
        public Vector2 cutPosition = new Vector2(0.5f, 0.5f);
        [Min(0.01f)] public float lineTime = 0.025f;
        [Min(0)] public float lineHoldTime = 0.24f;
        [Min(0)] public float hitStopTime = 0.065f;
        [Min(0.01f), InspectorName("Slide Time")] public float fallTime = 1.25f;
        public float slide = 0.26f;
        public event System.Action OnImpact;
        public bool IsPlaying { get; private set; }
        public float Duration => lineTime + lineHoldTime + hitStopTime + fallTime;

        private Material material;
        private RenderTexture snapshot;
        private Coroutine capture;
        private float elapsed;
        private bool impactSent;

        private void Awake()
        {
            material = new Material(overlay.material);
            overlay.material = material;
            overlay.raycastTarget = false;
            overlay.enabled = false;
        }

        public void PlaySlash()
        {
            Stop();
            if (isActiveAndEnabled) capture = StartCoroutine(Capture());
        }

        private IEnumerator Capture()
        {
            // Capture after the cameras and UI finish, with our old fragments hidden.
            while (!UnityEngine.Rendering.SplashScreen.isFinished) yield return null;
            yield return new WaitForEndOfFrame();
            snapshot = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
            ScreenCapture.CaptureScreenshotIntoRenderTexture(snapshot);
            capture = null;
            if (!snapshot) yield break;
            overlay.texture = snapshot;
            elapsed = 0;
            impactSent = false;
            IsPlaying = true;
            Draw();
            overlay.enabled = true;
        }

        private void Update()
        {
            if (!IsPlaying) return;
            elapsed += Time.unscaledDeltaTime;
            if (elapsed >= Duration) Stop();
            else
            {
                Draw();
                if (!impactSent && elapsed >= lineTime + lineHoldTime)
                {
                    impactSent = true;
                    OnImpact?.Invoke();
                }
            }
        }

        private void Draw()
        {
            material.SetFloat("_Elapsed", elapsed);
            material.SetFloat("_LineTime", lineTime);
            material.SetFloat("_FallTime", fallTime);
            material.SetFloat("_HoldTime", lineHoldTime);
            material.SetFloat("_HitStop", hitStopTime);
            material.SetFloat("_Aspect", (float)Screen.width / Mathf.Max(Screen.height, 1));
            material.SetFloat("_Angle", angle);
            material.SetVector("_Pivot", new Vector4(cutPosition.x, cutPosition.y, 0, 0));
            material.SetFloat("_Slide", slide);
        }

        public void Stop()
        {
            if (capture != null) { StopCoroutine(capture); capture = null; }
            IsPlaying = false;
            if (overlay) { overlay.enabled = false; overlay.texture = null; }
            if (snapshot) { snapshot.Release(); Destroy(snapshot); snapshot = null; }
        }

        private void OnDisable() => Stop();
        private void OnDestroy()
        {
            Stop();
            if (material) Destroy(material);
        }
    }
}
