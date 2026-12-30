using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public Transform player;
    public PlayerInventory playerInventory;
    public PlayerElement playerElement;

    public static SaveData loadedData; // 이어하기를 눌렀을 때 읽어온 데이터를 잠시 보관
    // static 때문에 씬의 GameObject에 붙어 있는 일반적인 변수와 달리 이 값은 씬을 바꾼다고 단순히 사라지는 값이 아님

    public void SaveGame(int slotNumber)
    {
        if (playerInventory == null) // 현재 씬에 존재하는 PlayerInventory 찾기
        {
            playerInventory = FindFirstObjectByType<PlayerInventory>();
        }

        if (playerElement == null) //  PlayerElement 찾기
        {
            playerElement = FindFirstObjectByType<PlayerElement>();
        }


        if (playerInventory == null) // 찾지 못했다면 저장 중단
        {
            Debug.LogError("PlayerInventory를 찾을 수 없습니다.");
            return;
        }

        SaveData data = new SaveData(); // 새로운 저장 상자 하나 만듦

        //data.sceneName = SceneManager.GetActiveScene().name; // 현재 정보를 상자에 집어넣음. 현재 씬 이름을 저장
        //data.playerX = player.position.x; // 현재 플레이어 위치를 저장
        //data.playerY = player.position.y;

        if (SceneManager.GetActiveScene().name == "Stage1Boss")
        {
            data.sceneName = "VillageScene";

            data.playerX = 0f;
            data.playerY = 1f;
        }
        else
        {
            data.sceneName = SceneManager.GetActiveScene().name;

            data.playerX = player.position.x;
            data.playerY = player.position.y;
        }

        data.playerHp = playerHealth.currentHp; // 현재 플레이어 HP를 저장
        data.coinCount = playerInventory.coinCount; // 현재 코인 개수를 저장

        // 전기장풍을 장착했는지 저장
        data.equippedElectric = playerElement.equippedElectricItem != null;

        // 얼음장풍을 장착했는지 저장
        data.equippedIce = playerElement.equippedIceItem != null;

        // 현재 선택 중인 장풍 계열 저장
        data.useFireLine = playerElement.useFireLine;

        // 상점 번개장풍 구매 여부 저장
        data.hasLightning = playerElement.hasLightning;

        for (int i = 0; i < playerInventory.slots.Count; i++) // 인벤토리 슬롯 5칸 저장
        {
            InventorySlot slot = playerInventory.slots[i];

            InventorySlotSaveData slotData = new InventorySlotSaveData();

            if (slot.isEmpty == false && slot.itemData != null)
            {
                slotData.itemType = slot.itemData.itemType;
                slotData.count = slot.count;
            }
            else
            {
                slotData.itemType = ItemType.None;
                slotData.count = 0;
            }

            data.inventorySlots.Add(slotData);
        }

        data.saveDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm"); // DateTime.Now 현재 컴퓨터의 날짜와 시간을 가져오는 기능

        string json = JsonUtility.ToJson(data, true); // 지금까지 만든 data를 JSON 이라는 글자 형태로 변환

        string path = Application.persistentDataPath + "/save" + slotNumber + ".json"; // 어디에 저장할 것인지 결정 ( ex) SaveGame(3)을 하면 최종 경로가 /save3.json이 됨 )
        //(Application.persistentDataPath는 Unity가 제공하는 게임 저장파일을 넣기 적절한 폴더 위치, 그리고 그 폴더 안에 save.json 이라는 파일을 만들겠다는 뜻)

        File.WriteAllText(path, json); // 실제 저장 (path 위치에 json 내용을 파일로 써라)

        Debug.Log("게임 저장 완료"); 
    }
    
    public SaveData LoadGame(int slotNumber)
    {
        string path = Application.persistentDataPath + "/save" + slotNumber + ".json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);

            SaveData data = JsonUtility.FromJson<SaveData>(json);

            loadedData = data; // 씬이 바뀐 뒤에도 사용할 수 있도록 잠시 보관

            return data;
        }

        return null;
    }

    // 저장할 때는 JsonUtility.ToJson() 을 사용. 즉 SaveData → JSON 으로 바꿈.
    // 불러올 때는 JsonUtility.FromJson<SaveData>() 을 사용. 즉 JSON → SaveData 로 되돌림.

    public bool HasSaveData(int slotNumber)
    {
        string path = Application.persistentDataPath + "/save" + slotNumber + ".json";

        return File.Exists(path); // File.Exists(path)는 이 위치에 파일이 존재하는가?
    }

    public SaveData GetSaveData(int slotNumber)
    {
        string path = Application.persistentDataPath + "/save" + slotNumber + ".json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);

            SaveData data = JsonUtility.FromJson<SaveData>(json);

            return data;
        }

        return null;
    }
}
