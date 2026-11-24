using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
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