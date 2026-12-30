using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static MaterialItem;

public class MaterialItem : MonoBehaviour
{
    //public ItemType itemType;
    //public Sprite itemSprite; // 이 두줄 대신 밑의 한줄을 씀
    public ItemData itemData;

    private bool canPickup = false;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Invoke("EnablePickup", 0.5f); // 아이템 떨어진지 0.5초 지나고 먹기 가능
    }

    private void EnablePickup()
    {
        canPickup = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground")) // 바닥은 canPickup과 상관없이 감지 // if (other.tag = "Ground") 이것과 같다
        {
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0f;
            return;
        }

        if (canPickup == false) // 플레이어가 먹는 것만 0.5초 동안 막음.
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();

            if (inventory == null)
            {
                return;
            }

            if (itemData.itemType == ItemType.Coin)
            {
                inventory.AddCoin(1);

                Debug.Log("코인 획득");

                Destroy(gameObject);
            }
            else
            {
                bool addSuccess = inventory.AddItem(itemData, 1); // 앞으로 enum ItemType에 아이템이 늘어나도 MaterialItem에 else if를 계속 추가할 필요X

                if (addSuccess == true)
                {
                    Debug.Log("아이템 획득");

                    Destroy(gameObject);
                }
            }
        }
    }
}
