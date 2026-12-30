using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DamageText : MonoBehaviour
{
    TextMeshPro text; // 월드 공간에 떠 있는 TMP 텍스트 (예를 들어 적 머리 위에 5, 10 데미지 숫자가 떠오름)

    public float moveSpeed = 1f;
    public float destroyTime = 0.7f;

    private float timer;

    void Awake()
    {
        text = GetComponent<TextMeshPro>();
    }

    void OnEnable()
    {
        timer = 0f; // 데미지 텍스트를 다시 사용할 때 시간 초기화
    }


    public void SetDamage(int damage)
    {
        Debug.Log("SetDamage 실행됨 : " + damage);
        text.text = damage.ToString();
    }

    void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime; // 데미지 텍스트 위로 이동

        timer += Time.deltaTime; // 사용 시간 누적

        if (timer >= destroyTime) // 일정 시간이 지나면 삭제 대신 비활성화
        {
            gameObject.SetActive(false);
        }

    }

    //void Start()
    //{
    //    Destroy(gameObject, destroyTime);
    //}
}
