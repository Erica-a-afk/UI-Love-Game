using System;
using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYW._01.Scripts
{
    public class SoundManager : MonoBehaviour
    {
        private void Awake()
        {
            ServiceLocator.Register(this);
        }
    }
}