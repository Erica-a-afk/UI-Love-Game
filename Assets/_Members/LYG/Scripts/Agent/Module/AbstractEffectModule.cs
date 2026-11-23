using System.Collections.Generic;
using _Members.LYG.Scripts.Agent.Player.EffectActions;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Module
{
        public class AbstractEffectModule : MonoModule, IEffectModule
        {
                protected virtual void Update()
                {
                        foreach (var effectAction in EffectActions) effectAction.OnUpdate();
                }

                [field: SerializeField] public List<EffectAction> EffectActions { get; protected set; }

                public virtual void Execute(int effectNum)
                {
                        EffectActions[effectNum].Execute(this);
                }
        }
}