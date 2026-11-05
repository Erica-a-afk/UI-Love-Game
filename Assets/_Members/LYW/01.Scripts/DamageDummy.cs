using _Members.All._GameModule;
using _Members.All._Interface;
using UnityEngine;

public class DamageDummy : MonoBehaviour, IDamageable
{
    public void ApplyDamage(DamageData damageData)
    {
        Debug.Log($"공격자 : {damageData.Attacker}\n데미지 : {damageData.Damage}");
    }
}
