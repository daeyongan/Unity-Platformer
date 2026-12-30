using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElfEnemy : MonoBehaviour
{
    [Header("플레이어")]
    public Transform player;
    public LayerMask playerLayer;

    [Header("평상시 랜덤 이동")]
    public float idleMoveSpeed = 1.5f; // 평상시 앞으로 조금 움직이는 속도
    public float minIdleMoveTime = 0.4f; // 한 번 움직일 최소 시간
    public float maxIdleMoveTime = 0.8f; // 한 번 움직일 최대 시간
    public float minIdleStopTime = 1f; // 한 번 멈춰 있을 최소 시간
    public float maxIdleStopTime = 2f; // 한 번 멈춰 있을 최대 시간

    private float idleTimer; // 현재 이동 또는 정지 상태가 얼마나 더 유지될지 저장
    private bool isIdleMoving = false; // true: 평상시 이동 중, false: 평상시 정지 중

    [Header("낭떠러지 확인")]
    public Transform groundCheckPos;
    public Vector2 groundCheckBoxSize = new Vector2(2f, 0.2f);
    public LayerMask groundLayer;

    private float currentDir = -1f; // 엘프가 현재 바라보는 방향 저장

    [Header("도망 인식 범위")]
    public Transform fleeDetectPos;
    public Vector2 fleeDetectBoxSize = new Vector2(5f, 2f);

    [Header("도망")]
    public float fleeSpeed = 4f; // 플레이어에게서 멀어질 때의 속도
    public float minMoveTime = 0.8f;
    public float maxMoveTime = 1.5f; // 엘프가 한 번 도망 이동을 시작했을 때 얼마나 오래 움직일지 랜덤하게 정하는 범위
    public float minStopTime = 0.4f;
    public float maxStopTime = 0.9f; // 도망 중 잠시 멈추는 시간의 랜덤 범위

    [Header("원거리 공격 인식 범위")]
    public Transform attackDetectPos;
    public Vector2 attackDetectBoxSize = new Vector2(12f, 2f);

    [Header("원거리 공격")]
    public GameObject arrowPrefab;
    public Transform arrowSpawnPos; // 화살이 생성될 위치

    public float attackReadyTime = 0.3f; // 화살을 쏘기 전 idle 상태로 기다리는 시간
    public float attackCoolTime = 1.5f; // 한 번 쏜 뒤 다음 공격까지 기다려야 하는 시간
    public int arrowDamage = 10;

    [Header("체력")]
    public int maxHp = 200;
    private int currentHp;

    public EnemyHealthBar enemyHealthBar; // # 체력바 관련

    [Header("피격")]
    public float knockbackPower = 2f;
    public float knockbackTime = 0.15f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private Collider2D col;
    private EnemyBase enemyBase;

    private PlayerAttack playerAttack;

    private EnemyStatusEffect enemyStatusEffect;

    private bool isPlayerInAttackRange; // 플레이어가 큰 원거리 공격 감지 박스 안에 있는지 저장
    private bool isPlayerInFleeRange; // 플레이어가 작은 도망 감지 박스 안에 있는지 저장

    private bool isFleeStopping; // 현재 도망 이동 중 인지(false) 혹은 도망 중간 정지 상태인지 (true)
    private float fleeTimer; // 현재 이동 또는 정지 상태가 얼마나 더 유지될지 저장하는 타이머

    private bool isAttacking;
    private bool isHurt;
    private bool isDead;

    private bool wasHitDuringCombo = false; // 콤보에 실제로 맞았는가?

    private float lastAttackTime = -999f;

    private Coroutine attackReadyRoutine;

    private AudioSource audioSource;
    [Header("공격 효과음")]
    public AudioClip arrowSound;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
        enemyBase = GetComponent<EnemyBase>();
        enemyStatusEffect = GetComponent<EnemyStatusEffect>();

        //if (player != null)　// 지운 이유 : 플레이어가 다른 씬에서 넘어와서 이게 제대로 실행되지 않아서 void Start로 옮김
        //{
        //    playerAttack = player.GetComponent<PlayerAttack>();
        //}

        currentHp = maxHp;

        if (enemyHealthBar != null) // # 체력바 관련
        {
            enemyHealthBar.UpdateHealth(currentHp, maxHp); // 게임 시작 시 체력바 가득 찬 상태로 표시
        }

        //isFleeStopping = false; // 처음에는 일정 시간 동안 도망 이동 상태
        ////fleeTimer = Random.Range(minMoveTime, maxMoveTime); // 게임 시작할 때 처음 도망 이동 시간을 랜덤하게 뽑아놓는 방식

        // 그냥 다음에 도망을 시작할 때 true → false로 바뀌면서 이동부터 시작하게 하기 위한 준비값
        isFleeStopping = true; // true를 쓴게 현재 실제로 정지 중이라는 뜻으로 사용한게 아니고 아직 플레이어가 도망 범위에 없다면 FleeFrimPlayer() 자체가 실행되지 않으므로 아무 행동도 일어나지 않음.
        fleeTimer = 0f; // 처음엔 0으로 두고 실제 플레이어가 도망 범위에 들어온 순간 if (fleeTimer <= 0f){} 로 첫 도망시간을 정함

        idleTimer = Random.Range(minIdleStopTime, maxIdleStopTime); // 처음에는 랜덤 시간 동안 가만히 있게 됨.

        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable() // 엘프가 활성화 될 때 EnemyBase가 맞으면 OnSlimeHit 실행
    {
        if (enemyBase != null)
        {
            enemyBase.OnHit += OnElfHit;
        }
    }

    private void OnDisable() // 엘프가 비활성화 될 때 연결 해제
    {
        if (enemyBase != null)
        {
            enemyBase.OnHit -= OnElfHit;
        }
    }

    void Start() // 다른씬에 있는 Player오브젝트를 할당하여 인식하기 위해 추가
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player"); // 현재 게임에 존재하는 오브젝트 중 Player 태크를 가진 오브젝트를 찾음

        if (playerObject != null)
        {
            player = playerObject.transform; // 찾은 Player의 Transform 을 몬스터 스크립트의 player 변수에 저장

            playerAttack = playerObject.GetComponent<PlayerAttack>(); // 플레이어가 다른씬에서 넘어와서 Awake에 넣는 것 보다 Start에 넣는게 제대로 실행됨.
        }
    }

    private void Update()
    {
        if (isDead) // 죽었으면 종료
        {
            return;
        }

        if (isHurt) // 피격 중이면 넉백 
        {
            return;
        }

        if (player == null) // 플레이어 참조가 없으면 정지
        {
            StopMove();
            return;
        }

        // 얼어붙은 상태라면 이동과 모든 행동 중지
        if (enemyStatusEffect != null && enemyStatusEffect.isFrozen)
        {
            StopMove();

            if (anim != null)
            {
                anim.speed = 0f;
            }

            return;
        }

        // 물 상태이상 등에 따라 전체 애니메이션 속도 조절
        // 얼음장풍 일 땐 위의 얼음장풍 일 때의 조건문에서 return되기 때문에 이 조건문은 얼음장풍은 제외한 물장풍을 위한 조건문이 된다.
        if (anim != null && enemyStatusEffect != null) 
        {
            anim.speed = enemyStatusEffect.attackSpeedMultiplier;
        }
        else if (anim != null)
        {
            anim.speed = 1f;
        }

        // 플레이어의 공격·콤보 흐름이 완전히 끝났다면 이 엘프가 맞았다는 기록을 초기화
        if (playerAttack != null && playerAttack.IsComboEnded)
        {
            wasHitDuringCombo = false;
        }

        // 이 엘프가 실제로 맞은 상태이고 플레이어 공격 흐름이 아직 진행 중이면 도망과 공격을 모두 금지
        if (wasHitDuringCombo && playerAttack != null && playerAttack.IsComboEnded == false)
        {
            StopMove();
            return;
        }

        if (isAttacking) // 공격 중이면 정지
        {
            StopMove();
            return;
        }

        CheckPlayerRanges(); // 감지박스 확인

        if (isPlayerInFleeRange) // 근거리 범위 안에 플레이어가 있으면 도망 행동 우선 // 플레이어가 두 범위에 모두 들어와도 Flee가 먼저 검사됨.
        {
            FleeFromPlayer();
            return;
        }

        // 플레이어가 flee 범위를 벗어나면 isFleeStopping = true; 와 fleeTimer = 0f; 로 초기화됨.
        isFleeStopping = true; // Flee 범위에서 벗어났으므로 다음에 다시 들어오면 새 도망부터 시작
        fleeTimer = 0f; // 이 위치에 놓는 이유는 이렇게 하면 Attack 범위에 있든 아예 모든 범위 밖이든, Flee 범위만 벗어난 순간 다음 도망 상태가 초기화 되기 때문
        // 이 코드는 Flee 조건을 통과하지 못했다 = 지금 Flee 범위 밖이다라는 사실이 확정된 뒤 실행되어야 함.

        if (isPlayerInAttackRange) // 근거리 밖이지만 원거리 공격 범위 안 // 이게 if(isPlayerInFleeRange)이것보다 더 위로 가면 플레이어가 코앞까지 와도 도망가지 않고 그냥 제자리에서 화살을 쏘게됨. 즉 순서는 곧 행동 우선순위
        {
            AimAndAttackPlayer();
            return;
        }

        // 모든 인식 범위 밖
        IdleMove();  // 결론은 void Update 내의 우선순위는 Flee > Attack > Idle
        //ResetFleeTimer();
    }

    private void CheckPlayerRanges() // 1) 플레이어 인식
    {
        isPlayerInAttackRange = false; // 매 검사 시작 전에 이전 결과를 초기화
        isPlayerInFleeRange = false; // 매 검사 시작 전에 이전 결과를 초기화

        if (attackDetectPos != null)
        {
            Collider2D attackHit = Physics2D.OverlapBox(attackDetectPos.position, attackDetectBoxSize, 0f, playerLayer);

            isPlayerInAttackRange = attackHit != null;
        }

        if (fleeDetectPos != null)
        {
            Collider2D fleeHit = Physics2D.OverlapBox(fleeDetectPos.position, fleeDetectBoxSize, 0f, playerLayer);

            isPlayerInFleeRange = fleeHit != null;
        }
    }

    private void FleeFromPlayer() // 2) 도망 (한번 실행하고 다음 프레임에도 플레이어가 여전히 FleeDetect 범위 안이라면 이 함수 또 실행됨)
    {
        UpdateFleeStopTimer();

        if (isFleeStopping)
        {
            //도망 도중 랜덤하게 멈춘 상태. 이때는 플레이어를 바라보고, 공격 쿨타임이 끝났으면 사격
            StopMove(); 
            LookAtPlayer();
            TryStartAttack();

            return;
        }

        //플레이어가 엘프 왼쪽에 있으면 오른쪽으로 도망, 플레이어가 엘프 오른쪽에 있으면 왼쪽으로 도망
        float fleeDir = player.position.x < transform.position.x ? 1f : -1f;

        ChangeDirection(fleeDir);

        if (HasGroundAhead() == false) // 도망 방향에 바닥이 없다면 이동중지하고 플레이어 바라 봄.
        {
            StopMove();
            LookAtPlayer();
            return;
        }

        if (rb != null) // 이 안은 도망이동에 상태이상 관련 추가
        {
            float speedMultiplier = 1f; // 원래 속도
            if (enemyStatusEffect != null)
            {
                speedMultiplier = enemyStatusEffect.moveSpeedMultiplier;
            }
            if (rb != null)
            {
                rb.velocity = new Vector2(fleeDir * fleeSpeed * speedMultiplier, rb.velocity.y); // 의문점: void FixedUpdate 에 써야 하는 것 아닌가?
            }
        }

        if (anim != null)
        {
            anim.SetBool("moveBool", true);
        }
    }

    private void UpdateFleeStopTimer()
    {
        fleeTimer -= Time.deltaTime;

        if (fleeTimer > 0f) // 아직 시간 남아 있으면 현재 상태 유지
        {
            return;
        }

        isFleeStopping = !isFleeStopping; // 이동 중이었다면 정지로, 정지 중이었다면 이동으로 전환

        if (isFleeStopping)
        {
            // 이동이 끝남. 이번에는 랜덤 시간 동안 정지
            fleeTimer = Random.Range(minStopTime, maxStopTime);
        }
        else
        {
            // 정지가 끝남. 이번에는 랜덤 시간 동안 이동
            fleeTimer = Random.Range(minMoveTime, maxMoveTime); // 도망 중에 정지 상태가 끝나고 다시 이동 상태로 돌아갈 때 다음 이동 시간을 정함
        }
    }

    //private void ResetFleeTimer() // 플레이어가 감지 범위 밖으로 나가면 도망 상태를 처음 상태로 초기화
    //{
    //    isFleeStopping = false; // 다음에 플레이어가 가까이 오면 '멈춤 상태'가 아니라 '도망 이동 상태'부터 시작
    //    fleeTimer = Random.Range(minMoveTime, maxMoveTime); // 그 다음 도망 이동을 시작했을 때 몇 초 동안 이동할지도 미리 정해놔라.
    //}

    private void AimAndAttackPlayer() // 3) 제자리 원거리 공격
    {
        StopMove();
        LookAtPlayer(); // 플레이어 쪽을 바라본 상태로 대기
        TryStartAttack();
    }

    private void TryStartAttack()
    {
        if (isAttacking) // 이미 공격 중이면 종료
        {
            return;
        }

        //플레이어가 공격 또는 콤보 중이면 엘프가 중간에 공격하지 않음
        if (wasHitDuringCombo && playerAttack != null && playerAttack.IsComboEnded == false)
        {
            return;
        }

        float attackMultiplier = 1f; // 아래 붙은 코드들 공격 상태이상 관련 코드
        if (enemyStatusEffect != null)
        {
            attackMultiplier = enemyStatusEffect.attackSpeedMultiplier;
        }
        float realAttackCoolTime = attackCoolTime / attackMultiplier;

        if (Time.time - lastAttackTime < realAttackCoolTime)
        {
            return;
        }

        StartElfAttack();
    }

    private void StartElfAttack() // 4) 공격
    {
        isAttacking = true;
        lastAttackTime = Time.time; // 마지막 공격 시간을 저장

        StopMove(); // 이동을 멈추고
        LookAtPlayer(); // 플레이어를 바라봄

        if (attackReadyRoutine != null) // 1) 기존 코루틴이 있으면 중지한 뒤
        {
            StopCoroutine(attackReadyRoutine);
        }

        attackReadyRoutine = StartCoroutine(AttackReadyRoutine()); // 2) 새로운 공격 준비 코루틴을 시작
    }

    private IEnumerator AttackReadyRoutine()
    {
        //moveBool을 false로 만들었으므로 attackReadyTime 동안 Idle 애니메이션 유지
        if (anim != null)
        {
            anim.SetBool("moveBool", false); // 이동 애니메이션을 끄므로 idle 상태가 됨
            anim.ResetTrigger("attack"); // 이전에 남아 있을 수 있는 공격 Trigger도 초기화
        }

        yield return new WaitForSeconds(attackReadyTime); // 설정된 시간만큼 idle 상태로 기다림.

        // 기다리는 도중 피격·사망·공격 취소가 일어났다면 종료
        if (isDead || isHurt || isAttacking == false)
        {
            attackReadyRoutine = null;
            yield break;
        }

        //엘프가 실제로 맞았고 플레이어 공격 흐름이 아직 끝나지 않았다면 공격 준비 취소
        if (wasHitDuringCombo && playerAttack != null && playerAttack.IsComboEnded == false)
        {
            isAttacking = false;
            attackReadyRoutine = null;
            yield break;
        }

        // 공격 직전 플레이어 방향을 다시 확인
        LookAtPlayer();

        if (anim != null)
        {
            anim.SetTrigger("attack");
        }

        attackReadyRoutine = null; // 변수도 같이 정리함.
    }

    //화살을 실제로 놓는 공격 애니메이션 프레임에 Animation Event로 호출
    public void ShootArrow()
    {
        if (isDead || arrowPrefab == null || arrowSpawnPos == null)
        {
            return;
        }

        GameObject arrowObject = Instantiate(arrowPrefab, arrowSpawnPos.position, Quaternion.identity); // 화살 프리팹 생성

        if (audioSource != null && arrowSound != null)
        {
            audioSource.PlayOneShot(arrowSound);
        }

        ElfArrow arrow = arrowObject.GetComponent<ElfArrow>(); // 생성한 화살에서 ElfArrow를 가져옴.

        if (arrow != null)
        {
            //이 코드에서는 원본 엘프 스프라이트가 오른쪽을 바라본다고 가정. flipX가 true면 왼쪽, flipX가 false면 오른쪽
            float arrowDir = sr != null && sr.flipX ? -1f : 1f;
            arrow.SetArrow(arrowDir, arrowDamage, playerLayer);
        }
    }

    //공격 애니메이션 마지막 부분에 Animation Event로 호출
    public void EndAttack()
    {
        isAttacking = false;
    }

    private void LookAtPlayer() // 5) 방향
    {
        if (player == null)
        {
            return;
        }

        float playerDir = player.position.x < transform.position.x ? -1f : 1f;

        ChangeDirection(playerDir);
    }

    private void ChangeDirection(float dir)
    {
        currentDir = dir; // 현재 방향 저장

        if (sr != null)
        {
            ////엘프 원본 스프라이트가 왼쪽을 바라본다고 가정. dir = 1이면 오른쪽을 봐야 하므로 flipX true, dir = -1이면 왼쪽을 봐야 하므로 flipX false
            //sr.flipX = dir > 0f;

            sr.flipX = dir < 0f; // 결론은 어차피 Sprite Renderer의 Flip부분의 체크가 코드에서 제어하는 것과 겹쳐서 그냥 원본 스프라이트 방향을 기준으로 코드 짜야한다.
        }

        UpdateArrowSpawnPosition(currentDir);
    }

    private void UpdateArrowSpawnPosition(float dir) // 화살 생성 위치의 X좌표를 방향에 맞게 반전
    {
        if (arrowSpawnPos != null)
        {
            Vector3 arrowPos = arrowSpawnPos.localPosition;

            arrowPos.x = Mathf.Abs(arrowPos.x) * dir;

            arrowSpawnPos.localPosition = arrowPos;
        }

        if (groundCheckPos != null)
        {
            Vector3 groundPos = groundCheckPos.localPosition;

            groundPos.x = Mathf.Abs(groundPos.x) * dir;

            groundCheckPos.localPosition = groundPos;
        }
    }

    private void OnElfHit(int damage) // 6) 피격
    {
        if (isDead)
        {
            return;
        }

        wasHitDuringCombo = true; // 현재 플레이어 공격 흐름에서 이 엘프가 실제로 맞았음을 기록

        currentHp -= damage;

        if (currentHp < 0) // 체력이 음수가 되지 않도록 (# 체력바 관련)
        {
            currentHp = 0;
        }

        if (enemyHealthBar != null) // 체력바 갱신 (# 체력바 관련)
        {
            enemyHealthBar.UpdateHealth(currentHp, maxHp);
        }

        Debug.Log("엘프 현재 체력 : " + currentHp);

        if (currentHp <= 0)
        {
            Die();
            return;
        }

        CancelAttack();
        Hurt(); // 살아있다면 공격을 취소하고 넉백을 실행시킴
    }

    private void Hurt()
    {
        if (isHurt || isDead) // 이미 피격 중이거나 죽었으면 중복 실행하지 않음
        {
            return;
        }

        isHurt = true; // 피격상태를 켬

        StopMove(); // 이동을 멈춤 (StopMove 함수에 이미 anim.SetBool("moveBool", false); 이 코드가 있다.)

        if (rb != null && player != null)
        {
            float knockbackDir = transform.position.x < player.position.x ? -1f : 1f;
            rb.velocity = new Vector2(knockbackDir * knockbackPower, rb.velocity.y);
        }

        Invoke("EndHurt", knockbackTime); // knockbackTime(0.15) 초 뒤에 EndHurt함수 실행
    }

    private void EndHurt()
    {
        isHurt = false;

        if (rb != null) // 다음 프레임 코드가 0 또는 다른 속도로 덮어썼을 때 별 차이가 없어 보이지만 넉백 종료 시점을 명확하게 정리하는 코드라 있는 편이 더 좋음.
        {
            rb.velocity = new Vector2(0f, rb.velocity.y); // 다른 이동 코드가 바로 velocity.x를 다시 써버리기 때문에 눈에 띄는 차이가 적은 것
        }
    }

    private void CancelAttack()
    {
        isAttacking = false; // 공격 상태 강제로 해제

        if (attackReadyRoutine != null) // 공격 준비 코루틴이 있다면 중지
        {
            StopCoroutine(attackReadyRoutine);
            attackReadyRoutine = null;
        }

        if (anim != null)
        {
            anim.ResetTrigger("attack");
        }
    }

    private void IdleMove()
    {
        idleTimer -= Time.deltaTime; // 시간이 끝나면 '이동<->정지' 반전

        if (idleTimer <= 0f)
        {
            isIdleMoving = !isIdleMoving;

            if (isIdleMoving)
            {
                idleTimer = Random.Range(minIdleMoveTime, maxIdleMoveTime);
            }
            else
            {
                idleTimer = Random.Range(minIdleStopTime, maxIdleStopTime);
            }
        }

        // 현재 정지 시간이라면 가만히 있기
        if (isIdleMoving == false)
        {
            StopMove();
            return;
        }

        // 앞에 바닥이 없다면 이동하지 않기
        if (HasGroundAhead() == false)
        {
            StopMove();

            isIdleMoving = false;

            idleTimer = Random.Range(minIdleStopTime, maxIdleStopTime);

            return;
        }

        // 붙어있는 아래 if문 까지 상태이상 코드 추가
        float speedMultiplier = 1f;
        if (enemyStatusEffect != null)
        {
            speedMultiplier = enemyStatusEffect.moveSpeedMultiplier;
        }
        if (rb != null)
        {
            rb.velocity = new Vector2(currentDir * idleMoveSpeed * speedMultiplier, rb.velocity.y); //(수정) 처음 시작하면 엘프가 좌측을 보고 있는데 뒤로 가는게 이 코드 때문이 아닌가 의심
        }

        if (anim != null)
        {
            anim.SetBool("moveBool", true);
        }
    }

    private bool HasGroundAhead()
    {
        if (groundCheckPos == null)
        {
            return true;
        }

        Collider2D hit = Physics2D.OverlapBox(groundCheckPos.position, groundCheckBoxSize, 0f, groundLayer);

        return hit != null; // true 바닥 발견 , false 바닥 없음
    }

    private void StopMove() // 7) 이동 정지
    {
        if (rb != null)
        {
            rb.velocity = new Vector2(0f,rb.velocity.y);
        }

        if (anim != null)
        {
            anim.SetBool("moveBool", false);
        }
    }

    private void Die() // 8) 사망
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        isHurt = false;

        CancelInvoke("EndHurt"); // 예약된 넉백 종료 함수 취소

        if (enemyHealthBar != null) // 사망 시 체력바 숨김 (# 체력바 관련)
        {
            enemyHealthBar.gameObject.SetActive(false);
        }

        if (enemyBase != null) // 아이템 떨어뜨리는 걸 위한
        {
            enemyBase.Dead();
        }

        CancelAttack();

        if (anim != null)
        {
            anim.speed = 1f; // 빙결 및 둔화 상태의 애니메이션 속도 복구

            anim.SetBool("moveBool", false);

            anim.ResetTrigger("hit"); // 남아있는 피격 신호 초기화

            anim.SetTrigger("dead");
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false; // 물리계산을 끔
        }

        if (col != null)
        {
            col.enabled = false; // 콜라이더 끔
        }

        Debug.Log("엘프 사망");
    }

    public void DestroyElf() // 엘프 사망 후 사라지게 하는 이벤트
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmos() // 9) 기즈모
    {
        if (attackDetectPos != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(attackDetectPos.position, attackDetectBoxSize);
        }

        if (fleeDetectPos != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(fleeDetectPos.position, fleeDetectBoxSize);
        }

        if (groundCheckPos != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(groundCheckPos.position, groundCheckBoxSize);
        }
    }
}
