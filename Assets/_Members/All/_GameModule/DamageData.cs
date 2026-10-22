using UnityEngine;

namespace _Members.All._GameModule
{
        public struct DamageData
        {
                public GameObject Attacker { get; private set; }
                public float Damage { get; private set; }

                public DamageData(GameObject attacker, float damage)
                {
                        Attacker = attacker;
                        Damage = damage;
                }
        }
}