using UnityEngine;

namespace _Members.LYW._01.Scripts.SO
{
    [CreateAssetMenu(fileName = "ProjectileDataSO", menuName = "SO/ProjectileDataSO", order = 0)]
    public class ProjectileDataSO : ScriptableObject
    {
        [field: SerializeField] public GameObject projectile { get; private set; }
        [field: SerializeField] public Vector3 offset { get; private set; }
        [field: SerializeField] public Quaternion rotation { get; private set; }
        [field: SerializeField] public Vector3 position { get; private set; }
        [field: SerializeField] public Vector2 moveDir { get; set; }
        [field: SerializeField] public float speed { get; private set; }
    }
}