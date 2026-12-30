using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShopItemUI : MonoBehaviour, IPointerClickHandler // 각 상품칸에 붙일 스크립트
{
    public ShopUI shopUI;
    public int itemIndex; // 이 상품은 몇 번째 상품인가?

    public void OnPointerClick(PointerEventData eventData)
    {
        shopUI.SelectItem(itemIndex);

        if (eventData.clickCount == 2)
        {
            shopUI.OpenBuyConfirm();
        }
    }
}
