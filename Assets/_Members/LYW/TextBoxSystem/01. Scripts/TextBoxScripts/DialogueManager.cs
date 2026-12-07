using System;
using System.Collections.Generic;
using System.Linq;
using _01._Scripts.TextBoxScripts.SO;
using _01._Scripts.TextBoxScripts.Structs;
using _Members.LYG.Scripts.SaveSystem;
using _Members.LYW._01.Scripts.NewGame;
using Cysharp.Threading.Tasks;
using DevLib.ServiceLocator;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01._Scripts.TextBoxScripts
{
    public enum FadeType
    {
        In,
        Out
    }
    
    public class DialogueManager : MonoBehaviour
    {
        [SerializeField] private Camera mainCam; //1
        
        [SerializeField] private Image fadeImage; //2 // raycast Target 끄기
        [SerializeField] private Image backFadeImage; //Helper // raycast Target 끄기
        [SerializeField] private Image backgroundImage; //3
        [SerializeField] private TMP_Text text;
        [SerializeField] private Image textBox;
        
        [SerializeField] private CharacterTankSO characterTank; //1 //4
        [SerializeField] private BackgroundTankSO backgroundTank;
        
        [SerializeField] private List<Character> characterObj = new List<Character>();
        
        private bool isBackFaded = false;
        
        //1
        // 캐릭터 늘어나거나 줄어들면 입장 / 퇴장하는 기능 구현 | 캐릭터 표정 변경
        public async UniTask SetCharacter(CharacterType[] characters, EmotionType[] emotions)
        {
            if (characters.Length == 1 && characters[0] == CharacterType.Maintain)
                return;

            if (characters.Length == 1 && characters[0] == CharacterType.None)
            {
                // 가리기
                await BackFade(FadeType.In);
                isBackFaded = true;
            }
            else
            {
                if (isBackFaded)
                {
                    await BackFade(FadeType.Out);
                    isBackFaded = false;
                }
                
                foreach (var obj in characterObj) // ---------------- 퇴장 로직 ----------------
                {
                    if (!obj.isEnable) continue;
                    
                    if (characters.All(x => x != obj.characterType)) // 새로 들어온 요청에 현재 캐릭터가 없다면
                    {
                        await obj.Exit(); // 퇴장
                    }
                }
                
                for (int i = 0; i < characters.Length; i++) // 요청 들어온 캐릭터들 전부 확인 // ---------------- 표정 변화 로직 ----------------
                {
                    if (emotions.Length == 1 && emotions[0] == EmotionType.Maintain)
                        return;
                    
                    var character = characters[i];
                    
                    //캐릭터 있으면 -> 표정만 변화
                    if (characterObj.Any(x => x.characterType == character)) // 캐릭터 있으면
                    {
                        foreach (var obj in characterObj) // 캐릭터 오브젝트 중에서
                        {
                            if (obj.characterType == character) // 같은 애 찾아서
                            {
                                obj.SetEmotionImage(characterTank.GetItem(character).GetItem(emotions[i]));
                                break;
                            }
                        }
                    }
                    
                    //캐릭터 없으면 -> 캐릭터 생성, 표정 변화
                    else if (characterObj.All(x => x.characterType != character)) // 캐릭터 없으면 // ---------------- 캐릭터 등장 로직 ----------------
                    {
                        // 만약에 하나도 안 비어있으면
                        if (characterObj.All(x => x.isEnable))
                        {
                            Debug.Assert(false, "사용할 수 있는 캐릭터 오브젝트가 남아있지 않습니다.");
                            return;
                        }
                        
                        int index = 0;
                        foreach (var obj in characterObj) // 캐릭터 오브젝트 중에서
                        {
                            if (!obj.isEnable) // 비어있는 캐릭터 오브젝트 찾고
                            {
                                obj.Initialize(character, EmotionType.Smile, characterTank.GetItem(character).GetItem(EmotionType.Smile));
                                obj.SetEmotionImage(characterTank.GetItem(character).GetItem(emotions[i]));
                                await obj.Appear(index);
                                break;
                            }

                            index++;
                        }
                    }
                }
            }
        }
        
        //
        public async UniTask BackFade(FadeType fadeType)
        {
            if (fadeType == FadeType.In)
            {
                await backFadeImage.DOFade(1, 0.75f).SetEase(Ease.Linear);
            }
            else if (fadeType == FadeType.Out)
            {
                await backFadeImage.DOFade(0, 0.75f).SetEase(Ease.Linear);
            }
            else
            {
                return;
            }
        }
        //
        
        //2
        // 페이드 인 / 아웃 UniTask 구현
        public async UniTask Fade(FadeType fadeType)
        {
            if (fadeType == FadeType.In)
            {
                await fadeImage.DOFade(1, 0.75f).SetEase(Ease.Linear);
            }
            else if (fadeType == FadeType.Out)
            {
                await fadeImage.DOFade(0, 0.75f).SetEase(Ease.Linear);
            }
            else
            {
                return;
            }
        }
        
        //3
        // 장면 전환 구현
        public async UniTask ChangeBackground(BackgroundImageType background)
        {
            await UniTask.WaitForSeconds(1f);
            backgroundImage.sprite = backgroundTank.GetItem(background);
            await UniTask.WaitForSeconds(1f);
        }
        
        //4
        // 대사창 종류 캐릭터 맞춰서 바뀌는거 구현
        public void ChangeTextBox(CharacterType characterType)
        {
            textBox.sprite = characterTank.GetItem(characterType).textBox;
            
            string speaker = characterTank.GetItem(characterType).characterName;
            if (speaker == "<Player>")
            {
                var saves = ServiceLocator.Get<SaveManager>();
                speaker = saves && saves.CanLoad<ConstPlayerData>("ConstPlayerData")
                    ? saves.Load<ConstPlayerData>("ConstPlayerData").Name : "플레이어";
                if (string.IsNullOrWhiteSpace(speaker)) speaker = "플레이어";
            }
            text.SetText(speaker);
        }
    }
}