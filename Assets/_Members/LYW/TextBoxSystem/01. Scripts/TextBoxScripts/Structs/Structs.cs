using System;

namespace _01._Scripts.TextBoxScripts.Structs
{
    /// <summary>
    /// 바뀔 배경화면
    /// </summary>
    public enum BackgroundImageType
    {
        None, // 검은색 배경
        Maintain, // 원래 배경 유지
        Test
    }

    /// <summary>
    /// 바뀔 표정
    /// </summary>
    public enum EmotionType
    {
        None, // 초기화용 (Excel 사용금지)
        Maintain, // 원래 표정 유지
        Smile,
        Sad
    }

    /// <summary>
    /// 추가될 캐릭터
    /// </summary>
    [Flags]
    public enum CharacterType
    {
        None, // 독백 (캐릭터 앞을 덮는 Fade)
        Maintain, // 원래 캐릭터 유지
        Yachiyo,
        Line,
        Uni
    }
    
    /// <summary>
    /// 한 대사창 내의 데이터
    /// </summary>
    public struct TextData
    {
        //추가할 캐릭터 또는 표정 바꿀 캐릭터
        public CharacterType[] characters { get; set; }
        public EmotionType[] emotions { get; set; }
        
        //현재 턴에 말할 캐릭터
        public CharacterType curCharacter { get; set; }
        public string name { get; set; }
        public string text { get; set; } // 효과는 parser 로 되어있기 때문에 string 내에 직접 작성.
        //
        
        public bool changeScene { get; set; }
        public bool isSelect { get; set; }
        
        //------------------------------------ 만약 changeScene 이 true 라면

        public BackgroundImageType BackgroundImageType { get; set; }
        
        //------------------------------------ 만약 isSelect 가 true 라면
        
        public string[] selectText { get; set; }
        public TextData[] selectionText { get; set; }

        public bool isEnd  { get; set; }
    }
}