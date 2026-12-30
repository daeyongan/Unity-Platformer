using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageTextPool : MonoBehaviour
{
    public GameObject damageTextPrefab;
    public int poolSize = 10;

    private List<GameObject> damageTexts = new List<GameObject>(); // 미리 만들어 놓은 데미지 텍스트들을 저장하는 목록

    private void Awake() // Awake에서 미리 생성
    {
        // 게임 시작 시 데미지 텍스트 10개 미리 생성
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(damageTextPrefab, transform); // 두번째 매개변수 transform은 생성된 오브젝트의 부모를 현재 DamageTextPool 오브젝트로 지정 한다는 뜻

            obj.SetActive(false);

            damageTexts.Add(obj); //** 즉, damageTexts가 DamageText 프리팹과 관련되는 이유는 damageTexts.Add(obj);로 생성된 오브젝트를 저장했기 때문
        }
    }

    public GameObject GetDamageText(Vector3 spawnPos)
    {
        // 사용하지 않는 데미지 텍스트 찾기
        for (int i = 0; i < damageTexts.Count; i++)
        {
            if (!damageTexts[i].activeSelf) // activeSelf : 해당 게임 오브젝트 자체의 활성화 여부 확인 (!가 붙었으므로 비활성화된 데미지 텍스트를 찾는 조건)
            {
                GameObject obj = damageTexts[i]; // #1. 사용 가능한 텍스트를 찾으면 찾아낸 오브젝트를 obj 변수에 저장

                obj.transform.position = spawnPos; // #2. 위치를 지정하고

                obj.SetActive(true); // #3. 활성화 한 뒤

                return obj; // #4. 반환함
            }
        }

        // 10개가 모두 사용 중이라면 새로 하나 생성 (위 for문을 거치긴 하는데 소득없이 나오고 그 다음 이 코드로 옴)
        GameObject newObj = Instantiate(damageTextPrefab, transform);

        damageTexts.Add(newObj);

        newObj.transform.position = spawnPos;
        newObj.SetActive(true);

        return newObj;
    }
}
