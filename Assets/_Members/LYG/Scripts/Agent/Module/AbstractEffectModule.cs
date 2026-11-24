using System;
using System.Collections;
using System.Collections.Generic;
using _Members.LYG.Scripts.Agent.Player.EffectActions;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Module
{
        [Serializable]
        public struct EffectStruct
        {
                public PlayerEffectType efEnum;
                public EffectAction action;
                public bool Equals(PlayerEffectType value)
                {
                        return efEnum.Equals(value);
                }
        }
        
        public class AbstractEffectModule : MonoModule, IEffectModule
        {
                protected virtual void Update()
                {
                        foreach (var effectAction in EffectStructs) effectAction.action?.OnUpdate();
                }

                [field: SerializeField] public virtual List<EffectStruct> EffectStructs { get; protected set; }

                public virtual void Execute(PlayerEffectType effectEnum)
                {
                        foreach (var effectStruct in EffectStructs)
                        {
                                if (effectStruct.Equals(effectEnum)) effectStruct.action?.Execute(this);
                        }
                }

                public void EndEffect(PlayerEffectType effectEnum)
                {
                        foreach (var effectStruct in EffectStructs)
                        {
                                if (effectStruct.Equals(effectEnum)) effectStruct.action?.EndEffect();
                        }
                }
        }
}