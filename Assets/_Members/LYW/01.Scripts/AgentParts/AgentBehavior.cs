using System;
using DevLib.ModuleSystem;
using Unity.Behavior;
using UnityEngine;

namespace _Members.LYW._01.Scripts
{
    [RequireComponent(typeof(BehaviorGraphAgent))]
    public class AgentBehavior : MonoModule
    {
        private BehaviorGraphAgent BGA;

        private void Awake()
        {
            BGA = GetComponent<BehaviorGraphAgent>();
        }

        private void Start()
        {
            if (BGA ==null) Debug.LogError(this.GetType().Name + " 의 BehaviorGraphAgent가 null 입니다.");
            if (BGA.Graph ==null) Debug.LogError(this.GetType().Name + " 의 BehaviorGraphAgent의 Graph 가 null 입니다.");
        }
    }
}