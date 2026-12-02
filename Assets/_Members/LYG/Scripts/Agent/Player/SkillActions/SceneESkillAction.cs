using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Scene E", menuName = "Eric/Skill/Scene E", order = 6)]
        public class SceneESkillAction : SkillActionSO
        {
                [SerializeField] private GameObject _bulletPrefab;
                [SerializeField] private float shootDelay;

                public override bool CanExecute()
                {
                        return _bulletPrefab != null&& !IsCooldown;
                }

                public override void Execute(GameObject owner)
                {
                        base.Execute(owner);
                        Debug.Log("Scene E skill used");

                        ShootTask(owner).Forget();

                        Debug.Log("Scene E skill used safely");
                }

                private async UniTask ShootTask(GameObject owner)
                {
                        Vector2 mousePos = Mouse.current.position.ReadValue();
                        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

                        Vector2 dir = worldPos - (Vector2)owner.transform.position;

                        float degree = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                        Quaternion rotation = Quaternion.Euler(0f, 0f, degree);

                        Instantiate(_bulletPrefab, owner.transform.position, rotation);
                        await UniTask.WaitForSeconds(shootDelay);
                        Instantiate(_bulletPrefab, owner.transform.position, rotation);
                        await UniTask.WaitForSeconds(shootDelay);
                        Instantiate(_bulletPrefab, owner.transform.position, rotation);
                }

                public override void StopImmediately()
                {
                        IsUsing = false;
                }
        }
}