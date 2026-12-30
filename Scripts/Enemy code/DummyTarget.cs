using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DummyTarget : MonoBehaviour
{
    private EnemyBase enemyBase;

    void Awake()
    {
        enemyBase = GetComponent<EnemyBase>();
    }

    public void ResetTrainingData()
    {
        if (enemyBase != null)
        {
            enemyBase.ResetDamageInfo();
            Debug.Log("허수아비 데미지 정보 초기화");
        }
    }
}
