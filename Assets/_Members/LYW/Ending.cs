using _Members.LYG.Scripts.SceneChange;
using DevLib.ServiceLocator;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Ending : MonoBehaviour
{
    [SerializeField] private RectTransform rt;
    [SerializeField] private Image fadeImage;
    
    void Start()
    {
        Sequence seq = DOTween.Sequence();
        seq.Append(rt.DOAnchorPosY(4153f, 60f));
        seq.AppendInterval(3f);
        seq.Append(fadeImage.DOFade(1f, 3f));
        seq.AppendInterval(1f);
        seq.AppendCallback(() =>
        {
            ServiceLocator.Get<ISceneManager>().LoadScene(SceneType.MainMenu);
        });
    }
}
