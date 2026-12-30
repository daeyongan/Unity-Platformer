using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class Stage1Boss : MonoBehaviour
{
    [Header("보스전 시작 연출")]
    public float bossStartRange = 6f;
    public float standUpTime = 1.5f;
    private bool bossBattleStarted = false;
    private bool isStandingUp = false;

    [Header("체력")]
    public int maxHp = 1000;
    public int currentHp;
    public EnemyHealthBar enemyHealthBar; // # 체력바 관련

    [Header("대상")]
    public Transform player;

    [Header("대상 감지")]
    public float detectRange = 12f;

    [Header("이동")]
    public float moveSpeed = 3.5f;
    public float stopDistance = 1.5f; // 때리면 닿는 거리에 멈추게

    [Header("추적 중 랜덤 멈춤")]
    public float minMoveTime = 1.5f;
    public float maxMoveTime = 3f;
    public float minStopTime = 0.3f;
    public float maxStopTime = 0.8f;
    private float chaseTimer = 0f;
    private bool isChaseStopping = false;

    [Header("공격")]
    public float attackRange = 2.2f; // 공격 시작하는 거리 기준
    public float attackCoolTime = 2f;
    public int attackDamage = 10;

    private bool isAttacking = false;
    private float lastAttackTime = -999f;

    [Header("공격 판정")]
    public Transform attack1Pos;
    public Vector2 attack1BoxSize = new Vector2(1.8f, 2.5f);

    public Transform attack2Pos;
    public Vector2 attack2BoxSize = new Vector2(1.8f, 2.5f);

    public Transform attack3Pos;
    public Vector2 attack3BoxSize = new Vector2(2.5f, 0.7f);

    public Transform attack4Pos;
    public Vector2 attack4BoxSize = new Vector2(3.5f, 2.5f);

    public LayerMask playerLayer;

    [Header("콜라이더 반전")]
    public float colliderOffsetX;

    [Header("공격범위 반전")]
    public float attack1OffsetX = 0.2f;
    public float attack2OffsetX = 0.2f;
    public float attack3OffsetX = 0.25f;
    public float attack4OffsetX = 0.25f;

    [Header("피격")]
    public float knockbackPower = 2f;
    public float knockbackTime = 0.15f;

    private bool isHurt = false;
    private bool isDead = false;
    public bool IsDead => isDead;

    [Header("패턴 잠금")]
    public bool isPatternLocked = false;

    [Header("플레이어 장풍 회피 구르기")]
    public float AvoidFireBallRollChance = 0.7f;
    public float rollSpeed = 6f;
    public float rollTime = 0.4f;
    private bool isRolling = false;

    [Header("2페이즈")]
    public int phase = 1;
    public float phase2HpRate = 0.5f;
    public float phase2StartTime = 1.5f;
    private bool isPhaseChanging = false; // 지금 2페이즈 전환 연출 중인지

    [Header("귀환 포탈")]
    public GameObject returnPortalPrefab;
    public Transform returnPortalPos;

    private SpriteRenderer sr;
    private Animator anim;
    private Rigidbody2D rb;
    private Collider2D col;
    private EnemyBase enemyBase;
    private PlayerAttack playerAttack;
    private PlayerHealth playerHealth;
    private BossGroundWavePattern groundWavePattern;
    private EnemyStatusEffect enemyStatusEffect;
    private BossAirDropPattern airDropPattern;

    public PlayerAttack PlayerAttack => playerAttack;

    private AudioSource audioSource;
    [Header("기본 공격 효과음")]
    public AudioClip attack1Sound;
    public AudioClip attack2Sound;
    public AudioClip attack3Sound;
    public AudioClip attack4Sound;

    [Header("배경음악")]
    public AudioSource BGMAudio;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        enemyBase = GetComponent<EnemyBase>();
        groundWavePattern = GetComponent<BossGroundWavePattern>();
        enemyStatusEffect = GetComponent<EnemyStatusEffect>();
        airDropPattern = GetComponent<BossAirDropPattern>();

        //if (player != null) // 지운 이유 : 플레이어가 다른 씬에서 넘어와서 이게 제대로 실행되지 않아서 void Start로 옮김
        //{
        //    playerAttack = player.GetComponent<PlayerAttack>();
        //    playerHealth = player.GetComponent<PlayerHealth>();
        //}

        currentHp = maxHp;

        if (enemyHealthBar != null) // # 체력바 관련
        {
            enemyHealthBar.UpdateHealth(currentHp, maxHp); // 게임 시작 시 체력바 가득 찬 상태로 표시
        }

        audioSource = GetComponent<AudioSource>();
    }

    public void PlayAttackSound(AudioClip sound) // 보스 공격 효과음 재생
    {
        if (audioSource != null && sound != null)
        {
            audioSource.PlayOneShot(sound);
        }
    }

    private void OnEnable()
    {
        if (enemyBase != null)
        {
            enemyBase.OnHit += TakeBossDamage;
        }
    }

    private void OnDisable()
    {
        if (enemyBase != null)
        {
            enemyBase.OnHit -= TakeBossDamage;
        }
    }

    void Start() // 다른씬에 있는 Player오브젝트를 할당하여 인식하기 위해 추가
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player"); // 현재 게임에 존재하는 오브젝트 중 Player 태크를 가진 오브젝트를 찾음

        if (playerObject != null)
        {
            player = playerObject.transform; // 찾은 Player의 Transform 을 몬스터 스크립트의 player 변수에 저장

            playerAttack = playerObject.GetComponent<PlayerAttack>(); // 플레이어가 다른씬에서 넘어와서 Awake에 넣는 것 보다 Start에 넣는게 제대로 실행됨.
            playerHealth = playerObject.GetComponent<PlayerHealth>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            return;
        }

        if (bossBattleStarted == false) // 보스전 처음 시작 관련
        {
            CheckBossBattleStart();
            return;
        }

        if (isStandingUp) // 보스전 처음 시작 관련
        {
            return;
        }

        if (playerHealth != null && playerHealth.IsDead)
        {
            WaitWhenPlayerDead();
            return;
        }

        if (isPhaseChanging) // 2페이즈 관련
        {
            return;
        }

        if (isPatternLocked) // 패턴 사용 중이면 이동멈춤, 달리기 애니 끔, 기본공격/추적 실행 안함.
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            anim.SetBool("runBool", false);
            return;
        }

        if (enemyStatusEffect != null && enemyStatusEffect.isFrozen) // # 상태이상 관련 코드
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            anim.SetBool("runBool", false);
            anim.speed = 0f;
            return;
        }

        if (anim != null && enemyStatusEffect != null) // # 상태이상 애니도 느려지게 하는 코드
        {
            anim.speed = enemyStatusEffect.attackSpeedMultiplier;
        }
        else if (anim != null) // 혹시 EnemyStatusEffect가 없는 적 한정으로 그런 적은 그냥 기본 속도(1배)로 재생하게 만든 안전장치
        {
            anim.speed = 1f;
        }

        if (isHurt)
        {
            return;
        }

        if (isAttacking)
        {
            return;
        }

        if (isRolling) // 구르기
        {
            return;
        }

        LookAtPlayer();

        //CheckGroundWavePattern();

        UpdateChaseStopTimer();
        MoveToPlayer();
        CheckAttack();
    }

    private void CheckBossBattleStart() // 보스전 시작 전
    {
        if (player == null)
        {
            return;
        }

        float distance = Mathf.Abs(player.position.x - transform.position.x);
        // 플레이어의 X 위치 - 보스의 X 위치. Math.Abs는 양의 절댓값을 구하기 위해. 플레이어가 왼쪽에 있든 오른쪽에 있든 두 오브젝트 사이의 거리만 양수로 구한다

        if (distance <= bossStartRange)
        {
            StartCoroutine(BossStandUpRoutine());
        }
    }

    private IEnumerator BossStandUpRoutine() // 보스전 시작 전
    {
        bossBattleStarted = true; // 보스전 시작 처리
        isStandingUp = true; // 일어나는 중 처리
        isPatternLocked = true; // 보스 행동 잠금

        if (enemyBase != null)
        {
            enemyBase.ignoreHit = true; // 일어나는 중에는 피격 자체를 무시 (데미지 텍스트/ 피격 애니메이션도 안 나옴)
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero; // 보스 움직임 정지
        }

        if (anim != null)
        {
            anim.SetBool("runBool", false);
            anim.SetTrigger("standUp");
        }

        yield return new WaitForSeconds(standUpTime); // 일어나는 애니 시간만큼 기다림

        isStandingUp = false; // 일어나는 중 종료
        isPatternLocked = false; // 보스 행동 잠금 해제

        if (enemyBase != null)
        {
            enemyBase.ignoreHit = false; // 피격 가능 상태로 변경
        }
    }

    private void LookAtPlayer()
    {
        if (player == null || sr == null)
        {
            return;
        }

        //if (player.position.x < transform.position.x) // 아래와 같은 의미
        //{
        //    sr.flipX = true;
        //}
        //else
        //{
        //    sr.flipX = false;
        //}

        //sr.flipX = player.position.x < transform.position.x; // 위와 같은 의미

        bool isLeft = player.position.x < transform.position.x;
        SetDirection(isLeft);
    }

    private void UpdateChaseStopTimer() // 추적 중 랜덤 멈춤
    {
        chaseTimer -= Time.deltaTime;

        if (chaseTimer > 0f)
        {
            return;
        }

        isChaseStopping = !isChaseStopping;

        if (isChaseStopping)
        {
            chaseTimer = Random.Range(minStopTime, maxStopTime);
        }
        else
        {
            chaseTimer = Random.Range(minMoveTime, maxMoveTime);
        }
    }

    private void MoveToPlayer()
    {
        if (player == null || rb == null)
        {
            anim.SetBool("runBool", false);
            return;
        }

        float distance = Mathf.Abs(player.position.x - transform.position.x);

        if (isChaseStopping)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            anim.SetBool("runBool", false);
            return;
        }

        if (distance > detectRange) // 보스 추적 대상 감지
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            anim.SetBool("runBool", false);
            return;
        }

        if (distance <= stopDistance)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            anim.SetBool("runBool", false);
            return;
        }

        float dir = player.position.x < transform.position.x ? -1f : 1f;

        float speedMultiplier = 1f; // #여기부터 바로 밑 주석까지 상태이상 추가 코드

        if (enemyStatusEffect != null)
        {
            speedMultiplier = enemyStatusEffect.moveSpeedMultiplier;
        }

        rb.velocity = new Vector2(dir * moveSpeed * speedMultiplier, rb.velocity.y);

        //rb.velocity = new Vector2(dir * moveSpeed, rb.velocity.y); // 상태이상 추가하기 이전 코드
        anim.SetBool("runBool", true);
    }

    private void CheckAttack()
    {
        if (player == null)
        {
            return;
        }

        if (playerAttack != null && playerAttack.IsAttacking) // 플레이어가 콤보 중에는 적이 때리지 못하게 막는
        {
            return;
        }

        float distance = Mathf.Abs(player.position.x - transform.position.x);

        if (distance <= attackRange)
        {
            float attackMultiplier = 1f; // #상태이상 관련코드

            if (enemyStatusEffect != null)
            {
                attackMultiplier = enemyStatusEffect.attackSpeedMultiplier;
            }

            float realAttackCoolTime = attackCoolTime / attackMultiplier;

            if (Time.time - lastAttackTime >= realAttackCoolTime)
            {
                StartAttack();
            }

        }
    }

    private void StartAttack()
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }

        if (anim != null)
        {
            anim.SetBool("runBool", false);

            anim.ResetTrigger("attack");
            anim.SetTrigger("attack");
        }
    }

    public void EndAttack()
    {
        isAttacking = false;

        //if (rb != null)
        //{
        //    rb.velocity = new Vector2(0f, rb.velocity.y);
        //}
    }

    public void BossAttack1Hit()
    {
        PlayAttackSound(attack1Sound);
        BossAttackHit(attack1Pos, attack1BoxSize);
    }

    public void BossAttack2Hit()
    {
        PlayAttackSound(attack2Sound);
        BossAttackHit(attack2Pos, attack2BoxSize);
    }

    public void BossAttack3Hit()
    {
        PlayAttackSound(attack3Sound);
        BossAttackHit(attack3Pos, attack3BoxSize);
    }

    public void BossAttack4Hit()
    {
        PlayAttackSound(attack4Sound);
        BossAttackHit(attack4Pos, attack4BoxSize);
    }

    public void BossAttackHit(Transform pos, Vector2 boxSize)
    {
        if (pos == null)
        {
            return;
        }

        Collider2D hit = Physics2D.OverlapBox(pos.position, boxSize, 0f, playerLayer); // (박스위치, 박스크기, 박스회전각도, 어떤 레이어에서 검사할지)

        if (hit != null)
        {
            Debug.Log("플레이어 피격");

            // 나중에 PlayerHealth 같은 체력 스크립트 만들면 여기서 호출
            PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage, transform);
            }
        }
    }

    public void TakeBossDamage(int damage)
    {
        if (isDead)
        {
            return;
        }

        if (bossBattleStarted == false || isStandingUp) // 보스전 시작 전 또는 일어나는 중엔 데미지 받지 않음
        {
            return;
        }

        if (isPatternLocked) // 바닥 장풍 준비/시전 중에는 데미지와 넉백 무시 (근데 EnemyBase에서도 막아줘야 해서 ignoreHit 도 씀)
        {
            return; // EnemyBase.ignoreHit 설정을 혹시 깜빡했거나, 다른 경로로 TakeBossDamage() 가 직접 호출됐을 대 막아주는 2차 안전장치
        }

        currentHp -= damage;

        if (currentHp < 0) // 체력이 음수가 되지 않도록 (# 체력바 관련)
        {
            currentHp = 0;
        }

        if (enemyHealthBar != null) // 체력바 갱신 (# 체력바 관련)
        {
            enemyHealthBar.UpdateHealth(currentHp, maxHp);
        }

        Debug.Log("보스 현재 체력 : " + currentHp);

        if (currentHp <= 0) // 아래와 위치변경한 이유는 보스가 1페이즈에서 강한 공격을 받아 한 번에 죽었을 때 2페이즈 전환 신호와 사망 신호가 동시에 들어가는 걸 방지하기 위해 사망 여부를 먼저 검사.
        {
            Die();
            return;
        }

        CheckPhaseChange(); // 2페이즈 함수를 체력이 깎인 뒤에 넣었음.

        Hurt();
    }

    private void Hurt()
    {
        if (isHurt)
        {
            return;
        }

        isHurt = true;

        isAttacking = false; // 피격 당하면 공격 상태 강제 해제

        if (anim != null)
        {
            anim.SetBool("runBool", false);

            //anim.ResetTrigger("hurt");
            //anim.SetTrigger("hurt");
        }

        if (rb != null && player != null)
        {
            float dir = transform.position.x < player.position.x ? -1f : 1f;
            rb.velocity = new Vector2(dir * knockbackPower, rb.velocity.y);
        }

        //Invoke(nameof(EndHurt), knockbackTime); // 아래와 같은 의미
        Invoke("EndHurt", knockbackTime); // 위와 같은 의미 (원래 알던 익숙한 개념이라 이걸로 씀)
    }

    private void EndHurt()
    {
        isHurt = false;
        isAttacking = false;

        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
    }

    private void Die()
    {
        isDead = true;

        if (BGMAudio != null) // 보스 사망 시 배경음악 정지
        {
            BGMAudio.Stop();
        }

        if (enemyHealthBar != null) // 사망 시 체력바 숨김
        {
            enemyHealthBar.gameObject.SetActive(false);
        }

        if (enemyBase != null) // 사망 시 템 떨어뜨리는 것 관련때문에
        {
            enemyBase.Dead();
        }

        if (anim != null)
        {
            //anim.SetBool("moveBool", false);

            anim.speed = 1f; // 애니메이션 속도 정상 복구

            anim.SetBool("runBool", false); // 수정: moveBool → runBool

            anim.ResetTrigger("hit");
            anim.ResetTrigger("attack");
            anim.ResetTrigger("roll");
            anim.ResetTrigger("phase2Start");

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

        // 보스 사망 시 귀환 포탈 생성 (추가)
        Instantiate(returnPortalPrefab, returnPortalPos.position, Quaternion.identity);

        Debug.Log("보스 사망");
    }

    private void SetDirection(bool isLeft)
    {
        sr.flipX = isLeft;

        if (isLeft)
        {
            col.offset = new Vector2(-colliderOffsetX, col.offset.y);

            if (attack1Pos != null)
            {
                attack1Pos.localPosition = new Vector2(-attack1OffsetX, attack1Pos.localPosition.y);
            }

            if (attack2Pos != null)
            {
                attack2Pos.localPosition = new Vector2(-attack2OffsetX, attack2Pos.localPosition.y);
            }

            if (attack3Pos != null)
            {
                attack3Pos.localPosition = new Vector2(-attack3OffsetX, attack3Pos.localPosition.y);
            }

            if (attack4Pos != null)
            {
                attack4Pos.localPosition = new Vector2(-attack4OffsetX, attack4Pos.localPosition.y);
            }
        }
        else
        {
            col.offset = new Vector2(colliderOffsetX, col.offset.y);

            if (attack1Pos != null)
            {
                attack1Pos.localPosition = new Vector2(attack1OffsetX, attack1Pos.localPosition.y);
            }

            if (attack2Pos != null)
            {
                attack2Pos.localPosition = new Vector2(attack2OffsetX, attack2Pos.localPosition.y);
            }

            if (attack3Pos != null)
            {
                attack3Pos.localPosition = new Vector2(attack3OffsetX, attack3Pos.localPosition.y);
            }

            if (attack4Pos != null)
            {
                attack4Pos.localPosition = new Vector2(attack4OffsetX, attack4Pos.localPosition.y);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if (attack1Pos != null)
        {
            Gizmos.DrawWireCube(attack1Pos.position, attack1BoxSize);
        }

        Gizmos.color = Color.yellow;
        if (attack2Pos != null)
        {
            Gizmos.DrawWireCube(attack2Pos.position, attack2BoxSize);
        }

        Gizmos.color = Color.green;
        if (attack3Pos != null)
        {
            Gizmos.DrawWireCube(attack3Pos.position, attack3BoxSize);
        }

        Gizmos.color = Color.cyan;
        if (attack4Pos != null)
        {
            Gizmos.DrawWireCube(attack4Pos.position, attack4BoxSize);
        }
    }

    private void WaitWhenPlayerDead() // 플레이어가 죽으면 보스 동작 멈춤
    {
        isAttacking = false;

        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }

        if (anim != null)
        {
            anim.SetBool("runBool", false);
        }
    }

    public bool TryAvoidFireBall(bool isComboSpecial)
    {
        // 콤보 장풍이면 회피 안 함
        if (isComboSpecial)
        {
            return false;
        }

        if (isDead || isHurt || /*isAttacking ||*/ isPatternLocked || isRolling || isPhaseChanging) // 이런 것들 중일 땐 장풍회피 안하게
        {
            return false;
        }

        if (Random.value > AvoidFireBallRollChance)
        {
            return false;
        }

        StartCoroutine(TryAvoidFireBallRoutine());
        return true;
    }

    private IEnumerator TryAvoidFireBallRoutine()
    {
        isRolling = true;

        if (enemyBase != null)
        {
            enemyBase.ignoreHit = true;
        }

        if (anim != null)
        {
            anim.SetBool("runBool", false);
            anim.SetTrigger("roll");
        }

        float dir = sr.flipX ? -1f : 1f;
        //float dir = Random.value < 0.5f ? -1f : 1f; // 이건 50대50 확률로 왼쪽 혹은 오른쪽으로 구르게 하는 코드

        if (rb != null)
        {
            rb.velocity = new Vector2(dir * rollSpeed, rb.velocity.y);
        }

        yield return new WaitForSeconds(rollTime);

        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }

        if (enemyBase != null)
        {
            enemyBase.ignoreHit = false;
        }

        isRolling = false;
    }

    public bool CanUsePattern()
    {
        if (isDead || isHurt || isRolling || isPatternLocked || isAttacking) // isAttacking은 기본공격 중에 패턴을 못쓰게 하기 위해 추가
        {
            return false;
        }

        if (enemyStatusEffect != null && enemyStatusEffect.isFrozen) // 얼어붙은 상태에서는 패턴 사용 금지
        {
            return false;
        }

        if (playerHealth != null && playerHealth.IsDead)
        {
            return false;
        }

        if (playerAttack != null && playerAttack.IsAttacking)
        {
            return false; // 플레이어가 공격/콤보 중이면 점프하강패턴을 시작하지 않음.
        }

        return true;
    }

    private void CheckPhaseChange()
    {
        if (phase != 1)
        {
            return;
        }

        if (currentHp <= maxHp * phase2HpRate)
        {
            StartCoroutine(Phase2StartRoutine());
        }
    }

    private IEnumerator Phase2StartRoutine()
    {
        phase = 2;
        isPhaseChanging = true; // 2페이즈 전환 중 상태로 만듦
        isPatternLocked = true;

        if (enemyBase != null)
        {
            enemyBase.ignoreHit = true; // 2페이즈 전환 애니 중에는 피격 무시
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        if (anim != null)
        {
            anim.SetBool("runBool", false);
            anim.ResetTrigger("phase2Start");
            anim.SetTrigger("phase2Start");
        }

        yield return new WaitForSeconds(phase2StartTime); // 2페이즈 진입 애니 시간만큼 기다림

        isPhaseChanging = false; // 2페이즈 전환 종료
        isPatternLocked = false;

        if (enemyBase != null)
        {
            enemyBase.ignoreHit = false;
        }
    }
}
