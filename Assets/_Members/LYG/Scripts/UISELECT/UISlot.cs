using UnityEngine;
using UnityEngine.EventSystems;

namespace _Members.LYG.Scripts.UISELECT
{
        public class UISlot : MonoBehaviour, IPointerClickHandler
        {
                [SerializeField] private int slotNum = 1;
                [SerializeField] private SelectingUI su;

                public void OnPointerClick(PointerEventData eventData)
                {
                        if (slotNum == 3)
                                su.Close();

                        su.Select(slotNum);
                }
        }
}