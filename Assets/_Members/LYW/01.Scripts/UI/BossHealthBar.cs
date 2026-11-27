using _Members.LYW._01.Scripts;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private AgentHealth Health;
    [SerializeField] private Slider healthBar;
    [SerializeField] private Image termBar;

    void Start()
    {
        Health.health.OnValueChanged += UpdateHealthBar;
    }

    void UpdateHealthBar(int before, int prev)
    {
        healthBar.DOValue(Mathf.Clamp01((float)prev / Health.MaxHealth), 0.05f);
        DOTween.To(
            () => termBar.fillAmount,
            value => termBar.fillAmount = value,
            Mathf.Clamp01((float)prev / Health.MaxHealth),
            0.5f
            );
    }
}
