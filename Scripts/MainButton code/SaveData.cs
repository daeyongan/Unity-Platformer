using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventorySlotSaveData // 슬롯 하나의 저장 정보
{
    public ItemType itemType;
    public int count;
}

[System.Serializable] // 이 클래스의 내용을 저장할 수 있도록 해줘.
public class SaveData // 저장할 데이터들이 어떤 종류로 구성되어 있는지를 정의하고, 실제 저장할 값들을 한꺼번에 담아두기 위한 클래스
{
    public string sceneName;

    public int playerHp;
    public int playerMp;

    public int coinCount;

    public bool equippedElectric; // 장풍 장착 상태 저장
    public bool equippedIce;

    public bool useFireLine; // 현재 선택 중인 장풍 계열 저장

    public bool hasLightning; // 상점 번개장풍 구매 여부 저장

    public float playerX;
    public float playerY;

    public string saveDate; // 저장 날짜 및 시간

    public List<InventorySlotSaveData> inventorySlots = new List<InventorySlotSaveData>();
}

// SaveData는 상자, SaveManager는 상자를 포장하고 꺼내는 사람, save1.json은 창고에 실제로 보관된 포장된 상자
