using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Members.LYW._01.Scripts.Projectiles
{
    public class Slashes : MonoBehaviour
    {
        [SerializeField] private List<LazerSlash> lazerSlashes = new();

        private void Awake()
        {
            lazerSlashes.AddRange(GetComponentsInChildren<LazerSlash>());

            lazerSlashes[0].isEnd.OnValueChanged += EndSkill;
            
            int randNum = Random.Range(10, 90);
            foreach (var l in lazerSlashes)
            {
                l.randAngle = randNum;
            }
        }

        private void EndSkill(bool before, bool prev)
        {
            Destroy(gameObject);
        }
    }
}