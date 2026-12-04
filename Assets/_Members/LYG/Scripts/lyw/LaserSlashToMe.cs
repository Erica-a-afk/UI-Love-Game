using System.Collections.Generic;
using UnityEngine;

namespace _Members.LYG.Scripts.lyw
{
        public class LaserSlashToMe : MonoBehaviour
        {
                [SerializeField] private List<LazerSlash> lazerSlashes = new();

                private void Awake()
                {
                        lazerSlashes.AddRange(GetComponentsInChildren<LazerSlash>());

                        lazerSlashes[0].isEnd.OnValueChanged += EndSkill;
                }

                private void EndSkill(bool before, bool prev)
                {
                        Destroy(gameObject);
                }
        }
}