using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlayerElement;

public class EnemyStatusEffect : MonoBehaviour // 상태이상 적용하는 스크립트
{
    [Header("상태이상")]
    public bool isSlowed = false;
    public bool isFrozen = false;

    public float moveSpeedMultiplier = 1f; // 이동속도 배율
    public float attackSpeedMultiplier = 1f; // 공격속도 배율

    private SpriteRenderer sr;
    private Color originalColor;

    private Coroutine slowRoutine;
    private Coroutine freezeRoutine;
    // 코루틴으로 저장하는 이유 : 같은 상태이상이 또 들어왔을 때 기존 효과를 끊고 새로 시작하기 위해서

    private EnemyBase enemyBase;

    void Awake()
    {
        enemyBase = GetComponent<EnemyBase>();

        sr = GetComponent<SpriteRenderer>();

        originalColor = sr.color;
    }

    public void ApplyElementEffect(SpecialElement element)
    {
        if (element == SpecialElement.Water)
        {
            ApplySlow(1f);
        }
        else if (element == SpecialElement.Electric)
        {
            StartCoroutine(ElectricDotRoutine());
        }
        else if (element == SpecialElement.Ice)
        {
            ApplyFreeze(1f);
        }
    }

    public void ApplySlow(float duration)
    {
        if (slowRoutine != null)
        {
            StopCoroutine(slowRoutine);
        }

        slowRoutine = StartCoroutine(SlowRoutine(duration));
    }

    private IEnumerator SlowRoutine(float duration)
    {
        isSlowed = true;
        moveSpeedMultiplier = 0.5f;
        attackSpeedMultiplier = 0.5f;

        ChangeColor(new Color(0.4f, 0.8f, 1f));

        yield return new WaitForSeconds(duration);

        isSlowed = false;
        moveSpeedMultiplier = 1f;
        attackSpeedMultiplier = 1f;

        RestoreColor();

        slowRoutine = null;
    }

    public void ApplyFreeze(float duration)
    {
        if (freezeRoutine != null)
        {
            StopCoroutine(freezeRoutine);
        }

        freezeRoutine = StartCoroutine(FreezeRoutine(duration));
    }

    private IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;
        moveSpeedMultiplier = 0f;
        attackSpeedMultiplier = 0f;

        ChangeColor(new Color(0.6f, 0.9f, 1f));

        yield return new WaitForSeconds(duration);

        isFrozen = false;
        moveSpeedMultiplier = 1f;
        attackSpeedMultiplier = 1f;

        RestoreColor();

        freezeRoutine = null;
    }

    private IEnumerator ElectricDotRoutine()
    {
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(0.5f);

            if (enemyBase != null)
            {
                enemyBase.TakeHit(1);
            }
        }
    }

    private void ChangeColor(Color color) // 색변경 함수
    {
        if (sr != null)
        {
            sr.color = color;
        }
    }

    private void RestoreColor() // 색변경 함수
    {
        if (sr != null)
        {
            sr.color = originalColor;
        }
    }
}
