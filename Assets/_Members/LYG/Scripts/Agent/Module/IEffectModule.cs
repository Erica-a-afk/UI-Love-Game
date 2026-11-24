using System.Collections.Generic;
using _Members.LYG.Scripts.Agent.Player.EffectActions;

namespace _Members.LYG.Scripts.Agent.Module
{
        public interface IEffectModule
        {
                public List<EffectAction> EffectActions { get; }
                public void Execute(int effectNum);
        }
}