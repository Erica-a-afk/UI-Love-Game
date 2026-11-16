using System;
using System.Threading;
using _01._Scripts.TextBoxScripts;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class SelectBox : MonoBehaviour
{
    private RectTransform rectTransform;
    
    [SerializeField] private TMP_Text[] selectTexts;
    [SerializeField] private SelectButton[] selectButtons;

    private void Awake() => rectTransform = GetComponent<RectTransform>();
    
    public async UniTask Appear(string[] texts)
    {
        Init(texts);
        
        await rectTransform.DOAnchorPosX(695, 0.75f).SetEase(Ease.OutQuad).ToUniTask(cancellationToken : this.destroyCancellationToken);
    }

    public async UniTask<int> WaitSelectionAsync(
        CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        using var cts =
            CancellationTokenSource.CreateLinkedTokenSource(token);

        try
        {
            return await UniTask.WhenAny(
                selectButtons[0].button.OnClickAsync(cts.Token),
                selectButtons[1].button.OnClickAsync(cts.Token),
                selectButtons[2].button.OnClickAsync(cts.Token)
            );
        }
        finally
        {
            // 선택이 끝나면 나머지 버튼의 클릭 대기도 정리.
            cts.Cancel();
        }
    }
    
    public async UniTask Exit()
    {
        await rectTransform.DOAnchorPosX(1320, 0.75f).SetEase(Ease.OutQuad).ToUniTask(cancellationToken : this.destroyCancellationToken);

        Reset();
    }

    private void Init(string[] texts)
    {
        for (int i = 0; i < 3; i++)
        {
            selectTexts[i].text = texts[i];
        }

        for (int i = 0; i < 3; i++)
        {
            selectButtons[i].SetText(texts[i]);
        }
    }
    
    private void Reset()
    {
        foreach (var text in selectTexts)
        {
            text.SetText("싫은데?");
        }

        foreach (var button in selectButtons)
        {
            button.SetText("싫은데?");
        }
    }
}
