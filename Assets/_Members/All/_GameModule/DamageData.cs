using UnityEngine;

namespace _Members.All._GameModule
{
        public struct DamageData
        {
                public GameObject Attacker { get; private set; }
                public int Damage { get; private set; }

                public DamageData(GameObject attacker, int damage)
                {
                        Attacker = attacker;
                        Damage = damage;
                }
        }
}