using System;
using System.Collections.Generic;
using _Members.LYG.Scripts.Agent.Player.EffectActions;

namespace _Members.LYG.Scripts.Agent.Module
{
        public interface IEffectModule
        {
                public List<EffectStruct> EffectStructs { get; }
                public void Execute(PlayerEffectType effectEnum);
                public void EndEffect(PlayerEffectType effectEnum);
        }
}