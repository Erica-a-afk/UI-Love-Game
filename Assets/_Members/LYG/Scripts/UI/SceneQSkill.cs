using System;
using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent;
using _Members.LYG.Scripts.Agent.Player;
using UnityEngine;

namespace _Members.LYG.Scripts.UI
{
        public class SceneQSkill : MonoBehaviour
        {
                [SerializeField] private int damage;
                [SerializeField] private LayerMask whatIsTarget;
                private bool _canAttack = true;

                private Animator _anim;

                private void Awake()
                {
                        _anim = GetComponent<Animator>();
                }

                private void OnTriggerStay2D(Collider2D other)
                {
                        if (_canAttack)
                        {
                                if (other.gameObject.layer == whatIsTarget)
                                {
                                        if (other.TryGetComponent(out IDamageable dma))
                                                dma.ApplyDamage(new DamageData(gameObject, damage + Mathf.RoundToInt(PlayerManager.GetStat(StatType.Damage))));
                                        _canAttack = false;
                                }
                        }
                }

                public void AnimationEndTrigger()
                {
                        Destroy(gameObject);
                }

                public void SetCanAttackTrigger()
                {
                        _canAttack = true;
                }
        }
}