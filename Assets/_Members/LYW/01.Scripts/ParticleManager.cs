using System;
using _Members.LYW._01.Scripts.Boss;
using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYW._01.Scripts
{
    public class ParticleManager : MonoBehaviour
    {
        [SerializeField] private ParticleTankSO particleTank;
        
        private void Awake()
        {
            ServiceLocator.Register(this);
        }

        public void Pop(ParticleType particleT, Vector3 position)
        {
            Instantiate(particleTank.GetItem(particleT), position, Quaternion.identity);
        }
    }
}