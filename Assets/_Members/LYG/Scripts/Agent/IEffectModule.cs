using System.Collections.Generic;

namespace _Members.LYG.Scripts.Agent
{
        public interface IEffectModule
        {
                public List<EffectAction> EffectActions { get; }
                public void Execute(int effectNum);
        }
}