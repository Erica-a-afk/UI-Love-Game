using System;
using System.Collections.Generic;
using System.Threading;
using _Members.LYG.Scripts.Agent.Player;
using _01._Scripts.TextBoxScripts.SO;
using _01._Scripts.TextBoxScripts.Structs;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _01._Scripts.TextBoxScripts
{
    public class Texter : MonoBehaviour, IPointerClickHandler
    {
        [Header("Data")]
        [SerializeField] private TMP_Text TMP;
        [SerializeField] private CharacterTankSO characterTankSO;
        private List<TextData> textDatas = new();
        private int currentIndex;
        private TextAsset currentCsv;
        private bool isPlaying;
        public bool IsPlaying => isPlaying;
        [SerializeField] private List<DialogueChoiceEvent> choiceEvents = new();

        [Header("Value")]
        [SerializeField] private float duration = 0.05f;
        private bool isFading;
        private bool isSelecting;
        private bool isPreparingLine;
        private bool isPrinting;
        private bool isUpdatingLine;

        [Header("Items")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextPrinter textPrinter;
        [SerializeField] private TextBox textBox;
        [SerializeField] private TextBoxEffector textBoxEffector;
        [SerializeField] private CompleteArrow completeArrow;
        [SerializeField] private SelectBox selectBox;
        [SerializeField] private DialogueManager dialogueManager;

        private CancellationTokenSource dialogueToken;
        private CancellationTokenSource completePrintToken;

        public async UniTask StartDialogue(TextAsset csv)
        {
            if (isPlaying) return;
            if (!csv) throw new ArgumentNullException(nameof(csv), "대화 CSV가 연결되지 않았습니다.");
            var data = CsvDataReader<TextData>.ReadData(csv, new TextDataMap());
            if (data == null || data.Count == 0)
                throw new InvalidOperationException($"{csv.name}: 대화 내용이 없습니다.");

            dialogueToken?.Dispose();
            dialogueToken = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            var token = dialogueToken.Token;
            textDatas = data;
            currentCsv = csv;
            currentIndex = 0;
            isPlaying = true;
            isFading = true;
            PlayerManager.SetDialoguePlaying(true);
            completeArrow.DisableArrow();
            try
            {
                await dialogueManager.Fade(FadeType.In);
                token.ThrowIfCancellationRequested();
                if (textDatas[0].BackgroundImageType != BackgroundImageType.Maintain)
                    await dialogueManager.ChangeBackground(textDatas[0].BackgroundImageType);
                token.ThrowIfCancellationRequested();
                canvasGroup.alpha = 1f;
                canvasGroup.interactable = canvasGroup.blocksRaycasts = true;
                await dialogueManager.Fade(FadeType.Out);
                token.ThrowIfCancellationRequested();
                isFading = false;
                AdvanceLine().Forget();
            }
            catch
            {
                AbortDialogue();
                throw;
            }
        }

        private async UniTask AdvanceLine()
        {
            if (!isPlaying || isUpdatingLine) return;
            isUpdatingLine = true;
            var token = dialogueToken.Token;
            TextAsset chainedCsv = null;
            bool advanceNext = false;
            try
            {
                // currentIndex는 다음에 출력할 줄입니다. 마지막 줄에서 고정하지 않습니다.
                if (currentIndex >= textDatas.Count)
                {
                    await EndDialogue();
                    return;
                }
                var data = textDatas[currentIndex++];
                completeArrow.DisableArrow();
                isPreparingLine = true;
                textPrinter.SetText(data);
                await dialogueManager.SetCharacter(data.characters, data.emotions);
                token.ThrowIfCancellationRequested();
                dialogueManager.ChangeTextBox(data.curCharacter);
                completePrintToken?.Dispose();
                completePrintToken = CancellationTokenSource.CreateLinkedTokenSource(token);
                isPreparingLine = false;
                isPrinting = true;
                await textPrinter.Print(duration, completePrintToken.Token);
                token.ThrowIfCancellationRequested();
                isPrinting = false;
                completeArrow.EnableArrow();

                if (data.isEnd)
                {
                    await EndDialogue();
                }
                else if (data.isSelect)
                {
                    isSelecting = true;
                    await UniTask.Delay(TimeSpan.FromSeconds(0.75f), cancellationToken: token);
                    await selectBox.Appear(data.selectText);
                    token.ThrowIfCancellationRequested();
                    int index = await selectBox.WaitSelectionAsync(token);
                    await selectBox.Exit();
                    token.ThrowIfCancellationRequested();
                    TextAsset nextCsv = null;
                    foreach (var choice in choiceEvents)
                    {
                        if (choice.csv != currentCsv || choice.buttonIndex != index) continue;
                        choice.onSelected?.Invoke();
                        nextCsv = choice.nextCsv;
                        break;
                    }
                    if (nextCsv)
                    {
                        await EndDialogue(false);
                        chainedCsv = nextCsv;
                    }
                    else
                    {
                        if (data.selectionText != null && index >= 0 && index < data.selectionText.Length)
                            textDatas.Insert(currentIndex, data.selectionText[index]);
                        isSelecting = false;
                        advanceNext = true;
                    }
                }
                else if (data.changeScene)
                {
                    isFading = true;
                    await dialogueManager.Fade(FadeType.In);
                    token.ThrowIfCancellationRequested();
                    await dialogueManager.ChangeBackground(data.BackgroundImageType);
                    token.ThrowIfCancellationRequested();
                    await dialogueManager.Fade(FadeType.Out);
                    token.ThrowIfCancellationRequested();
                    isFading = false;
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // 비활성화/씬 종료는 정상 취소입니다.
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
                AbortDialogue();
                if (isActiveAndEnabled) dialogueManager.Fade(FadeType.Out).Forget();
            }
            finally
            {
                isPreparingLine = false;
                isPrinting = false;
                isUpdatingLine = false;
            }
            if (chainedCsv) await StartDialogue(chainedCsv);
            else if (advanceNext && isPlaying) AdvanceLine().Forget();
        }

        private async UniTask EndDialogue(bool fadeOut = true)
        {
            var token = dialogueToken.Token;
            completeArrow.DisableArrow();
            isFading = true;
            await dialogueManager.Fade(FadeType.In);
            token.ThrowIfCancellationRequested();
            CleanUp();
            if (fadeOut) await dialogueManager.Fade(FadeType.Out);
            token.ThrowIfCancellationRequested();
            isFading = isSelecting = isPlaying = false;
            if (fadeOut) PlayerManager.SetDialoguePlaying(false);
        }

        private void CleanUp()
        {
            textDatas?.Clear();
            currentIndex = 0;
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = canvasGroup.blocksRaycasts = false;
        }

        private void AbortDialogue()
        {
            bool wasPlaying = isPlaying;
            dialogueToken?.Cancel();
            completePrintToken?.Cancel();
            isPlaying = isFading = isSelecting = isPreparingLine = isPrinting = isUpdatingLine = false;
            if (canvasGroup) CleanUp();
            if (wasPlaying) PlayerManager.SetDialoguePlaying(false);
        }

        private void OnDisable() => AbortDialogue();
        private void OnDestroy()
        {
            completePrintToken?.Dispose();
            dialogueToken?.Dispose();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || !isPlaying
                || isFading || isSelecting || isPreparingLine) return;
            if (isPrinting)
            {
                // 출력 중 클릭은 현재 줄만 즉시 완성하며 다음 줄을 동시에 시작하지 않습니다.
                completePrintToken?.Cancel();
                return;
            }
            if (!isUpdatingLine) AdvanceLine().Forget();
        }
    }
}
