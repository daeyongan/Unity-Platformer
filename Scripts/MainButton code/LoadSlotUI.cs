using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class LoadSlotUI : MonoBehaviour, IPointerClickHandler
{
    public MainButtonManager mainButtonManager;

    public int slotNumber;

    public SaveManager saveManager;
    public TMP_Text saveDateText;

    private void OnEnable()
    {
        UpdateSaveDate();
    }

    public void UpdateSaveDate()
    {
        SaveData data = saveManager.GetSaveData(slotNumber);

        if (data != null)
        {
            if (!string.IsNullOrEmpty(data.saveDate))
            {
                saveDateText.text = data.saveDate;
            }
            else
            {
                saveDateText.text = "저장 날짜 없음";
            }
        }
        else
        {
            saveDateText.text = "비어 있는 슬롯";
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // 왼쪽 마우스 버튼만 허용
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        // 슬롯 선택
        mainButtonManager.SelectSlot(slotNumber);

        // 더블클릭했다면 게임 불러오기
        if (eventData.clickCount == 2)
        {
            mainButtonManager.LoadSlotButton(slotNumber);
        }
    }
}