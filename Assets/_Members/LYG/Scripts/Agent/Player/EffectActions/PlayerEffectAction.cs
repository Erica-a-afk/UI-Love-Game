using _Members.LYG.Scripts.Agent.Module;
using _Members.LYG.Scripts.Agent.Player.Module;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        public class PlayerEffectAction : EffectAction
        {
                protected PlayerEffectModule playerEffect;

                public override void Execute(IEffectModule module)
                {
                        if (playerEffect == null)
                                playerEffect = module as PlayerEffectModule;
                }
        }
}