using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems; // 마우스 클릭

// IBeginDragHandler : 마우스로 드래그를 시작했을 때,  IEndDragHandler : 드래그를 끝냈을 때, IDropHandler : 무언가를 드래그 하다가 이 UI 위에 놓았을 때
public class SlotUI : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IDropHandler, IEndDragHandler // 화면에 보이는 슬롯 한 칸을 관리 // 'Input.GetMouseButton = 마우스 버튼 자체가 눌렸나?' 'IPointerClickHandler = 이 UI 오브젝트가 클릭됐나?'
{
    public Image itemImage;
    public TextMeshProUGUI countText;

    public Image dragItemImage; // 드래그 잔상 관련 (해당 오브젝트 유니티 내에서 할당 해야함)
    public bool isDragging = false; // 드래그 중 이미지 안보이게 관련

    public PlayerInventory playerInventory;
    public int slotIndex; // 이 SlotUI 자신의 슬롯 변수

    private static int dragStartIndex = -1; // 어느 슬롯에서 드래그를 시작했는지 기억하는 변수
    // Slot1에서 드래그를 시작하면 : dragStartIndex = 0  ,  Slot3에서 시작하면 : dragStartIndex = 2
    // Slot마다 각각 별개의 SlotUI가 붙어 있는데 static을 사용하면 모든 SlotUI들이 하나의 dragStartIndex를 공유함 (다른 Slot의 OnDrop으로 이동해도 dragStartIndex를 공유하기 위해서)

    public PlayerElement playerElement;

    public void SetItem(Sprite itemSprite, int count) // 아이템이 있으면 그림과 개수를 보여준다.
    {
        itemImage.sprite = itemSprite;
        countText.text = count.ToString();

        itemImage.gameObject.SetActive(true);
        countText.gameObject.SetActive(true);
    }

    public void ClearSlot() // 아이템이 없으면 그림과 개수를 숨긴다.
    {
        itemImage.gameObject.SetActive(false);
        countText.gameObject.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData) // 클릭 됐을 때 실행하는 함수
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (eventData.clickCount == 2) // eventData 에는 방금 발생한 마우스 클릭에 대한 정보가 들어있음. eventData.clickCount 는 연속 클릭 횟수
        {
            playerInventory.UseItem(slotIndex); // 이렇게 하면 더블클릭과 숫자키가 모두 동일한 UseItem() 함수를 사용하므로 중복 코드가 줄음
        }
    }

    public void OnBeginDrag(PointerEventData eventData) //드래그 시작 함수 // IBeginDragHandler 관련
    {
        if (itemImage.gameObject.activeSelf == false) // (드래그 잔상 관련)빈슬롯에 드래그하면 dragStartIndex = slotIndex; 실행되는 것 막기
        {
            dragStartIndex = -1;
            return;
        }

        dragStartIndex = slotIndex;
        // 이것 때문에 예를 들어 Slot1에서 드래그를 시작하면 : dragStartIndex = 0
        // Slot4에서 시작하면 : dragStartIndex = 3

        isDragging = true; // (드래그 중 이미지 안보이게 관련)

        if (itemImage.gameObject.activeSelf == true)
        {
            dragItemImage.sprite = itemImage.sprite;
            dragItemImage.gameObject.SetActive(true);
            dragItemImage.transform.position = eventData.position;
        }
        // 원래 ItemImage1을 움직이는 게 아니라 그림(Sprite)만 복사한다는 것 (드래그 잔상 관련)
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("드래그 중");

        if (dragItemImage.gameObject.activeSelf == true) // (드래그 잔상 관련)
        {
            dragItemImage.transform.position = eventData.position; // eventData.position : 현재 마우스 포인터의 화면상 위치
        }
    }

    // 예를 들어 Slot1에서 시작해서 Slot3 위에서 놓았으면 OnBeginDrag() 과 OnDrop()은 서로 다른 SlotUI 오브젝트에서 실행
    public void OnDrop(PointerEventData eventData)// OnBeginDrag() 은 시작한 Slot1의 SlotUI에서 실행. OnDrop() 은 도착한 Slot3의 SlotUI에서 실행
    {
        if (dragStartIndex == -1)
        {
            return;
        }

        playerInventory.SwapSlot(dragStartIndex, slotIndex); // 이 코드가 PlayerInventory의 SwapSlot함수를 실행시키면서 두 스크립트가 연결됨
        // SlotUI : 마우스 드래그를 감지. 몇 번 슬롯에서 시작했는지 알아냄. 몇 번 슬롯에 놓았는지 알아냄.
        // PlayerInventory : 실제 slots 데이터를 가지고 있음. 전달받은 두 슬롯을 실제로 교환함.
    }

    public void OnEndDrag(PointerEventData eventData) // 드래그가 끝나면 초기화
    {
        dragStartIndex = -1; // 지금 드래그 하고 있는 슬롯이 없다

        isDragging = false; // (드래그 중 이미지 안보이게 관련)

        dragItemImage.gameObject.SetActive(false); // (드래그 잔상 관련)
    }
}
