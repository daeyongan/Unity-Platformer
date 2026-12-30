using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAirDropPattern : MonoBehaviour
{
    [Header("점프 하강 패턴")]
    public float airDropCoolTime = 5f; //쿨타임
    public float airDropChance = 0.5f; // 발동확률
    public float airDropReadyTime = 1f; // 발동준비시간
    public int airDropDamage = 40;

    [Header("점프 이동")]
    public float jumpHeight = 3f; // 점프 높이
    public float jumpForwardDistance = 5f; // 최대 이동 거리
    public float jumpUpSpeed = 10f; // 점프 올라가는 속도
    public float fallSpeed = 20f; // 내려찍는 속도

    [Header("공격 판정")]
    public Transform airDropAttackPos; // 공격박스 중심 위치
    public Vector2 airDropBoxSize = new Vector2(2f, 2f); // 공격 박스 크기

    private float lastAirDropTime; // 마지막으로 이 패턴을 사용한 시간
    private bool isAirDropPattern = false; // 지금 이 패턴 사용 중인지

    [Header("공격 효과음")]
    public AudioClip airDropSound;

    private Stage1Boss boss;
    private EnemyBase enemyBase;
    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private void Awake()
    {
        boss = GetComponent<Stage1Boss>();
        enemyBase = GetComponent<EnemyBase>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        lastAirDropTime = Time.time; // 이 코드로 인해 게임 시작하자마자 바로 이 패턴을 쓰지 않고 게임 시작 후 airDropCoolTime 만큼 기다린 뒤 사용가능
    }

    void Update()
    {
        CheckAirDropPattern();
    }

    private void CheckAirDropPattern()
    {
        if (isAirDropPattern)
        {
            return;
        }

        if (boss == null || boss.player == null)
        {
            return;
        }

        if (boss.phase != 2)
        {
            return;
        }

        if (boss.CanUsePattern() == false)
        {
            return;
        }

        //if (boss.PlayerAttack != null && boss.PlayerAttack.IsAttacking) // Stage1Boss스크립트의 CanUsePattern() 에 bool형으로 있으므로 삭제
        //{
        //    return; // 플레이어가 공격/ 콤보 중이면 이 패턴을 시작하지 않음.
        //}

        if (Time.time - lastAirDropTime < airDropCoolTime)
        {
            return;
        }

        float distance = Mathf.Abs(boss.player.position.x - transform.position.x);

        if (distance > boss.detectRange)
        {
            return;
        }

        if (Random.value > airDropChance)
        {
            lastAirDropTime = Time.time;
            return;
        }

        StartAirDropPattern();
    }

    private void StartAirDropPattern()
    {
        isAirDropPattern = true;
        boss.isPatternLocked = true; // 이 패턴일 때 다른패턴 못쓰게
        lastAirDropTime = Time.time;

        if (enemyBase != null)
        {
            enemyBase.ignoreHit = true;
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0f;
        }

        if (anim != null)
        {
            anim.SetBool("runBool", false);
        }

        StartCoroutine(AirDropRoutine());
    }

    private IEnumerator AirDropRoutine()
    {
        yield return new WaitForSeconds(airDropReadyTime);

        if (anim != null)
        {
            anim.ResetTrigger("jump");
            anim.SetTrigger("jump");
        }

        float dir = boss.player.position.x < transform.position.x ? -1f : 1f;

        if (sr != null)
        {
            sr.flipX = dir < 0f;
        }

        Vector3 startPos = transform.position;
        Vector3 peakPos = startPos + new Vector3(dir * 1.5f, jumpHeight, 0f); // x축과 y축 합쳐 대각선 방향으로 움직임
        //Vector3 endPos = startPos + new Vector3(dir * jumpForwardDistance, 0f, 0f);

        float playerDistance = Mathf.Abs(boss.player.position.x - transform.position.x);

        // 플레이어까지의 거리와 최대 점프거리 중 더 작은 값을 사용
        float jumpDistance = Mathf.Min(playerDistance, jumpForwardDistance);

        Vector3 endPos = startPos + new Vector3(dir * jumpDistance, 0f, 0f);

        // 보스가 상승하는 코드
        while (Vector3.Distance(transform.position, peakPos) > 0f) // Vector3.Distance() : 현재 위치와 목표 위치 사이의 거리를 계산
        {
            transform.position = Vector3.MoveTowards(transform.position, peakPos, jumpUpSpeed * Time.deltaTime); // Vector3.MoveTowards() : 현재 위치에서 목표 위치를 향해 조금씩 이동
            // jumpUpSpeed는 x축 이동속도, y축 이동속도가 아니라 peakPos의 대각선 움직임 이동속도
            yield return null;
        }

        if (anim != null)
        {
            anim.ResetTrigger("airAttack");
            anim.SetTrigger("airAttack");
        }

        while (Vector3.Distance(transform.position, endPos) > 0f)
        {
            transform.position = Vector3.MoveTowards(transform.position, endPos, fallSpeed * Time.deltaTime);

            yield return null;
        }

        boss.PlayAttackSound(airDropSound);

        AirDropHit();

        yield return new WaitForSeconds(0.5f);

        EndAirDropPattern();
    }

    public void AirDropHit()
    {
        if (airDropAttackPos == null)
        {
            return;
        }

        Collider2D hit = Physics2D.OverlapBox(airDropAttackPos.position, airDropBoxSize, 0f, boss.playerLayer);

        if (hit != null)
        {
            PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(airDropDamage, transform);
            }
        }
    }

    private void EndAirDropPattern()
    {
        isAirDropPattern = false;
        boss.isPatternLocked = false;

        if (enemyBase != null)
        {
            enemyBase.ignoreHit = false;
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.gravityScale = 1f;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        if (airDropAttackPos != null)
        {
            Gizmos.DrawWireCube(airDropAttackPos.position, airDropBoxSize);
        }
    }
}
