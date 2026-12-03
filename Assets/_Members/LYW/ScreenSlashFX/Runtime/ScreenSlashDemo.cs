using UnityEngine;
using UnityEngine.InputSystem;

namespace LYW.ScreenSlashFX
{
    public class ScreenSlashDemo : MonoBehaviour
    {
        public ScreenSlashEffect effect;
        public Transform runner, rotor;
        public bool autoPlay = true;
        private float age;
        private float nextPlay = 1;

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            Draw();
            if ((Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) || (autoPlay && age >= nextPlay))
            {
                effect.PlaySlash();
                nextPlay = age + 3.5f;
            }
        }

        private void Draw()
        {
            runner.localPosition = new Vector3(Mathf.Sin(age * 1.8f) * 5, Mathf.Sin(age * 3) * 0.3f - 1.9f, 0);
            rotor.localRotation = Quaternion.Euler(0, 0, age * 65);
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(18, 14, 600, 25), "SCREEN SLASH | Space: replay | Moving objects behind the cut remain live");
            if (GUI.Button(new Rect(18, 44, 100, 30), "Slash"))
            {
                effect.PlaySlash(); nextPlay = age + 3.5f;
            }
        }
    }
}
