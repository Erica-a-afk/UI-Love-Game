using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerSettingQEffectAction", menuName = "Player/Effect/SettingQ", order = 3)]
        public class PlayerSettingQEffectAction : PlayerEffectAction
        {
                [SerializeField] private float _waitUntilUIShow;
                [SerializeField] private GameObject _settingPanel;
                [SerializeField] private SpriteRenderer _settingPanelRenderer;
                [SerializeField] private Vector2 _settingPanelSpawnOffset;
                [SerializeField] private float _settingFadeDuration;
                [SerializeField] private float _waitBeforeSlider;
                [SerializeField] private Slider _targetSlider;
                [SerializeField] private float _waitUntilSlider;
                [SerializeField] private float _keepDuration;
                [SerializeField] private float _settingPanelDeleteDuration;

                private async UniTask Use()
                {
                        var cancellationToken = playerEffect.GetCancellationTokenOnDestroy();
                        await UniTask.WaitForSeconds(_waitUntilUIShow, cancellationToken: cancellationToken);
                        GameObject panel = Instantiate(_settingPanel, playerEffect.transform);
                        Sequence seq = DOTween.Sequence();

                        try
                        {
                                panel.transform.localPosition = _settingPanelSpawnOffset;
                                Slider slider = panel.GetComponentInChildren<Slider>(true);

                                Color color = _settingPanelRenderer.color;
                                color.a = 0f;
                                _settingPanelRenderer.color = color;

                                slider.SetValueWithoutNotify(0f);

                                seq = DOTween.Sequence().SetLink(panel, LinkBehaviour.KillOnDestroy);
                                seq.Append(_settingPanelRenderer.DOFade(1f, _settingFadeDuration));
                                seq.AppendInterval(_waitBeforeSlider);
                                seq.Append(slider.DOValue(1f, _waitUntilSlider));
                                seq.AppendInterval(_keepDuration);
                                seq.Append(_settingPanelRenderer.DOFade(0f, _settingPanelDeleteDuration));

                                await seq.AsyncWaitForCompletion();
                        }
                        finally
                        {
                                seq?.Kill();

                                if (panel != null)
                                {
                                        Destroy(panel);
                                }
                        }
                }
        }
}