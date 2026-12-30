using System;
using UnityEngine;

[Serializable] // 이 클래스 안의 내용도 Inspector에서 볼 수 있게 해줘
public class InventorySlot // 슬롯 한 칸의 실제 데이터 // 게임 기능을 실행하는 컴포넌트가 아니라 슬롯 한 칸의 정보를 저장하기 위한 클래스
{
    //public ItemType itemType; // 이 슬롯에 무슨 아이템이 들어있는가?
    //public Sprite itemSprite;
    public ItemData itemData;

    public int count; // 그 아이템이 몇 개 들어있는가?

    public bool isEmpty = true; // 처음엔 아무것도 없으므로
}