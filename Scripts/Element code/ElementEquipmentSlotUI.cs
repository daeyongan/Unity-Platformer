using UnityEngine;
using UnityEngine.EventSystems;

public class ElementEquipmentSlotUI : MonoBehaviour, IPointerClickHandler // 장비칸 더블클릭 스크립트 ((두 장비칸에 공통으로 사용)장비칸의 아이템을 더블클릭하면 해제되는 기능)
{
    public PlayerInventory playerInventory;
    public PlayerElement playerElement;

    public bool isFireSlot = true;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (eventData.clickCount == 2)
        {
            playerInventory.UnequipElementItem(isFireSlot);
        }
    }
}
