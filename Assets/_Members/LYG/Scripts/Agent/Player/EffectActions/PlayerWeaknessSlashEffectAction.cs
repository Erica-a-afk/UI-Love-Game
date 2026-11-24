using _Members.LYG.Scripts.Agent.Module;
using DG.Tweening;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerWeaknessSlashEffectAction", menuName = "Player/Effect/WeaknessSlash", order = 1)]
        public class PlayerWeaknessSlashEffectAction : PlayerEffectAction
        {
                [SerializeField] private float _zoomInAmount;
                [SerializeField] private float _zoomInDuration;
                [SerializeField] private float _zoomInHoldingTime;
                [SerializeField] private float _zoomOutDuration;

                public override void Execute(IEffectModule module)
                {
                        base.Execute(module);

                        Effect();
                }

                private void Effect()
                {
                        Sequence seq = DOTween.Sequence();
                        seq.Append(playerEffect.MainCam.DOOrthoSize(playerEffect.CamSize - _zoomInAmount, _zoomInDuration));
                        seq.AppendInterval(_zoomInHoldingTime);
                        seq.Append(playerEffect.MainCam.DOOrthoSize(playerEffect.CamSize, _zoomOutDuration));
                }
        }
}