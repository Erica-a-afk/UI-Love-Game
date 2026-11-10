namespace _Members.LYG.Scripts.Agent.Player
{
        public class PlayerEffectAction: EffectAction
        {
                protected PlayerEffectModule playerEffect;
                
                public override void Execute(IEffectModule module)
                {
                        if (playerEffect == null)
                                playerEffect = module as PlayerEffectModule;
                }
        }
}