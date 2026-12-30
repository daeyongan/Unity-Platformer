using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLoadData : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private PlayerInventory playerInventory;

    private PlayerElement playerElement;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        playerInventory = GetComponent<PlayerInventory>();
        playerElement = GetComponent<PlayerElement>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded; // 씬 로딩이 완료되면 OnSceneLoaded() 함수를 실행하도록 등록하는 것
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        ApplyLoadData();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyLoadData();
    }

    private void ApplyLoadData()
    {
        if (SaveManager.loadedData == null)
        {
            return;
        }

        playerHealth.currentHp = SaveManager.loadedData.playerHp;
        playerInventory.coinCount = SaveManager.loadedData.coinCount;

        // 기존 인벤토리 슬롯 초기화
        for (int i = 0; i < playerInventory.slots.Count; i++)
        {
            playerInventory.slots[i].itemData = null;
            playerInventory.slots[i].count = 0;
            playerInventory.slots[i].isEmpty = true;
        }

        // 저장된 인벤토리 복원
        if (SaveManager.loadedData.inventorySlots != null)
        {
            int slotCount = Mathf.Min(
                playerInventory.slots.Count,
                SaveManager.loadedData.inventorySlots.Count
            );

            for (int i = 0; i < slotCount; i++)
            {
                InventorySlotSaveData slotData =
                    SaveManager.loadedData.inventorySlots[i];

                if (slotData.itemType == ItemType.None || slotData.count <= 0)
                {
                    continue;
                }

                ItemData item = playerInventory.FindItemData(slotData.itemType);

                if (item == null)
                {
                    Debug.LogWarning("아이템 데이터를 찾을 수 없습니다: " + slotData.itemType);
                    continue;
                }

                playerInventory.slots[i].itemData = item;
                playerInventory.slots[i].count = slotData.count;
                playerInventory.slots[i].isEmpty = false;
            }
        }

        // 상점 번개장풍 구매 여부 복원
        playerElement.hasLightning = SaveManager.loadedData.hasLightning;

        // 현재 선택 중인 장풍 계열 복원
        playerElement.useFireLine = SaveManager.loadedData.useFireLine;

        // 전기장풍 장착 상태 복원
        if (SaveManager.loadedData.equippedElectric == true)
        {
            ItemData electricItem = playerInventory.FindItemData(ItemType.ElectricSkill);

            if (electricItem != null)
            {
                playerElement.equippedElectricItem = electricItem;
                playerElement.EquipElectric();
            }
        }
        else
        {
            playerElement.equippedElectricItem = null;
            playerElement.UnequipElectric();
        }

        // 얼음장풍 장착 상태 복원
        if (SaveManager.loadedData.equippedIce == true)
        {
            ItemData iceItem = playerInventory.FindItemData(ItemType.IceSkill);

            if (iceItem != null)
            {
                playerElement.equippedIceItem = iceItem;
                playerElement.EquipIce();
            }
        }
        else
        {
            playerElement.equippedIceItem = null;
            playerElement.UnequipIce();
        }


        transform.position = new Vector3(SaveManager.loadedData.playerX, SaveManager.loadedData.playerY, 
            transform.position.z);

        SaveManager.loadedData = null;
    }
}
// 이 스크립트는 PlayScene의 Player 오브젝트에 붙임. (일회용 전달 상자 개념)
