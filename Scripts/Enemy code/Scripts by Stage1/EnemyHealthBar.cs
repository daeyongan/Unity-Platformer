using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class EnemyHealthBar : MonoBehaviour
{
    public Slider hpSlider;

    public void UpdateHealth(int currentHp, int maxHp)
    {
        if (maxHp <= 0)
        {
            return;
        }

        hpSlider.maxValue = maxHp;
        hpSlider.value = currentHp;
        //hpSlider.value = (float)currentHp / maxHp; // 이렇게 하면 0~1 단위로만 체력이 깎여 부자연 스러움
    }
}
