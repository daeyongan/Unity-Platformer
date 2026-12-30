using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemUse : MonoBehaviour
{
    private PlayerHealth playerHealth;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    public bool Use(ItemData itemData) // 이 함수에는 사용하려는 아이템의 ItemData를 넣어줌
    {
        if (itemData == null)
        {
            return false;
        }

        if (itemData.canUse == false)
        {
            Debug.Log("사용할 수 없는 아이템입니다.");
            return false;
        }

        if (itemData.itemType == ItemType.Healthpotion) // 아이템 효과를 PlayerInventory에서는 분리했지만, ItemUse가 아이템 종류를 보고 효과를 골라주는 단계
        {
            if (playerHealth != null)
            {
                return playerHealth.Heal(itemData.healAmount);
            }
        }

        return false;
    }
}
