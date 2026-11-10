using UnityEngine;

namespace _Members.LYG.Scripts.Agent
{
        public abstract class EffectAction : ScriptableObject
        {
                protected IEffectModule effectModule;
                public virtual void Execute(IEffectModule module)
                {
                        effectModule = module;
                }

                public virtual void OnUpdate()
                {
                        
                }

                public virtual void EndEffect()
                {
                        
                }
        }
}