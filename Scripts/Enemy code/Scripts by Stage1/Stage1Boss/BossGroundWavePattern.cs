using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossGroundWavePattern : MonoBehaviour
{
    [Header("바닥 장풍 패턴")]
    public float groundWaveCoolTime = 7f; // 재사용 7초 쿨타임
    public float groundWaveChance = 0.7f; // 70% 확률로 발동
    public float groundWaveReadyTime = 0.7f; // 발동 전 자세잡는 대기 시간
    public int groundWaveDamage = 30;

    public float groundWaveRange = 12f; // 보스 앞쪽부터 바닥장풍이 훑는 거리
    public Vector2 groundWaveBoxSize = new Vector2(12f, 1f);
    public Transform groundWavePos; // 바닥 데미지 판정 기준 위치

    //private float lastGroundWaveTime = -999f;
    private float lastGroundWaveTime; // 보스가 게임 처음부터 이 패턴을 쓰지는 못하게 위에 걸 이렇게 바꿈

    private bool isGroundWavePattern = false;

    [Header("바닥 장풍 이펙트")]
    public GameObject groundWaveEffectPrefab;
    public Transform groundWaveEffectPos;

    [Header("공격 효과음")]
    public AudioClip groundWaveSound;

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

        lastGroundWaveTime = Time.time; // 보스가 게임 처음부터 이 패턴을 쓰지 못하게
    }

    void Update()
    {
        CheckGroundWavePattern();       
    }

    public bool IsUsingPattern()
    {
        return isGroundWavePattern;
    }

    private void CheckGroundWavePattern() // 바닥장풍 패턴 확률 체크 함수
    {
        if (isGroundWavePattern) 
        {
            return; // 이 함수 이후에 StartGroundWavePattern 여기 들어가고 난 뒤 isGroundWavePattern 이게 true가 되고 난 뒤에도 이if문 때문에 Update에서 이 함수가 계속 돌아도 이 밑으로 안내려감
        }

        if (boss == null || boss.player == null) // 이게 if (boss.CanUsePattern() == false) 코드보다 아래에 있으면 boss가 null이면 boss.CanUsePattern() 에서 바로 오류가 나기 때문에 위험
        {
            return;
        }

        if (boss.CanUsePattern() == false)
        {
            return;
        }

        //if (boss.PlayerAttack != null && boss.PlayerAttack.IsAttacking) // Stage1Boss스크립트의 CanUsePattern() 에 bool형으로 있으므로 삭제
        //{
        //    return; // 플레이어가 공격/콤보 중이면 점프하강패턴을 시작하지 않음.
        //}

        if (Time.time - lastGroundWaveTime < groundWaveCoolTime) // 쿨타임 1분이 안 지났으면 사용 불가
        {
            return;
        }

        float distance = Mathf.Abs(boss.player.position.x - transform.position.x); // 플레이어가 감지 거리 밖이면 사용하지 않음

        if (distance > boss.detectRange)
        {
            return;
        }

        if (Random.value > groundWaveChance)
        {
            lastGroundWaveTime = Time.time;
            return;
        }

        StartGroundWavePattern();
    }

    private void StartGroundWavePattern()
    {
        isGroundWavePattern = true;
        boss.isPatternLocked = true; // 이 패턴일 때 다른패턴 못쓰게

        lastGroundWaveTime = Time.time;

        if (enemyBase != null) // 1. 패턴 시작 할 땐 바닥장풍 시 무적 켜기
        {
            enemyBase.ignoreHit = true;
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        if (anim != null)
        {
            anim.SetBool("runBool", false);
        }

        StartCoroutine(GroundWavePatternRoutine());
    }

    private IEnumerator GroundWavePatternRoutine()
    {
        if (anim != null)
        {
            anim.ResetTrigger("groundWaveReady");
            anim.SetTrigger("groundWaveReady");
        }

        yield return new WaitForSeconds(groundWaveReadyTime); // 이 시간동안 무적 상태

        if (anim != null)
        {
            anim.ResetTrigger("groundWaveAttack");
            anim.SetTrigger("groundWaveAttack");
        }

        //GroundWaveHit(); // 애니 이벤트로 때릴거면 주석처리가 좋음

        yield return new WaitForSeconds(1f);

        isGroundWavePattern = false;
        boss.isPatternLocked = false;

        if (enemyBase != null) // 패턴 끝날 땐 바닥장풍 시 무적 끄기
        {
            enemyBase.ignoreHit = false;
        }
    }

    public void GroundWaveHit()
    {
        Debug.Log("GroundWaveHit 실행됨");

        if (boss == null || boss.player == null || groundWavePos == null)
        {
            return;
        }

        float dir = sr.flipX ? -1f : 1f;

        Vector2 center = new Vector2(groundWavePos.position.x + dir * groundWaveRange * 0.5f, groundWavePos.position.y); // groundWavePos.position.x: 충격파가 시작되는 기준 위치의 X좌표 // groundWaveRange: 충격파가 뻗어나가는 거리 (현재 12) 
        Vector2 size = new Vector2(groundWaveRange, groundWaveBoxSize.y);

        if (groundWaveEffectPrefab != null && groundWaveEffectPos != null) // 바닥장풍 이펙트
        {
            GameObject effectPrefab = Instantiate(groundWaveEffectPrefab, groundWaveEffectPos.position, Quaternion.identity); // groundWaveEffectPrefab 어떤 프리팹을 생성 // groundWaveEffectPos.position 어디에 생성 // Quaternion.identity 어떤 회전 상태 // effectPrefab 생성된 오브젝트를 저장할 변수
            // Instantiate()가 원본프리팹 A를 복제하여 B를 만들고, B를 effectPrefab 변수에 저장. 

            if (sr.flipX == false)
            {
                effectPrefab.transform.localScale = new Vector3(-1f, 1f, 1f); // 원본 프리팹 A가 아니라 실제로 게임 화면에 생성된 복제본 B의 크기와 방향을 변경
            }
            else
            {
                effectPrefab.transform.localScale = new Vector3(1f, 1f, 1f);
            }

            Destroy(effectPrefab, 0.8f); //  Destroy(effectSr, 0.8f); 은 SpriteRenderer 컴포넌트만 삭제하는 반면 이것은 이펙트 오브젝트 전체를 삭제한다
            // 이것도 복제본 B를 삭제하는 것
        }

        boss.PlayAttackSound(groundWaveSound);

        PlayerMoveController playerMove = boss.player.GetComponent<PlayerMoveController>();

        if (playerMove != null && playerMove.OnGroundbool == false) // 플레이어가 바닥에 없으면 맞지 않음
        {
            return; // 이 코드보다 이펙트 생성코드가 위에 있어야지 캐릭터가 바닥장풍패턴을 안맞았을 시에도 이펙트가 나온다.
        }

        Collider2D hit = Physics2D.OverlapBox(center, size, 0f, boss.playerLayer);

        if (hit != null)
        {
            PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(groundWaveDamage, transform);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta; // 바닥장풍 패턴 전용 (참고로 눈으로 보이게만 하는 것. 실제 데미지를 주는 코드는 다름)

        if (groundWavePos != null)
        {
            float dir = 1f;

            SpriteRenderer sprite = GetComponent<SpriteRenderer>();

            if (sprite != null && sprite.flipX)
            {
                dir = -1f;
            }

            Vector2 center = new Vector2(
                groundWavePos.position.x + dir * groundWaveRange * 0.5f,
                groundWavePos.position.y
            );

            Vector2 size = new Vector2(
                groundWaveRange,
                groundWaveBoxSize.y
            );

            Gizmos.DrawWireCube(center, size);
        }
    }
}
