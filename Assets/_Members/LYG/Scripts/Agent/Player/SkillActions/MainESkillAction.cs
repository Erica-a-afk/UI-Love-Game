using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Main E", menuName = "Eric/Skill/Main E", order = 6)]
        public class MainESkillAction : SkillActionSO
        {
                [SerializeField] private GameObject _bulletPrefab;

                public override bool CanExecute()
                {
                        return _bulletPrefab != null&& !IsCooldown;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        Debug.Log("Main E skill used");
                        
                        Vector3 mousePos = Mouse.current.position.value;
                        mousePos.z = 0f - Camera.main.transform.position.z;
                        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

                        Vector3 dir = worldPos - owner.transform.position;

                        float degree = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                        Quaternion rotation = Quaternion.Euler(0f, 0f, degree);

                        Instantiate(_bulletPrefab, owner.transform.position, rotation);

                        Debug.Log("Main E skill used safely");
                }

                public override void StopImmediately()
                {
                        IsUsing = false;
                }
        }
}