using System;
using System.Collections.Generic;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent
{
        public class AbstractEffectModule : MonoModule, IEffectModule
        {
                [field:SerializeField] public List<EffectAction> EffectActions { get; protected set; }

                protected virtual void Update()
                {
                        foreach (var effectAction in EffectActions)
                        {
                                effectAction.OnUpdate();
                        }
                }

                public virtual void Execute(int effectNum)
                        => EffectActions[effectNum].Execute(this);
        }
}