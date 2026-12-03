using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerParryEffectAction", menuName = "Player/Effect/Parry", order = 5)]
        public class PlayerParryEffectAction : PlayerEffectAction
        {
                [SerializeField] private GameObject particle;

                public override void Execute(IEffectModule module)
                {
                        base.Execute(module);
                        if (!particle || !playerEffect || !playerEffect.Health)
                                return;

                        var damage = playerEffect.Health.TrierDamageData;
                        Vector2 point = damage.AttackPoint;
                        Vector2 direction = damage.Attacker
                                ? (Vector2)damage.Attacker.transform.position - point
                                : Vector2.zero;
                        if (direction.sqrMagnitude < 0.0001f && damage.Attacker)
                                direction = damage.Attacker.transform.position - playerEffect.transform.position;
                        var source = playerEffect.Renderer?.SRenderer;
                        if (direction.sqrMagnitude < 0.0001f)
                                direction = source && source.flipX ? Vector2.left : Vector2.right;

                        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                        var position = new Vector3(point.x, point.y,
                                source ? source.transform.position.z : playerEffect.transform.position.z);
                        // 생성 순간의 접점과 방향을 유지하며 플레이어의 이동·반전에 끌려가지 않습니다.
                        GameObject go = Instantiate(particle, position, Quaternion.Euler(0f, 0f, angle));
                        if (go.scene != playerEffect.gameObject.scene)
                                SceneManager.MoveGameObjectToScene(go, playerEffect.gameObject.scene);
                        if (!source)
                                return;
                        foreach (var renderer in go.GetComponentsInChildren<ParticleSystemRenderer>())
                        {
                                renderer.sortingLayerID = source.sortingLayerID;
                                renderer.sortingOrder = source.sortingOrder + 2;
                        }
                }
        }
}
