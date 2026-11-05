using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Members.LYW._01.Scripts.Boss
{
    [CreateAssetMenu(fileName = "ParticleTankSO", menuName = "SO/ParticleTankSO", order = 0)]
    public class ParticleTankSO : ScriptableObject
    {
        [Range(1, 100)] public int particleCount;
        
        public List<ParticleType> particleName = new List<ParticleType>();
        public List<GameObject> particle = new List<GameObject>();
        
        public GameObject GetItem(ParticleType particleT)
        {
            for (int i = 0; i < particleCount; i++)
            {
                if (particleName[i] == particleT)
                {
                    return particle[i];
                }
            }
            return null;
        }
        
        private void OnValidate()
        {
            particleCount = Mathf.Clamp(particleCount, 1, 100);

            ResizeList(particleName, particleCount);
            ResizeList(particle, particleCount);
        }

        private void ResizeList<T>(List<T> list, int size, T defaultValue = default)
        {
            while (list.Count < size)
                list.Add(defaultValue);

            while (list.Count > size)
                list.RemoveAt(list.Count - 1);
        }

        private void ResizeList<T>(List<T> list, int size, Func<T> factory)
        {
            while (list.Count < size)
                list.Add(factory());

            while (list.Count > size)
                list.RemoveAt(list.Count - 1);
        }
    }
}