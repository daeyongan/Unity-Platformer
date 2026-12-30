
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ElementEquipmentUI : MonoBehaviour
{
    public PlayerElement playerElement;

    [Header("장착 아이템 이미지")]
    public Image electricItemImage;
    public Image iceItemImage;

    [Header("현재 활성 속성 표시")]
    public GameObject fireActiveImage;
    public GameObject waterActiveImage;

    void Update()
    {
        UpdateEquipmentUI();
    }

    void UpdateEquipmentUI()
    {
        if (playerElement == null)
        {
            return;
        }

        // 현재 사용하는 장풍 계열 표시
        if (playerElement.useFireLine == true)
        {
            fireActiveImage.SetActive(true);
            waterActiveImage.SetActive(false);
        }
        else
        {
            fireActiveImage.SetActive(false);
            waterActiveImage.SetActive(true);
        }

        // 전기장풍 장착 여부에 따른 이미지 표시
        if (playerElement.fireLineElement == PlayerElement.SpecialElement.Electric)
        {
            electricItemImage.gameObject.SetActive(true);
        }
        else
        {
            electricItemImage.gameObject.SetActive(false);
        }

        // 얼음장풍 장착 여부에 따른 이미지 표시
        if (playerElement.waterLineElement == PlayerElement.SpecialElement.Ice)
        {
            iceItemImage.gameObject.SetActive(true);
        }
        else
        {
            iceItemImage.gameObject.SetActive(false);
        }
    }
}