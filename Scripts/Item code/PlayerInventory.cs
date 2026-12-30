using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour // 5개의 InventorySlot을 관리
{
    public int coinCount = 0;
    //public int iceMaterialCount = 0;

    public List<InventorySlot> slots = new List<InventorySlot>();
    //public List<ItemData> itemDataList = new List<ItemData>();

    public List<ItemData> itemDataList = new List<ItemData>(); // 기존 주석을 해제하고 Inspector에서 아이템 목록 등록

    [Header("얼음장풍 제작")]
    public ItemData iceSkillItemData; // 제작 성공 시 얻을 얼음장풍 아이템

    private ItemUse itemUse;

    private PlayerElement playerElement;

    private void Awake() // 게임에서 Player가 만들어질 때 슬롯을 준비
    {
        itemUse = GetComponent<ItemUse>();

        playerElement = GetComponent<PlayerElement>();

        slots.Clear(); // 실수로 slots 에 미리 데이터가 들어있거나 오브젝트가 다시 초기화되는 상황을 생각해서 Awake() 에서 먼저 비워둠

        for (int i = 0; i < 5; i++)
        {
            slots.Add(new InventorySlot()); // 새로운 빈 InventorySlot 하나를 만들어서 slots에 추가한다.
            // new InventorySlot() : 새로운 InventorySlot 하나 만들어라.
            // slot.Add(...) : 그 새 슬롯을 slots 의 List에 넣어라
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            UseItem(0);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            UseItem(1);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            UseItem(2);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            UseItem(3);
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            UseItem(4);
        }
    }

    public void UseItem(int slotIndex)
    {
        InventorySlot slot = slots[slotIndex]; // slot 을 InventorySlot 하나를 가리키는 변수로 만듦
        // InventorySlot slot : slot의 자료형

        if (slot.isEmpty == true)
        {
            return;
        }

        if (slot.itemData == null)
        {
            return;
        }

        // 얼음장풍 재료를 사용했다면 제작 시도
        if (slot.itemData.itemType == ItemType.IceMaterial)
        {
            CraftIceSkill(slotIndex);
            return;
        }

        // 전기장풍 또는 얼음장풍 아이템이면 장착
        if (slot.itemData.itemType == ItemType.ElectricSkill || slot.itemData.itemType == ItemType.IceSkill)
        {
            EquipElementItem(slotIndex);
            return;
        }

        if (itemUse == null)
        {
            return;
        }

        bool useSuccess = itemUse.Use(slot.itemData); // ItemUse야. 이 아이템 한번 사용해봐.

        if (useSuccess == false)
        {
            return;
        }

        //if (slot.itemData.itemType == ItemType.IceMaterial)
        //{
        //    Debug.Log("IceMaterial은 사용할 수 없는 재료 아이템입니다.");
        //    return;
        //}
        //if (slot.itemData.canUse == false)
        //{
        //    Debug.Log("사용할 수 없는 아이템입니다.");
        //    return;
        //}

        //Debug.Log(slot.itemData.itemType + " 사용");

        slot.count -= 1;

        if (slot.count <= 0)
        {
            //slot.itemType = ItemType.None;
            //slot.itemSprite = null;
            slot.itemData = null;
            slot.count = 0;
            slot.isEmpty = true;
        }
    }

    public void CraftIceSkill(int slotIndex) // 얼음장풍 재료로 확률 제작 함수
    {
        InventorySlot slot = slots[slotIndex];

        // 1. 얼음장풍 재료가 10개 미만이면 제작 불가능
        if (slot.count < 10)
        {
            Debug.Log("얼음장풍 재료가 10개 이상 필요합니다.");
            return;
        }

        // 2. 인벤토리에 빈 슬롯이 있는지 확인
        bool hasEmptySlot = false;

        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].isEmpty == true)
            {
                hasEmptySlot = true;
                break;
            }
        }

        // 빈 슬롯이 없다면 제작 불가능
        if (hasEmptySlot == false)
        {
            Debug.Log("인벤토리가 가득 차서 얼음장풍을 제작할 수 없습니다.");
            return;
        }

        // 3. 재료 10개 소비
        slot.count -= 10;

        if (slot.count <= 0)
        {
            slot.itemData = null;
            slot.count = 0;
            slot.isEmpty = true;
        }

        // 4. 1~100 사이의 숫자 하나를 무작위로 선택
        int chance = Random.Range(1, 101);

        // 5. 5% 확률로 제작 성공
        if (chance <= 5)
        {
            bool addSuccess = AddItem(iceSkillItemData, 1);

            if (addSuccess == true)
            {
                Debug.Log("얼음장풍 제작 성공!");
            }
        }
        else
        {
            Debug.Log("얼음장풍 제작 실패! 재료 10개가 사라졌습니다.");
        }
    }
    public void AddCoin(int amount)
    {
        coinCount += amount;

        Debug.Log("현재 코인 : " + coinCount);
    }

    // bool형으로 바꾼 이유는 인벤토리창이 가득 찼을 때 떨어진 아이템을 더 이상 못먹게 하는 코드를 만들기 위해
    public bool AddItem(ItemData itemData, int amount) //(ItemType itemType, Sprite itemSprite, int amount)
    {
        // 이미 같은 아이템이 들어있는 슬롯을 찾음
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].isEmpty == false && slots[i].itemData.itemType == itemData.itemType)
            {
                slots[i].count += amount;

                Debug.Log(itemData.itemType + " 개수 : " + slots[i].count);
                return true;
            }
        }

        // 같은 아이템이 없었다면 빈 슬롯을 찾음
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].isEmpty == true)
            {
                //slots[i].itemType = itemType;
                //slots[i].itemSprite = itemSprite;
                slots[i].itemData = itemData;
                slots[i].count = amount;
                slots[i].isEmpty = false;

                Debug.Log(itemData.itemType + " 새 슬롯에 추가");
                return true;
            }
        }

        Debug.Log("인벤토리 슬롯이 가득 찼습니다.");

        return false;
    }

    public void SwapSlot(int firstIndex, int secondIndex)
    {
        InventorySlot tempSlot = slots[firstIndex];

        slots[firstIndex] = slots[secondIndex];

        slots[secondIndex] = tempSlot;
    }

    public void EquipElementItem(int slotIndex) // 장착 함수
    {
        if (playerElement == null)
        {
            Debug.LogError("PlayerElement를 찾을 수 없습니다.");
            return;
        }

        InventorySlot slot = slots[slotIndex];

        if (slot.isEmpty == true)
        {
            return;
        }

        ItemData item = slot.itemData;

        // 전기장풍 장착
        if (item.itemType == ItemType.ElectricSkill)
        {
            if (playerElement.equippedElectricItem != null)
            {
                Debug.Log("이미 전기장풍을 장착하고 있습니다.");
                return;
            }
            playerElement.equippedElectricItem = item; // 아이템을 기억
            playerElement.EquipElectric(); // 실제 장풍 속성 변경
        }
        // 얼음장풍 장착
        else if (item.itemType == ItemType.IceSkill)
        {
            if (playerElement.equippedIceItem != null)
            {
                Debug.Log("이미 얼음장풍을 장착하고 있습니다.");
                return;
            }

            playerElement.equippedIceItem = item;
            playerElement.EquipIce();
        }
        else
        {
            return;
        }

        slot.count--; // 장착한 아이템 1개를 인벤토리에서 제거

        if (slot.count <= 0)
        {
            slot.itemData = null;
            slot.count = 0;
            slot.isEmpty = true;
        }

        Debug.Log("속성 장풍 장착 완료");
    }

    public void UnequipElementItem(bool isFireSlot) // 장착해제 함수
    {
        ItemData item;

        if (isFireSlot == true)
        {
            item = playerElement.equippedElectricItem;
        }
        else
        {
            item = playerElement.equippedIceItem;
        }

        if (item == null)
        {
            return;
        }

        bool addSuccess = AddItem(item, 1); // 인벤토리에 다시 추가할 수 있는지 확인

        if (addSuccess == false)
        {
            Debug.Log("인벤토리가 가득 차서 장착을 해제할 수 없습니다.");
            return;
        }

        // 아이템 반환에 성공한 경우에만 장착 해제
        if (isFireSlot == true)
        {
            playerElement.equippedElectricItem = null;
            playerElement.UnequipElectric();
        }
        else
        {
            playerElement.equippedIceItem = null;
            playerElement.UnequipIce();
        }

        Debug.Log("속성 장풍 장착 해제 완료");
    }

    public ItemData FindItemData(ItemType itemType) //ItemType에 해당하는 ItemData 찾기
    {
        for (int i = 0; i < itemDataList.Count; i++)
        {
            if (itemDataList[i].itemType == itemType)
            {
                return itemDataList[i];
            }
        }

        return null;
    }

    //public Sprite GetItemSprite(ItemType itemType)
    //{
    //    for (int i = 0; i < itemDataList.Count; i++)
    //    {
    //        if (itemDataList[i].itemType == itemType)
    //        {
    //            return itemDataList[i].itemSprite;
    //        }
    //    }

    //    return null;
    //}

    //public void AddIceMaterial(int amount) // 이걸 지운 이유는 이제부터 IceMaterial의 개수를 iceMaterialCount 라는 변수에 저장하는게 아니라 슬롯 안에 저장할 것이기 때문
    //{
    //    iceMaterialCount += amount;

    //    Debug.Log("현재 Ice 재료 : " + iceMaterialCount);
    //}
}