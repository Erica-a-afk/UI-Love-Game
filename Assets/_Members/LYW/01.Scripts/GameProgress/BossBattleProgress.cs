using _Members.LYG.Scripts.SceneChange;
using _Members.LYW._01.Scripts;
using DG.Tweening;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.LYW.GameProgress
{
    public class BossBattleProgress : MonoBehaviour
    {
        [SerializeField] private SceneType bossScene;
        [SerializeField] private BehaviorGraphAgent boss;
        [SerializeField] private AgentHealth health;
        [SerializeField] private RectTransform healthBar;
        [SerializeField] private Slider slider;
        [SerializeField] private Image termBar;

        private bool battleStarted;

        private void Update()
        {
            if (battleStarted || !boss.enabled) return;
            battleStarted = true;
            slider.value = Mathf.Clamp01((float)health.health.Value / health.MaxHealth);
            termBar.fillAmount = slider.value;
            healthBar.gameObject.SetActive(true);
            healthBar.DOAnchorPosY(-60f, 0.5f).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(gameObject);
        }

        public void OnBossDefeated()
        {
            battleStarted = true;
            GameData.DefeatBoss(bossScene);
            healthBar.gameObject.SetActive(false);
        }
    }
}
