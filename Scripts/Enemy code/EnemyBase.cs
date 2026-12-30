using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    private Animator anim;

    public Action OnDead; // 아이템 떨어뜨리는 걸 위해 죽음 신호 (몬스터 사망 알림 목록)
    // 예를 들어 int가 숫자를 담을 수 있는 자료형이면 Action은 실행할 함수들을 담을 수 있는 자료형

    public Action<int> OnHit; // 맞았을 때 다른 스크립트에게 알려주는 신호 (적들이 모두 이 스크립트를 써도 오브젝트가 달라서 맞은 특정 적에게만 적용됨)
    // Action<int> : int값을 하나 전달할 수 있는 호출 목록
    // <bool> 추가한 이유는 스테이지1 보스 장풍 회피를 위해

    public string hitTriggerName = "hit"; // 허수아비는 dummyHit로 바꿔서 사용 // 적 종류마다 다른 피격 트리거 이름을 넣을 수 있음
    public int hitCount = 0; // 맞은 횟수
    public int totalDamage = 0; // 누적 데미지
    public int lastDamage = 0; // 마지막 데미지

    public bool ignoreHit = false; // 특정타이밍엔 피격 자체를 무시하게 하기 위해

    [Header("데미지 숫자 표시")]
    //public GameObject damageTextPrefab;
    public DamageTextPool damageTextPool;
    //private Transform damageTextPos; // 어차피 할당 안할거라 그냥 안보이게

    private AudioSource audioSource;
    [Header("피격 효과음")]
    public AudioClip hitSound1;
    public AudioClip hitSound2;

    void Awake()
    {
        anim = GetComponent<Animator>();

        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        if (damageTextPool == null)
        {
            damageTextPool = FindFirstObjectByType<DamageTextPool>(); // 다른 씬에서도 할당없이 EnemyBase가 실행될 때 DamageTextPool을 자동으로 찾도록
        }
    }

    void PlayHitSound()
    {
        if (audioSource == null)
        {
            return;
        }

        int randomNumber = UnityEngine.Random.Range(0, 2);

        if (randomNumber == 0)
        {
            if (hitSound1 != null)
            {
                audioSource.PlayOneShot(hitSound1);
            }
        }
        else
        {
            if (hitSound2 != null)
            {
                audioSource.PlayOneShot(hitSound2);
            }
        }
    }

    public void TakeHit(int damage)
    {
        if (ignoreHit)
        {
            return;
        }

        PlayHitSound();

        hitCount++; // hitCount : 총 몇번 맞았는지
        lastDamage = damage; // 이번에 받은 데미지
        totalDamage += damage; // 지금까지 총 데미지

        Debug.Log(gameObject.name + "피격");
        Debug.Log("맞은 횟수 : " + hitCount);
        Debug.Log("이번 데미지 : " + lastDamage);
        Debug.Log("누적 데미지 : " + totalDamage);

        //OnHit?.Invoke(damage); // Stage1Boss 에게 데미지 전달 // 1. 아래와 거의 같은 의미
        if (OnHit != null) // 2. 위와 거의 같은 의미
        {
            OnHit(damage); // OnHit에 등록된 함수가 있으면 damage 값을 넣어서 실행하라
        }

        if (damageTextPool != null)
        {
            Vector3 spawnPos = transform.position + Vector3.up * 1.5f;

            //if (damageTextPos != null) // 어차피 할당 안할거라 주석처리
            //{
            //    spawnPos = damageTextPos.position; // 텍스트 기본 생성 위치 : 적 위치 + 위로 1.5 만큼
            //}

            //GameObject obj = Instantiate(damageTextPrefab, spawnPos, Quaternion.identity); // 데미지 숫자 프리팹 생성
            //// damageTextPrifab을 spawnPos 위치에 회전 없이 생성

            GameObject obj = damageTextPool.GetDamageText(spawnPos); // 새로 생성하지 않고 풀에서 가져오기
            //함수가 return으로 돌려준 결과를 obj에 저장
            // GameObject obj = damageTexts[0]; // 개념을 설명하기 위한 예시이고 이렇게 생각 가능

            DamageText damageText = obj.GetComponent<DamageText>(); // 방금 생성한 오브젝트에서 DamageText 스크립트를 가져옴.
            if (damageText != null)
            {
                damageText.SetDamage(damage); // 이번 데미지 값을 넣어줌 (예를 들어 damage가 10이면 화면에 10표시)
            }
        }

        if (anim != null && ignoreHit == false) // ignoreHit == false를 추가함으로 보스가 죽은 이후 피격 애니 신호 보내지 않음
        {
            anim.ResetTrigger(hitTriggerName); // 혹시 남아있는 hit 신호를 한번 정리
            anim.SetTrigger(hitTriggerName); // 새 hit 신호를 다시 넣기
        }
    }

    public void ResetDamageInfo()
    {
        hitCount = 0;
        totalDamage = 0;
        lastDamage = 0;
    }

    public void Dead() // 죽었다는 신호만 보내고 그 신호를 누가 받아서 뭘 할지는 EnemyBase스크립트 입장에선 모름
    {
        ignoreHit = true; // 사망 이후 모든 피격 무시

        if (OnDead != null)
        {
            OnDead();
        }
    }
}
