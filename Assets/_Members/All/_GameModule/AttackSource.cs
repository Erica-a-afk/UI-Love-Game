using UnityEngine;

namespace _Members.All._GameModule
{
        // 보스와 독립적으로 이동하는 공격에도 원래 생성자를 유지합니다.
        [DisallowMultipleComponent]
        public sealed class AttackSource : MonoBehaviour
        {
                [SerializeField] private GameObject attacker;
                public GameObject Attacker => attacker;

                public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, GameObject owner)
                {
                        var instance = Instantiate(prefab, position, rotation);
                        var source = instance.GetComponent<AttackSource>();
                        if (!source) source = instance.AddComponent<AttackSource>();
                        source.attacker = owner;
                        return instance;
                }
        }
}
