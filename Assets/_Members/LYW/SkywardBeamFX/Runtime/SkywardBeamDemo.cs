using UnityEngine;
using UnityEngine.InputSystem;

namespace LYW.SkywardBeamFX
{
    public class SkywardBeamDemo : MonoBehaviour
    {
        public SkywardBeamEffect effect;
        public Camera demoCamera;
        public bool repeat = true;
        private float nextPlay;
        private Vector3 cameraPosition;
        private Color background;
        private float cameraSize;

        private void Start()
        {
            cameraPosition = demoCamera.transform.localPosition;
            background = demoCamera.backgroundColor;
            cameraSize = demoCamera.orthographicSize;
            nextPlay = Time.time + effect.Duration + 1.2f;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if ((keyboard != null && keyboard.spaceKey.wasPressedThisFrame) || (repeat && Time.time >= nextPlay))
                Replay();

            bool firing = effect.IsPlaying && effect.ShotAge >= 0;
            float impact = firing ? Mathf.Exp(-effect.ShotAge * 7) : 0;
            float shake = firing ? impact * 0.65f + 0.07f : 0;
            float t = effect.Age;
            Vector3 offset = new Vector3(Mathf.PerlinNoise(t * 23, 3) - 0.5f, Mathf.PerlinNoise(7, t * 27) - 0.5f, 0) * shake * 2;
            demoCamera.transform.localPosition = cameraPosition + offset + -effect.transform.up * (impact * 0.5f);
            demoCamera.orthographicSize = cameraSize + impact * 1.1f;
            Color dark = Color.Lerp(background, background * 0.3f, effect.Charge * 0.7f);
            Color flash = Color.Lerp(new Color(0.23f,0,0), new Color(0.6f,0,0),
                firing ? Mathf.Exp(-effect.ShotAge * 55) : 0);
            demoCamera.backgroundColor = Color.Lerp(dark, flash, impact * 0.8f);
        }

        public void Replay()
        {
            effect.Play();
            nextPlay = Time.time + effect.Duration + 1.2f;
        }

        private void OnDisable()
        {
            if (!demoCamera) return;
            demoCamera.transform.localPosition = cameraPosition;
            demoCamera.backgroundColor = background;
            demoCamera.orthographicSize = cameraSize;
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(18, 14, 500, 25), "SKYWARD BEAM  |  Space: replay");
            if (GUI.Button(new Rect(18, 44, 100, 30), "Replay")) Replay();
            repeat = GUI.Toggle(new Rect(132, 50, 120, 25), repeat, "Auto repeat");
        }
    }
}
