using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HUDUI : MonoBehaviour // PlayerInventory의 데이터를 읽어서 Slot1~Slot5의 InventorySlotUI에 전달 (슬롯 5개 전체 관리)
{
    public PlayerInventory playerInventory;

    public List<SlotUI> slotUIs = new List<SlotUI>();

    public TextMeshProUGUI coinText;

    private void Update()
    {
        UpdateInventoryUI();
    }

    private void UpdateInventoryUI()
    {
        if (playerInventory == null)
        {
            return;
        }

        for (int i = 0; i < slotUIs.Count; i++)
        {
            InventorySlot slot = playerInventory.slots[i];

            if (slotUIs[i].isDragging == true) // 드래그 중인지 검사하는 조건 (드래그 중 이미지 안보이게 관련)
            {
                slotUIs[i].ClearSlot();
            }
            else if (slot.isEmpty == true)
            {
                slotUIs[i].ClearSlot();
            }
            else
            {
                //Sprite itemSprite = playerInventory.GetItemSprite(slot.itemType);

                slotUIs[i].SetItem(slot.itemData.itemSprite, slot.count);
            }
        }

        coinText.text = playerInventory.coinCount.ToString();
    }
}
