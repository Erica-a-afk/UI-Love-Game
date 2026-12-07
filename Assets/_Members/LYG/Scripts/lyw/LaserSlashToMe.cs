using System.Collections.Generic;
using UnityEngine;

namespace _Members.LYG.Scripts.lyw
{
        public class LaserSlashToMe : MonoBehaviour
        {
                [SerializeField] private List<LazerSlashForMe> lazerSlashes = new();

                private void Awake()
                {
                        lazerSlashes.AddRange(GetComponentsInChildren<LazerSlashForMe>());

                        
                        lazerSlashes[0].isEnd.OnValueChanged += EndSkill;
                }

                private void EndSkill(bool before, bool prev)
                {
                        Destroy(gameObject);
                }
        }
}