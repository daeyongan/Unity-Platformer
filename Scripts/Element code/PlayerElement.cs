using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerElement : MonoBehaviour
{
    public enum SpecialElement
    {
        Fire, Water, Electric, Ice
    }

    public SpecialElement fireLineElement = SpecialElement.Fire; // # 현재 불 계열 장풍의 속성이 무엇인가?
    public SpecialElement waterLineElement = SpecialElement.Water;

    [Header("장착한 속성 아이템")]

    [SerializeReference]
    public ItemData equippedElectricItem; // 불 계열 슬롯에 장착된 전기장풍 아이템 정보 // # 전기장풍 아이템을 장착했는가? 어떤 아이템인가?
    
     [SerializeReference]
    public ItemData equippedIceItem; // 물 계열 슬롯에 장착된 얼음장풍 아이템 정보

    public bool useFireLine = true;

    public bool hasLightning = false; // 상점 번개장풍 구매 여부

    //public SpecialElement CurrentElement
    //{
    //    get // 누군가 이 값을 읽으려고 할 때 실행되는 코드  (만약 일반 변수였다면 매번 값을 갱신해야 하지만, get을 사용하면 현재 상태를 기준으로 항상 최신 값을 계산해서 반환)
    //    {
    //        if (useFireLine)
    //        {
    //            return fireLineElement;
    //        }
    //        else
    //        {
    //            return waterLineElement;
    //        }
    //    }
    //}
    public SpecialElement CurrentElement() // 위는 get방식이고 이건 함수방식
    {
        if (useFireLine)
        {
            return fireLineElement;
        }
        else
        {
            return waterLineElement;
        }
    }

    void Awake()
    {
        // 전기장풍과 얼음장풍을 장착하지 않은 상태로 시작
        equippedElectricItem = null; // 전기장풍 장착 정보를 비움 (이미 장착하고 있다는 오류 때문에)
        equippedIceItem = null; // 얼음장풍 장착 정보도 비움 (이미 장착하고 있다는 오류 때문에)

        // 실제 장풍 속성도 기본 불장풍과 물장풍으로 시작
        fireLineElement = SpecialElement.Fire;
        waterLineElement = SpecialElement.Water; // 각 계열의 속성을 기본값으로 되돌림 (따라서 게임실행하면 시작값이 전기,얼음장풍은 null 로 시작)
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            useFireLine = !useFireLine;
            Debug.Log("현재 장풍 속성 : " + CurrentElement());
        }
    }

    //public void UpgradeFireToElectric() // 영구적인 업그레이드 대신 아래와 같은 탈부착 형식으로 바꿈.
    //{
    //    fireLineElement = SpecialElement.Electric;
    //}
    public void EquipElectric()
    {
        fireLineElement = SpecialElement.Electric;
    }

    public void UnequipElectric()
    {
        fireLineElement = SpecialElement.Fire;
    }

    //public void UpgradeWaterToIce()
    //{
    //    waterLineElement = SpecialElement.Ice;
    //}
    public void EquipIce()
    {
        waterLineElement = SpecialElement.Ice;
    }

    public void UnequipIce()
    {
        waterLineElement = SpecialElement.Water;
    }
}
