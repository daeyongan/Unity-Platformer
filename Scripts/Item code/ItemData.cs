using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] // 이 스크립트가 이렇기 때문에 ShopUI스크립트의 Hp Potion Item Data 안의 내용이 펼쳐짐
public class ItemData // 각 아이템 자체의 정보를 한 덩어리로 묶는 역할
{
    public ItemType itemType;
    public Sprite itemSprite;

    public bool canUse;
    public int healAmount;
}
