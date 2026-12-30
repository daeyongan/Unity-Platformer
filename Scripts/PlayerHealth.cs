using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHp = 100;
    public int currentHp; // 현재체력

    public float hurtTime = 0.2f; // 피격상태가 유지되는 시간
    public float knockbackPower = 3f;

    private bool isHurt = false; // 현재 피격 중인지
    public bool IsHurt => isHurt;

    private bool isDead = false; // 이미 죽었는지
    public bool IsDead => isDead;

    [Header("초필 무적")]
    private bool isInvincible = false;
    public bool IsInvincible => isInvincible;

    private Coroutine blinkRoutine; // 무적 시 깜빡임
    private Color originalColor; // 원래 색을 저장하기 위해서


    private AudioSource audioSource;
    [Header("플레이어 피격 효과음")]
    public AudioClip hurtSound;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();

        currentHp = maxHp;

        originalColor = sr.color; // 원래색

        audioSource = GetComponent<AudioSource>();
    }

    public void TakeDamage(int damage, Transform attacker) // 적이 플레이어 때렸을 때 실행
    {
        if (isInvincible)
        {
            return;
        }

        if (isDead || isHurt) // 이 코드로 이미 피격 중이면 추가 데미지 받지 않음.
        {
            return;
        }

        currentHp -= damage;

        if (audioSource != null && hurtSound != null) // 플레이어 피격음
        {
            audioSource.PlayOneShot(hurtSound);
        }

        Debug.Log("플레이어 현재 체력 : " + currentHp);

        if (currentHp <= 0)
        {
            Die();
            return;
        }

        Hurt(attacker); // 안죽고 체력이 남아있으면 피격 처리
    }

    private void Hurt(Transform attacker)
    {
        isHurt = true;

        if (anim != null)
        {
            anim.ResetTrigger("hurt");
            anim.SetTrigger("hurt");
        }

        if (rb != null && attacker != null)
        {
            float dir = transform.position.x < attacker.position.x ? -1f : 1f;
            rb.velocity = new Vector2(dir * knockbackPower, rb.velocity.y);
        }

        Invoke("EndHurt", hurtTime); // 일정 시간 후 피격 종료 (hurtTime초 뒤에 EndHurt 함수를 실행하라)
    }

    private void EndHurt() // 피격상태를 끔 (이후부터는 다시 데미지를 받을 수 있음)
    {
        isHurt = false;

        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
    }

    private void Die()
    {
        isDead = true;

        if (anim != null)
        {
            anim.SetTrigger("dead");
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        PlayerMoveController move = GetComponent<PlayerMoveController>(); // 아래 if문 까지 캐릭터가 죽은 후 덜덜 떨리는 버그 방지용(원인은 GroundFriction 때문)
        if (move != null)
        {
            move.enabled = false;   // enabled = false 는 스크립트만 끔, SetActive(false) 는 오브젝트 자체를 끔
        }

        Debug.Log("플레이어 사망");
    }

    // 초필살기 무적 관련
    public void StartInvincible()
    {
        isInvincible = true;

        if (blinkRoutine != null)
        {
            StopCoroutine(blinkRoutine); // 이미 깜빡임이 실행 중이면, 기존 깜빡임을 멈춤.(중복으로 깜빡임 코루틴이 여러 개 실행되는 걸 막는 용도)
        }

        blinkRoutine = StartCoroutine(BlinkRoutine()); // 새 깜빡임 시작. 그리고 그 실행 중인 코루틴을 blinkRoutine 변수에 저장
    }

    public void EndInvincible()
    {
        isInvincible = false;

        if (blinkRoutine != null)
        {
            StopCoroutine(blinkRoutine);
            blinkRoutine = null;
        }

        if (sr != null)
        {
            sr.color = originalColor; //sr.color = Color.white; 이것도 됨
        }
    }

    private IEnumerator BlinkRoutine()
    {
        while (isInvincible) // isInvincible이 true인 동안 계속 반복
        {
            sr.color = new Color(1f, 1f, 1f, 0.3f);
            yield return new WaitForSeconds(0.1f); // 플레이어를 반투명하게 만들고 0.1초 기다림

            sr.color = originalColor;
            yield return new WaitForSeconds(0.1f);
        }
    }

    public bool Heal(int amount) // void 로 만들면 PlayerInventory 입장에서는 회복에 성공했는지 실패했는지 알 수 없음.
    {
        if (isDead == true) // 죽었으면 회복불가
        {
            return false;
        }

        if (currentHp >= maxHp) // 이미 최대 HP라면 회복 불가
        {
            return false;
        }

        currentHp += amount; // 위상황 말고 그 외에는 HP 증가

        if (currentHp > maxHp) // 최대 HP를 넘어갔다면 maxHp로 제한
        {
            currentHp = maxHp;
        }

        Debug.Log("HP 회복 : " + amount);
        Debug.Log("현재 HP : " + currentHp);

        return true;
    }
}

//// 원래 플레이어 오브젝트의 색깔이 white로 지정되어 있어서 이렇게 써도 무방함
//private IEnumerator BlinkRoutine()
//{
//    while (isInvincible)
//    {
//        sr.color = Color.white;
//        yield return new WaitForSeconds(0.1f);

//        sr.color = new Color(1f, 1f, 1f, 0.3f);
//        yield return new WaitForSeconds(0.1f);
//    }
//}
