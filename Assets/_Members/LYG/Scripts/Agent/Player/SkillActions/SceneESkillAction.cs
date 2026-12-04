using Cysharp.Threading.Tasks;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        [CreateAssetMenu(fileName = "Scene E", menuName = "Eric/Skill/Scene E", order = 6)]
        public class SceneESkillAction : SkillActionSO
        {
                [SerializeField] private int loopTime;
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
                        Vector3 mousePos = Mouse.current.position.value;
                        mousePos.z = 0f - Camera.main.transform.position.z;
                        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

                        Debug.Log($"MousePos {mousePos} || WorldPos {worldPos}");
                        
                        for(int i =0; i < loopTime; ++i)
                        {
                                float degree = Random.Range(0f, 360f);
                                Quaternion rotation = Quaternion.Euler(0f, 0f, degree);

                                GameObject go = Instantiate(_bulletPrefab, worldPos, rotation);
                                go.transform.position = worldPos;
                                await UniTask.WaitForSeconds(shootDelay);
                        }
                }

                public override void StopImmediately()
                {
                        IsUsing = false;
                }
        }
}