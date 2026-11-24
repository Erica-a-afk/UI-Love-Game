using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Members.LYW._01.Scripts.UI
{
    [RequireComponent(typeof(RectTransform), typeof(Image))]
    public class TitleButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private RectTransform rt;
        private Image img;
        private TMP_Text tmp;

        [SerializeField] private Color buttonColor;
        private Color a0ButtonColor;
        [SerializeField] private Color textColor;
        private Color originalTextColor;

        [SerializeField] private RectTransform MousePoint;

        public Vector3 MousePos { get; private set; } = default;
        public bool isPointerOn;
        
        private void Awake()
        {
            rt = GetComponent<RectTransform>();
            img = GetComponent<Image>();
            tmp = GetComponentInChildren<TMP_Text>();
        }

        private void Start()
        {
            a0ButtonColor = new Color(buttonColor.r, buttonColor.g, buttonColor.b, 0f);
            originalTextColor = tmp.color;
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            img.DOKill();
            tmp.DOKill();
            
            img.DOColor(buttonColor, 0.25f);
            tmp.DOColor(textColor, 0.25f);

            MousePos = MousePoint.anchoredPosition;
            isPointerOn = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            img.DOKill();
            tmp.DOKill();
            
            img.DOColor(a0ButtonColor, 0.25f);
            tmp.DOColor(originalTextColor, 0.25f);

            MousePos = default;
            isPointerOn = false;
        }
    }
}
