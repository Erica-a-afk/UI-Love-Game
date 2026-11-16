using _01._Scripts.TextBoxScripts.Structs;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _01._Scripts.TextBoxScripts
{
    public class Character : MonoBehaviour
    {
        public CharacterType characterType { get; private set; }
        public EmotionType emotionType { get; private set; }
        [SerializeField] private Image characterImage;
        
        [SerializeField] private Transform[] characterPositionPoints = new Transform[3];
        [SerializeField] private Transform exitPoint;
        [field: SerializeField] public bool isEnable { get; private set; } = false;

        public void Initialize(CharacterType characterType, EmotionType emotionType, Sprite emotionSprite)
        {
            this.characterType = characterType;
            this.emotionType = emotionType;
            characterImage.sprite = emotionSprite;
            
            isEnable = true;
        }

        public void SetEmotionImage(Sprite emotionSprite)
        {
            characterImage.sprite = emotionSprite;
        }
        
        public async UniTask Appear(int index)
        {
            await transform.DOMoveX(characterPositionPoints[index].position.x, 0.75f).SetEase(Ease.OutQuad).ToUniTask(cancellationToken : this.destroyCancellationToken);
        }

        public async UniTask Exit()
        {
            await transform.DOMoveX(exitPoint.position.x, 0.75f).SetEase(Ease.OutQuad).ToUniTask(cancellationToken : this.destroyCancellationToken);
            
            characterType = CharacterType.None;
            emotionType = EmotionType.None;
            characterImage.sprite = null;
            
            isEnable = false;
        }
    }
}