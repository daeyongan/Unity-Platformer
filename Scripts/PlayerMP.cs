using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMP : MonoBehaviour
{
    public int maxMp = 100;
    public int currentMp;

    [Header("MP 회복")]
    public int normalHitGain = 5; // 지상공격 적중 시 회복량
    public int jumpAttackHitGain = 10; // 점프공격 적중 시 회복량
    public int naturalGain = 1; // 자연 회복량
    public float naturalGainTime = 1f; // 몇 초 마다 자연 회복할지

    [Header("MP 소모")]
    public int specialCost = 10;
    public int superSpecialCost = 70;

    private float naturalTimer;

    void Awake()
    {
        currentMp = maxMp;
    }

    // Update is called once per frame
    void Update()
    {
        naturalTimer += Time.deltaTime;

        if (naturalTimer >= naturalGainTime) // 누적 시간이 naturalGainTime 이상이 되면? 타이머 초기화, MP 자연 회복
        {
            naturalTimer = 0f;
            GainMP(naturalGain);
        }
    }

    public void GainMP(int amount)
    {
        currentMp += amount;

        if (currentMp > maxMp) // 최대 MP 이상 차게 하는 것 방지
        {
            currentMp = maxMp;
        }
    }

    public bool CanUseSpecial()
    {
        return currentMp >= specialCost; // 현재 MP가 필살기 사용 비용 이상이면 true반환 아니면 false반환
    }

    public bool CanUseSuperSpecial()
    {
        return currentMp >= superSpecialCost;
    }

    public void UseSpecialMP()
    {
        currentMp -= specialCost;

        if (currentMp < 0) // 혹시라도 MP가 음수가 되는 걸 막는 안전장치
        {
            currentMp = 0;
        }
    }

    public void UseSuperSpecialMP()
    {
        currentMp -= superSpecialCost;

        if (currentMp < 0)
        {
            currentMp = 0;
        }
    }
}

//return currentMp >= specialCost; 이건 아래코드를 짧게 쓴 버전이다.

//if (currentMp >= specialCost)
//{
//    return true;
//}
//else
//{
//    return false;
//}
