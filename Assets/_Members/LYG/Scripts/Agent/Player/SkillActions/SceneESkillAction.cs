using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using _Members.LYG.Scripts.Agent.Player.Module;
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

                private CancellationTokenSource _shootCancellation;
                private GameObject _activeOwner;
                private PlayerHealthModule _activeHealth;

                // 발사 중복만 막고, 기존처럼 이동을 막는 시전 상태에는 진입하지 않습니다.
                public override bool CanExecute() => _bulletPrefab && !IsCooldown && _shootCancellation == null;

                public override void Execute(GameObject owner)
                {
                        if (!CanExecute() || !owner || !owner.activeInHierarchy || !Camera.main || Mouse.current == null) return;
                        var player = owner.GetComponent<PlayerController>();
                        if (player && player.Health.IsDead) return;

                        Vector3 mousePos = Mouse.current.position.value;
                        mousePos.z = -Camera.main.transform.position.z;
                        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
                        base.Execute(owner);

                        _activeOwner = owner;
                        _activeHealth = player ? player.Health : null;
                        _shootCancellation = CancellationTokenSource.CreateLinkedTokenSource(owner.GetCancellationTokenOnDestroy());
                        if (_activeHealth) _activeHealth.OnHealthZero += StopImmediately;
                        ShootTask(worldPos, _shootCancellation).Forget();
                }

                private async UniTask ShootTask(Vector3 position, CancellationTokenSource cancellation)
                {
                        var token = cancellation.Token;
                        try
                        {
                                for (int i = 0; i < loopTime; i++)
                                {
                                        token.ThrowIfCancellationRequested();
                                        if (!_activeOwner || !_activeOwner.activeInHierarchy || (_activeHealth && _activeHealth.IsDead)) break;
                                        Quaternion rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
                                        Instantiate(_bulletPrefab, position, rotation);
                                        await UniTask.Delay(TimeSpan.FromSeconds(Mathf.Max(0f, shootDelay)), cancellationToken: token);
                                }
                        }
                        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
                        finally
                        {
                                if (_activeHealth) _activeHealth.OnHealthZero -= StopImmediately;
                                _activeHealth = null;
                                _activeOwner = null;
                                _shootCancellation = null;
                                cancellation.Dispose();
                                SkillEnd();
                        }
                }

                public override void OnUpdate()
                {
                        base.OnUpdate();
                        if (_shootCancellation != null && (!_activeOwner || !_activeOwner.activeInHierarchy))
                                StopImmediately();
                }

                public override void StopImmediately()
                {
                        _shootCancellation?.Cancel();
                        IsUsing = false;
                }

                private void OnDisable() => StopImmediately();
        }
}
