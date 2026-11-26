using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.LYW.TrojanMotionPolish
{
    // 새 확인용 씬에서만 사용하는 플레이어 이동/카메라. 원래 플레이어 코드는 유지한다.
    public class TrojanMotionDemoTarget : MonoBehaviour
    {
        public Transform boss;
        public Camera previewCamera;
        public float speed = 5;
        private Rigidbody2D _body;
        private float _ground;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _ground = boss.position.y;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            float x = 0;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1;
            }
            _body.linearVelocityX = x * speed;
        }

        private void LateUpdate()
        {
            float center = (boss.position.x + transform.position.x) * 0.5f;
            Vector3 destination = new Vector3(center, _ground + 3.7f, -10);
            float blend = 1 - Mathf.Exp(-4 * Time.deltaTime);
            previewCamera.transform.position = Vector3.Lerp(previewCamera.transform.position, destination, blend);
            previewCamera.orthographicSize = Mathf.Max(5.8f, Mathf.Abs(boss.position.x-transform.position.x)/(2*previewCamera.aspect)+2);
        }
    }
}
