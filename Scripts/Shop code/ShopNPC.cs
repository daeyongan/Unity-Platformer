using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopNPC : MonoBehaviour
{
    public GameObject shopPanel;

    private bool isPlayerNear = false;
    private bool isShopOpen = false;

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.F))
        {
            if (isShopOpen == false)
            {
                OpenShop();
            }
            else
            {
                CloseShop();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;

            if (isShopOpen)
            {
                CloseShop();
            }
        }
    }

    void OpenShop() // 나중에 추가 // 첫 번째 상품을 선택한다 // HP포션 칸에 선택 표시를 켠다 // 플레이어의 현재 돈을 표시한다
    {
        shopPanel.SetActive(true);
        isShopOpen = true;
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        isShopOpen = false;
    }

    public bool IsShopOpen()
    {
        return isShopOpen;
    }
}
