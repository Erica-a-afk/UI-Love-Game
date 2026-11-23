using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Scene Q", menuName = "Eric/Skill/Scene Q", order = 5)]
        public class SceneQSkillAction : SkillActionSO
        {
                [SerializeField] private GameObject _bulletPrefab;

                public override bool CanExecute()
                {
                        return _bulletPrefab != null;
                }

                public override void Execute(GameObject owner)
                {
                        Debug.Log("Scene Q skill used");

                        Vector2 mousePos = Mouse.current.position.ReadValue();
                        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

                        Vector2 dir = worldPos - (Vector2)owner.transform.position;

                        float degree = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                        Quaternion rotation = Quaternion.Euler(0f, 0f, degree);

                        Instantiate(_bulletPrefab, owner.transform.position, rotation);

                        Debug.Log("Scene Q skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;
                }
        }
}