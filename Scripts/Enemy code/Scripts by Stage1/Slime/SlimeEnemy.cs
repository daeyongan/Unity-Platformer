using System.Collections;
//using UnityEditor.Experimental.GraphView; // 빌드오류
using UnityEngine;

public class SlimeEnemy : MonoBehaviour
{
    [Header("플레이어")]
    public Transform player;
    public LayerMask playerLayer;

    [Header("순찰")]
    public float patrolDistance = 4f; // 처음 위치 기준 왼쪽4 오른쪽4 까지만 움직임
    public float patrolSpeed = 2f;

    [Header("플레이어 전방 감지")]
    public Transform detectPos; // 감지박스 중심 위치
    public Vector2 detectBoxSize = new Vector2(5f, 2f); // 감지박스 크기
    private bool isPlayerDetected = false;  // 현재 플레이어가 감지됐는지 저장

    [Header("추적")]
    public float chaseSpeed = 2.5f; // 플레이어를 따라가는 속도 
    public float stopDistance = 1.2f; // 플레이어에게 얼마나 가까이 가면 멈출지

    [Header("공격")]
    public Transform attackPos; // 슬라임의 공격 판정 중심 위치
    public Vector2 attackBoxSize = new Vector2(1.5f, 1.2f);
    public float attackReadyTime = 0.3f; // 플레이어 앞에서 정지한 뒤 0.5초 동안 Idle상태이고 이후 공격 애니메이션 시작
    public float attackCoolTime = 1.5f; // 한 번 공격한 뒤 다음 공격까지 기다리는 시간
    public int attackDamage = 10;
    private bool isAttacking = false; // 현재 공격 중인지

    private Coroutine attackReadyRoutine; 

    [Header("체력")]
    public int maxHp = 100;
    private int currentHp;

    public EnemyHealthBar enemyHealthBar; // # 체력바 관련

    [Header("피격")]
    public float knockbackPower = 2f;
    public float knockbackTime = 0.15f;
    private bool isHurt = false;
    private bool wasHitDuringCombo = false; // 현재의 공격 흐름에서 이 슬라임이 실제로 맞았는지 저장

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private Collider2D col;
    private EnemyBase enemyBase;
    private PlayerAttack playerAttack;
    private EnemyStatusEffect enemyStatusEffect;

    private float startX; // 게임 시작 당시 슬라임의 X위치
    private float leftPatrolX; // 왼쪽 순찰 끝 위치
    private float rightPatrolX; // 오른쪽 순찰 끝 위치

    // 오른쪽이면 1, 왼쪽이면 -1
    private float patrolDir = -1f; // 원본 슬라임 스프라이트가 원래 왼쪽을 바라보고 있으므로

    private float lastAttackTime = -999f; // 마지막 공격 시작 시간 저장. 초기값을 -999f 로 둔 이유는 게임 시작 직후에는 바로 공격할 수 있도록 하기 위해서

    private bool isDead = false;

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

        startX = transform.position.x;

        leftPatrolX = startX - patrolDistance;
        rightPatrolX = startX + patrolDistance; // 게임 시작 위치를 기준으로 순찰 범위 정함.

        currentHp = maxHp; // 게임 시작하면 maxHp 와 currentHp 둘 다 30 되게

        if (enemyHealthBar != null) // # 체력바 관련
        {
            enemyHealthBar.UpdateHealth(currentHp, maxHp); // 게임 시작 시 체력바 가득 찬 상태로 표시
        }

        //ChangeDirection(patrolDir); // 슬라임 처음 시작할 때 제대로 정면 보며 순찰하게
    }

    private void OnEnable() // 슬라임이 활성화 될 때 EnemyBase가 맞으면 OnSlimeHit 실행
    {
        if (enemyBase != null)
        {
            enemyBase.OnHit += OnSlimeHit;
        }
    }

    private void OnDisable() // 슬라임이 비활성화 될 때 연결 해제
    {
        if (enemyBase != null)
        {
            enemyBase.OnHit -= OnSlimeHit;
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
        if (isDead) // 죽었다면 아무행동 하지 않음.
        {
            return;
        }

        if (isHurt) // 피격 중이면 이동을 멈추고 이후 넉백.
        {
            return;
        }

        if (player == null) // 플레이어 참조가 없다면 순찰만 함.
        {
            Patrol();
            return;
        }

        // 얼어붙으면 완전히 정지
        if (enemyStatusEffect != null && enemyStatusEffect.isFrozen)
        {
            StopMove();

            if (anim != null)
            {
                anim.speed = 0f;
            }

            return;
        }

        // 공격과 이동 애니메이션 속도 조절
        // 얼음장풍 일 땐 위의 얼음장풍 일 때의 조건문에서 return되기 때문에 이 조건문은 얼음장풍은 제외한 물장풍을 위한 조건문이 된다.
        if (anim != null && enemyStatusEffect != null)
        {
            anim.speed = enemyStatusEffect.attackSpeedMultiplier;
        }
        else if (anim != null)
        {
            anim.speed = 1f;
        }

        if (playerAttack != null && playerAttack.IsComboEnded) // 플레이어 공격 흐름 종료. 플레이어의 공격,콤보 흐름이 완전히 끝났다면 이 슬라임이 맞았다는 기록을 초기화.
        {
            wasHitDuringCombo = false;
        }

        // 이 슬라임이 실제로 맞은 상태이고 플레이어 공격 흐름이 아직 진행 중이면 도망과 공격을 모두 금지
        if (wasHitDuringCombo && playerAttack != null && playerAttack.IsComboEnded == false)
        {
            StopMove();
            return;
        }


        if (isAttacking) // 슬라임이 공격하는 동안엔 순찰,추적,방향전환 X
        {
            StopMove();
            return;
        }

        CheckPlayer(); // 플레이어가 감지박스 안에 있는지 확인.

        if (isPlayerDetected) // 플레이어를 발견했다면 추적과 공격, 발견하지 못했다면 순찰.
        {
            ChaseAndAttackPlayer();
        }
        else
        {
            Patrol();
        }
    }

    // ----------------------------------------------------
    // 전방 플레이어 감지
    // ----------------------------------------------------

    private void CheckPlayer()
    {
        if (detectPos == null)
        {
            isPlayerDetected = false;
            return;
        }

        Collider2D hit = Physics2D.OverlapBox(detectPos.position, detectBoxSize, 0f, playerLayer); // 0f 는 감지박스의 회전 각도
        // detectPos 위치에 detectBoxSize 크기의 박스를 만들고 Player 레이어의 콜라이더가 들어왔는지 검사

        isPlayerDetected = hit != null; // 아래 if문과 같은 뜻

        //if (hit != null)
        //{
        //    isPlayerDetected = true;
        //}
        //else
        //{
        //    isPlayerDetected = false;
        //}
    }

    // ----------------------------------------------------
    // 평상시 순찰
    // ----------------------------------------------------

    private void Patrol() // 순찰
    {
        if (rb == null)
        {
            return;
        }

        if (patrolDir > 0f && transform.position.x >= rightPatrolX) // 오른쪽으로 이동 중이고 오른쪽 끝에 도달했다면 왼쪽으로 방향을 바꿈.
        {
            ChangeDirection(-1f);
        }
        else if (patrolDir < 0f && transform.position.x <= leftPatrolX)
        {
            ChangeDirection(1f);
        }

        float speedMultiplier = 1f; // 아래 붙은 코드들 순찰속도에 상태이상 추가
        if (enemyStatusEffect != null)
        {
            speedMultiplier = enemyStatusEffect.moveSpeedMultiplier;
        }
        rb.velocity = new Vector2(patrolDir * patrolSpeed * speedMultiplier, rb.velocity.y);

        if (anim != null)
        {
            anim.SetBool("moveBool", true);
        }
    }

    // ----------------------------------------------------
    // 플레이어 추적 및 공격
    // ----------------------------------------------------

    private void ChaseAndAttackPlayer()
    {
        if (player == null || rb == null)
        {
            return;
        }

        float playerDistance = Mathf.Abs(player.position.x - transform.position.x); // 플레이어와 슬라임 사이의 거리

        float playerDir = player.position.x < transform.position.x ? -1f : 1f; // 플레이어가 어느 방향인지

        ChangeDirection(playerDir); // 플레이어 방향을 바라봄

        if (playerDistance > stopDistance) // 공격하기 좋은 거리보다 멀면 접근
        {
            float speedMultiplier = 1f; // 아래붙은코드들 추적 중 상태이상 관련 
            if (enemyStatusEffect != null)
            {
                speedMultiplier = enemyStatusEffect.moveSpeedMultiplier;
            }
            rb.velocity = new Vector2(playerDir * chaseSpeed * speedMultiplier, rb.velocity.y);

            if (anim != null)
            {
                anim.SetBool("moveBool", true);
            }

            return;
        }

        // 플레이어와 공격할 수 있는 거리까지 왔다면 정지
        StopMove();

        // 이 슬라임이 실제로 맞았고 플레이어의 공격 흐름이 아직 끝나지 않았다면 반격하지 않음
        if (wasHitDuringCombo && playerAttack != null && playerAttack.IsComboEnded == false)
        {
            return;
        }

        float attackMultiplier = 1f; // 아래 붙은 코드들 공격 시 상태이상 관련
        if (enemyStatusEffect != null)
        {attackMultiplier = enemyStatusEffect.attackSpeedMultiplier;
        }
        float realAttackCoolTime = attackCoolTime / attackMultiplier;


        // 공격 쿨타임까지 끝났다면 공격 준비 시작
        if (Time.time - lastAttackTime >= realAttackCoolTime)
        {
            StartSlimeAttack();
        }
    }

    // ----------------------------------------------------
    // 공격 시작
    // ----------------------------------------------------

    private void StartSlimeAttack()
    {
        if (isAttacking) // 이미 공격 중인데 공격이 또 시작되는 걸 막음
        {
            return;
        }

        isAttacking = true;
        lastAttackTime = Time.time;

        StopMove();

        attackReadyRoutine = StartCoroutine(AttackReadyRoutine());
    }

    private IEnumerator AttackReadyRoutine()
    {
        // 공격 전 준비 동작
        if (anim != null)
        {
            anim.SetBool("moveBool", false);
            // moveBool을 false로 만들어 Idle 애니메이션 유지
        }

        yield return new WaitForSeconds(attackReadyTime); // 설정한 시간동안 idle상태로 기다림.

        if (isDead || isHurt || isAttacking == false) // 기다리는 도중 죽었거나 피격 중이거나 공격이 취소됐다면 코루틴 종료
        {
            attackReadyRoutine = null; // 변수도 같이 정리함.
            yield break;
        }

        // 공격 준비 중 이 슬라임이 실제로 맞았고 플레이어 공격 흐름이 아직 끝나지 않았다면 공격 취소
        if (wasHitDuringCombo && playerAttack != null && playerAttack.IsComboEnded == false)
        {
            isAttacking = false;
            attackReadyRoutine = null;
            yield break;
        }

        if (anim != null)
        {
            anim.ResetTrigger("attack");
            anim.SetTrigger("attack");
        }
        attackReadyRoutine = null; // 변수도 같이 정리함.
    }

    public void SlimeAttackHit()
    {
        if (isDead || attackPos == null)  // 죽었거나 공격 위치가 없으면 공격하지 않음
        {
            return;
        }

        Collider2D hit = Physics2D.OverlapBox(attackPos.position, attackBoxSize, 0f, playerLayer);

        if (hit == null) // 플레이어가 공격 박스 안에 없다면 빗나간 것
        {
            return;
        }

        PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>(); // 맞은 오브젝트에서 PlayerHealth를 가져옴.

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage, transform);
        }
    }

    public void EndAttack() // 공격 애니메이션 마지막 부분의 이벤트로 호출
    {
        isAttacking = false;
    }

    private void CancelAttack() // 피격이나 사망 때문에 공격을 강제로 중단 (공격 애니가 정상적으로 끝나는 EndAttack 이랑 다름)
    {
        isAttacking = false;

        if (attackReadyRoutine != null)
        {
            StopCoroutine(attackReadyRoutine);
            attackReadyRoutine = null;
        }

        if (anim != null)
        {
            anim.ResetTrigger("attack");
        }
    }

    // ----------------------------------------------------
    // 피격
    // ----------------------------------------------------

    private void OnSlimeHit(int damage)
    {
        if (isDead)
        {
            return;
        }

        wasHitDuringCombo = true; // 플레이어 공격이 이 슬라임에게 실제로 적중함

        currentHp -= damage;

        if (currentHp < 0) // 체력이 음수가 되지 않도록 (# 체력바 관련)
        {
            currentHp = 0;
        }

        if (enemyHealthBar != null) // 체력바 갱신 (# 체력바 관련)
        {
            enemyHealthBar.UpdateHealth(currentHp, maxHp);
        }

        Debug.Log("슬라임 현재 체력 : " + currentHp);

        if (currentHp <= 0)
        {
            Die();
            return;
        }

        //// 공격 도중 맞았다면 공격 취소
        //isAttacking = false;
        CancelAttack();

        if (player != null)
        {
            bool playerIsBehind;

            if (patrolDir > 0f)
            {
                // 슬라임이 오른쪽을 보고 있는데 플레이어가 왼쪽에 있음
                playerIsBehind = player.position.x < transform.position.x;
            }
            else
            {
                // 슬라임이 왼쪽을 보고 있는데 플레이어가 오른쪽에 있음
                playerIsBehind = player.position.x > transform.position.x;
            }

            if (playerIsBehind)
            {
                ChangeDirection(-patrolDir); // 뒤에서 맞았다면 현재 방향의 반대로 돌림.

                // 감지 판정을 다음 프레임부터 다시 하게 함
                isPlayerDetected = false;
            }
        }
        Hurt();
    }

    private void Hurt()
    {
        if (isHurt || isDead) // 이미 피격 중이거나 죽었다면 중복 피격 처리를 막음
        {
            return;
        }

        isHurt = true; // 피격 상태를 켜고

        StopMove(); // 이동을 멈춤 (StopMove 함수에 이미 anim.SetBool("moveBool", false); 이 코드가 있다.)

        if (rb != null && player != null)
        {
            float knockbackDir = transform.position.x < player.position.x ? -1f : 1f;

            rb.velocity = new Vector2(knockbackDir * knockbackPower, rb.velocity.y);
        }

        Invoke("EndHurt", knockbackTime);
    }

    private void EndHurt()
    {
        isHurt = false;

        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
    }

    // ----------------------------------------------------
    // 공통 보조 함수
    // ----------------------------------------------------

    private void ChangeDirection(float Dir) // 뒤에서 맞아서 방향전환, 플레이어 발견해서 방향전환, 벽 만나서 방향전환 전부 이 함수를 쓰기 위해 만듦
    {
        patrolDir = Dir;

        if (sr != null)
        {
            sr.flipX = patrolDir > 0f; // 이게 충족 못해서 sr.flipX = false; 가 되면 원본 왼쪽 방향 그림으로 돌아옴 (false가 아예 안바뀌는 게 아님)
        }

        UpdateCheckPositions(); // 감지박스와 공격박스도 방향에 맞게 앞쪽으로 옮김.
    }

    private void UpdateCheckPositions()
    {
        if (detectPos != null)
        {
            Vector3 detectLocalPos = detectPos.localPosition; // DetectPos의 현재 로컬 위치를 pos 라는 변수에 잠시 복사
            // detectPos.position : 월드 전체를 기준으로 한 실제 좌표.  detectPos.localPosition : 부모인 슬라임을 기준으로 한 상대 좌표.

            detectLocalPos.x = Mathf.Abs(detectLocalPos.x) * patrolDir; // Mathf.Abs()는 이전에 어느 방향에 있었는지를 지우고, 새 moveDir만을 기준으로 방향을 다시 정하기 위해 사용

            detectPos.localPosition = detectLocalPos; // 수정된 pos를 DetectPos 에 다시 적용
        }

        if (attackPos != null)
        {
            Vector3 attackLocalPos = attackPos.localPosition;

            attackLocalPos.x = Mathf.Abs(attackLocalPos.x) * patrolDir;

            attackPos.localPosition = attackLocalPos;
        }
    }

    private void StopMove()
    {
        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }

        if (anim != null)
        {
            anim.SetBool("moveBool", false);
        }
    }

    // EnemyBase에서 죽을 때 호출하도록 연결할 수 있음
    public void Die()
    {
        if (isDead) // 중복 사망 처리 방지
        {
            return;
        }

        isDead = true;
        isHurt = false;
        isAttacking = false;

        if (enemyHealthBar != null) // 사망 시 체력바 숨김 (# 체력바 관련)
        {
            enemyHealthBar.gameObject.SetActive(false);
        }

        if (enemyBase != null) // 아이템 떨어뜨리는 걸 위한
        {
            enemyBase.Dead();
        }

        if (anim != null)
        {
            anim.speed = 1f; // 빙결 및 둔화 애니메이션 속도 복구

            anim.SetBool("moveBool", false);

            anim.ResetTrigger("hit"); // 기존 피격 신호 초기화
            anim.ResetTrigger("attack"); // 기존 공격 신호 초기화

            anim.SetTrigger("dead");
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        if (col != null)
        {
            col.enabled = false;
        }

        Debug.Log("슬라임 사망");
    }

    public void DestroySlime() // 슬라임 사망 후 사라지게 하는 이벤트
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        if (detectPos != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(detectPos.position, detectBoxSize);
        }

        if (attackPos != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(attackPos.position, attackBoxSize);
        }

        Gizmos.color = Color.green;

        Vector3 leftPos = Application.isPlaying
            ? new Vector3(leftPatrolX, transform.position.y, transform.position.z)
            : transform.position + Vector3.left * patrolDistance;

        Vector3 rightPos = Application.isPlaying
            ? new Vector3(rightPatrolX, transform.position.y, transform.position.z)
            : transform.position + Vector3.right * patrolDistance;

        Gizmos.DrawLine(leftPos, rightPos);
        Gizmos.DrawWireSphere(leftPos, 0.15f);
        Gizmos.DrawWireSphere(rightPos, 0.15f);
    }
}