using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class SaveSlotUI : MonoBehaviour, IPointerClickHandler
{
    public GamePauseMenu gamePauseMenu;
    public int slotNumber;

    public SaveManager saveManager;
    public TMP_Text saveDateText;

    public void OnEnable()
    {
        UpdateSaveData();
    }

    public void UpdateSaveData()
    {
        //SaveData data = saveManager.LoadGame(slotNumber);
        SaveData data = saveManager.GetSaveData(slotNumber); // 위를 이렇게 변경

        if (data != null)
        {
            saveDateText.text = data.saveDate;
        }
        else
        {
            saveDateText.text = "비어 있는 슬롯";
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        gamePauseMenu.SelectSlot(slotNumber);

        if (eventData.clickCount == 2)
        {
            gamePauseMenu.SaveSlotButton(slotNumber);
        }
    }
}
