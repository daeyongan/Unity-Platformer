using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShopUI : MonoBehaviour
{
    public GameObject hpPotionSelectImage;
    public GameObject lightningSelectImage;

    public ShopNPC shopNPC; // 인스펙터창 연결

    [Header("구매 확인창")]
    public GameObject buyConfirmPanel;
    public TMP_Text itemNameText;
    public TMP_InputField amountInput;

    public int hpPotionPrice = 1; // HP포션 하나의 가격
    public TMP_Text totalPriceText;

    [Header("HP 포션 구매")]
    public PlayerInventory playerInventory;
    public ItemData hpPotionItemData; // Item Type = Healthpotion, Item Sprite = HP포션 이미지, Can Use = true, Heal Amount = 30 같은 정보를 가지고 있음.
    // 이게 필요한 이유는 AddItem(ItemData itemData, int amount) 이라 PlayerInventory에게 단순히 "HP포션 3개 줘" 라고 할 수 없음.
    // 정확히는 "이 ItemData를 가진 아이템을 3개 줘" 라고 해야함. 그래서 나중에 상점에서 playerInventory.AddItem(hpPotionItemData, 3); 이라고 할 거라서

    [Header("번개장풍 구매")]
    public PlayerElement playerElement;
    public int lightningPrice = 100;
    public ItemData lightningItemData;

    private int selectedIndex = 0;
    private bool isBuyConfirmOpen = false;

    void OnEnable() // 해당 오브젝트가 비활성화 → 활성화될 때 실행됨
    {
        selectedIndex = 0; // 현재 몇 번째 상품을 선택하고 있는지 숫자로 기억하는 변수

        isBuyConfirmOpen = false;

        buyConfirmPanel.SetActive(false);

        UpdateSelection();
    }

    void Update()
    {
        if (isBuyConfirmOpen) // 구매 확인창이 열려있을 때
        {
            if (Input.GetKeyDown(KeyCode.Escape)) // ESC
            {
                CancelButton();
            }

            if (Input.GetKeyDown(KeyCode.Return)) // Enter
            {
                ConfirmButton();
            }

            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape)) // 구매 확인창이 닫혀있고, 상점 화면에 있을 때
        {
            shopNPC.CloseShop();
            return;
        }

        if (Input.GetKeyDown(KeyCode.DownArrow)) // 구매 확인창이 닫혀있을 때
        {
            selectedIndex++;

            if (selectedIndex > 1)
            {
                selectedIndex = 0;
            }

            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            selectedIndex--;

            if (selectedIndex < 0)
            {
                selectedIndex = 1;
            }

            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            OpenBuyConfirm();
        }
    }

    public void SelectItem(int index) // 다른 스크립트인 ShopItemUI가 클릭을 감지하므로
    {
        if (isBuyConfirmOpen)
        {
            return;
        }

        selectedIndex = index;

        UpdateSelection();
    }


    void UpdateSelection()
    {
        if (selectedIndex == 0)
        {
            hpPotionSelectImage.SetActive(true);
            lightningSelectImage.SetActive(false);
        }
        else if (selectedIndex == 1)
        {
            hpPotionSelectImage.SetActive(false);
            lightningSelectImage.SetActive(true);
        }
    }

    public void OpenBuyConfirm()
    {
        if (selectedIndex == 0)
        {
            isBuyConfirmOpen = true;

            buyConfirmPanel.SetActive(true);

            itemNameText.text = "HP 포션을 구매하시겠습니까?";

            amountInput.gameObject.SetActive(true); // HP포션일 때 수량 입력창을 표시

            amountInput.text = "1";

            UpdateTotalPrice(); // 총 가격 계산

            amountInput.Select(); // AmountInput을 현재 선택된 UI로 만들어라
            amountInput.ActivateInputField(); // 선택한 AmountInput에 키보드로 글자를 입력할 수 있도록 활성화해라
        }
        else if (selectedIndex == 1)
        {
            itemNameText.text = "번개 장풍을 구매하시겠습니까?";

            //amountInput.gameObject.SetActive(false); // 번개장풍일 때 수량 입력창을 숨김.

            BuyLightning();

            totalPriceText.text = "총 가격 : " + lightningPrice + " 코인";
        }

        //amountInput.text = "1"; // 번개장풍엔 수량입력이 필요없기 때문에 지움
    }

    public void ShopConfirmButton()
    {
        OpenBuyConfirm();
    }

    public void UpdateTotalPrice()
    {
        int amount; // 구매 수량을 저장할 숫자 변수

        // int.TryParse("3", out amount); : "3"을 숫자로 바꿔보고, 성공하면 그 숫자를 amount에 넣어줘.
        if (int.TryParse(amountInput.text, out amount)) // amountInput 은 TMP_InputField 이므로 amountInput.text 를 통해 가져오는 건 숫자가 아니라 문자. 이걸 실제 숫자로 바꿔주는게 TryParse
        {
            int totalPrice = hpPotionPrice * amount;

            totalPriceText.text = "총 가격 : " + totalPrice + " 코인";
        }
    }

    void BuyHpPotion()
    {
        int amount;

        if (int.TryParse(amountInput.text, out amount))
        {
            if (amount <= 0)
            {
                return;
            }

            int totalPrice = hpPotionPrice * amount;

            if (playerInventory.coinCount < totalPrice)
            {
                Debug.Log("코인이 부족합니다.");
                return;
            }

            bool addSuccess = playerInventory.AddItem(hpPotionItemData, amount);

            if (addSuccess == false)
            {
                Debug.Log("인벤토리가 가득 찼습니다.");
                return;
            }

            playerInventory.coinCount -= totalPrice;

            Debug.Log("HP 포션 " + amount + "개 구매 완료");
            Debug.Log("남은 코인 : " + playerInventory.coinCount);

            CancelButton();
        }
    }

    void BuyLightning()
    {
        // 이미 구매했다면 다시 구매하지 못함
        if (playerElement.hasLightning == true)
        {
            Debug.Log("이미 번개장풍을 구매했습니다.");
            return;
        }

        // 코인이 부족하면 구매 불가능
        if (playerInventory.coinCount < lightningPrice)
        {
            Debug.Log("코인이 부족합니다.");
            return;
        }

        // 인벤토리에 번개장풍 아이템 1개 추가
        bool addSuccess = playerInventory.AddItem(lightningItemData, 1);

        if (addSuccess == false)
        {
            Debug.Log("인벤토리가 가득 찼습니다.");
            return;
        }

        // 코인 차감
        playerInventory.coinCount -= lightningPrice;

        // 번개장풍 구매 완료 기록
        playerElement.hasLightning = true;

        // 기존 장풍 강화 함수 실행
        playerElement.EquipElectric();

        Debug.Log("번개장풍 구매 완료");
        Debug.Log("남은 코인 : " + playerInventory.coinCount);
    }

    public void ConfirmButton()
    {
        if (selectedIndex == 0)
        {
            BuyHpPotion();
        }
    }

    public void CancelButton()
    {
        buyConfirmPanel.SetActive(false);

        isBuyConfirmOpen = false;
    }
}
