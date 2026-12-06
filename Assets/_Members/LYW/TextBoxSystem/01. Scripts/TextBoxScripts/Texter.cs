using System;
using _Members.LYG.Scripts.Agent.Player;
using System.Collections.Generic;
using System.Threading;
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
        private int currentIndex = 0;
        private TextAsset currentCsv;
        private bool isPlaying;
        public bool IsPlaying => isPlaying;

        // shortcut: CSV마다 선택지 한 묶음, 여러 묶음이 필요하면 선택지 ID 추가.
        [SerializeField] private List<DialogueChoiceEvent> choiceEvents = new List<DialogueChoiceEvent>();
        
        [Header("Value")]
        [SerializeField] private float duration = 0.05f;
        private bool isFading = false;
        private bool isSelecting = false;

        [Header("Items")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextPrinter textPrinter;
        [SerializeField] private TextBox textBox;
        [SerializeField] private TextBoxEffector textBoxEffector;
        [SerializeField] private CompleteArrow completeArrow; 
        [SerializeField] private SelectBox selectBox;
        
        [SerializeField] private DialogueManager dialogueManager;
        
        [Header("UniTask")]
        private CancellationTokenSource completePrintToken = new();

        void IncreaseCurrentIndex()
        {
            if (currentIndex > textDatas.Count-2)
                return;
            currentIndex++;
        }
        
        /// <summary>
        /// 대화창 자체를 처음 시작할 때 호출합니다.
        /// </summary>
        public async UniTask StartDialogue(TextAsset csv)
        {
            if (isPlaying) return;

            textDatas = CsvDataReader<TextData>.ReadData(csv, new TextDataMap());
            currentCsv = csv;
            currentIndex = 0;
            isPlaying = true;
            PlayerManager.SetDialoguePlaying(true);
            isFading = true;
            
            completeArrow.DisableArrow();
            
            await dialogueManager.Fade(FadeType.In);
            if (textDatas[0].BackgroundImageType != BackgroundImageType.Maintain)
                await dialogueManager.ChangeBackground(textDatas[0].BackgroundImageType);

            //대화창 활성화
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            
            await dialogueManager.Fade(FadeType.Out);
            isFading = false;
            
            UpdateTextBox(textDatas[currentIndex]).Forget();
            IncreaseCurrentIndex();
        }
        
        private async UniTask UpdateTextBox(TextData textData)
        {
            completeArrow.DisableArrow(); // 먼저 완료 화살표 꺼놓고
            
            textPrinter.SetText(textData); // textData 받아와서 내용 정해두고
            
            // 새로 나오는 애 있으면 전부 등장한 후 (로직 작성)
            // 등장과 동시에 표정 Set 하고
            await dialogueManager.SetCharacter(textData.characters, textData.emotions);
            // ㄴ 위에것들은 DialogueManager 로 컨트롤
            
            // 텍스트 출력하기 직전에 대화창 색도 캐릭터 맞춰서 변경하기
            dialogueManager.ChangeTextBox(textData.curCharacter);
            
            await textPrinter.Print(duration, completePrintToken.Token); // 한글자씩 출력, 스킵 가능.
            
            completeArrow.EnableArrow(); // 끝났으면 완료 화살표 표시

            switch ((textData.isSelect, textData.changeScene, textData.isEnd))
            {
                //선택지 우선으로 먼저 보고
                case (true, _, false):
                    isSelecting = true;
                    
                    await UniTask.WaitForSeconds(0.75f);
                    
                    await selectBox.Appear(textData.selectText);
                    var index = await selectBox.WaitSelectionAsync(this.destroyCancellationToken);
                    await selectBox.Exit();

                    foreach (var choice in choiceEvents)
                    {
                        if (choice.csv != currentCsv || choice.buttonIndex != index)
                            continue;

                        choice.onSelected.Invoke();

                        if (choice.nextCsv != null)
                        {
                            await EndDialogue(fadeOut: false);
                            await StartDialogue(choice.nextCsv);
                            return;
                        }

                        break;
                    }

                    textDatas.Insert(currentIndex, textData.selectionText[index]);
                    isSelecting = false;
                    
                    var curTextData = textDatas[currentIndex];

                    if (TMP.maxVisibleCharacters != TMP.textInfo.characterCount)
                    {
                        await UniTask.WaitForSeconds(0.75f);
                        
                        var token = completePrintToken;
                        completePrintToken = null;
                
                        token?.Cancel();
                        token?.Dispose();
                
                        completeArrow.EnableArrow();
                        completePrintToken = new CancellationTokenSource();
                        return;
                    }

                    UpdateTextBox(curTextData).Forget();
                    IncreaseCurrentIndex();
                    
                    break;

                // 만약 씬 전환이 있다면 대사는 그대로 두고 FadeIn -> 배경 전환 -> FadeOut
                // 후에 장면 전환이라면? 그대로 이어서 대화창 유지
                case (_, true, false):
                    isFading = true;
                    await dialogueManager.Fade(FadeType.In);
                    await dialogueManager.ChangeBackground(textData.BackgroundImageType);
                    await dialogueManager.Fade(FadeType.Out);
                    isFading = false;
                    break;
                
                // 끝나면? 빠져나온 뒤 인게임
                // //CloseDialogue();
                case (_, _, true):
                    await EndDialogue();
                    break;
                
                default:
                    // 어떤 조건에도 해당하지 않을 때
                    break;
            }
            
            // ㄴ 위에것들은 DialogueManager 로 컨트롤
        }

        private async UniTask EndDialogue(bool fadeOut = true)
        {
            completeArrow.DisableArrow();
            isFading = true;
            await dialogueManager.Fade(FadeType.In);
            CleanUp();
            if (fadeOut)
                await dialogueManager.Fade(FadeType.Out);
            isFading = false;
            isSelecting = false;
            isPlaying = false;
            if (fadeOut) PlayerManager.SetDialoguePlaying(false);
        }

        private void OnDestroy()
        {
            if (isPlaying) PlayerManager.SetDialoguePlaying(false);
        }

        private void CleanUp()
        {
            textDatas = null;
            currentIndex = 0;
            
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!isPlaying) return;
            if (isFading) return;
            if (isSelecting) return;
            
            var curTextData = textDatas[currentIndex];

            if (TMP.maxVisibleCharacters != TMP.textInfo.characterCount)
            {
                var token = completePrintToken;
                completePrintToken = null;
                
                token?.Cancel();
                token?.Dispose();
                
                completeArrow.EnableArrow();
                completePrintToken = new CancellationTokenSource();
                return;
            }

            UpdateTextBox(curTextData).Forget();
            IncreaseCurrentIndex();
        }
    }
}