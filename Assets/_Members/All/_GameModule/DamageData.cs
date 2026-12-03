using UnityEngine;

namespace _Members.All._GameModule
{
        public struct DamageData
        {
                public GameObject Attacker { get; private set; }
                public int Damage { get; private set; }
                public Vector2 AttackPoint { get; private set; }
                public DamageData(GameObject attacker, int damage, Vector2 attackPoint = default)
                {
                        Attacker = attacker;
                        Damage = damage;
                        AttackPoint = attackPoint;
                }
        }
}