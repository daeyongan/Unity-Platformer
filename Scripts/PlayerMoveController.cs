using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveController : MonoBehaviour
{
    Rigidbody2D rb;
    CapsuleCollider2D col;
    SpriteRenderer sr;
    Animator anim;

    public float moveSpeed; 

    [Header("대쉬")]
    public float dashSpeed;
    public float dashDuration = 0.1f; // 대쉬 지속시간
    public float doubleTapTime = 0.2f; // 더블탭 인정 시간

    private float dashTime; // 현재 남은 대쉬 시간
    private bool isDash;
    private float dashDir; // 대쉬 방향 저장

    private float lastRightTapTime = -1f; // if (Time.time - lastRightTapTime <= doubleTapTime) 처음엔 이 조건문이 충족되지 않게해서 대쉬가 막히게 하기 위해
    private float lastLeftTapTime = -1f;

    public float dashCoolTime = 0.5f; // 대쉬 후 다시 대쉬 가능해질 때까지 기다릴 시간 (## 후딜관련)
    private float lastDashTime = -999f; // 마지막으로 대쉬를 시작한 시간 (## 후딜관련)
    // 아주 예전 시간으로 시작시키기 위한 임의의 초기값 (아직 한 번도 대쉬한 적 없다고 가정하고, 마지막 대쉬 시간은 아주 옛날로 해두는)

    // 대쉬 후 잠시 멈춤
    public float dashSlowDuration = 0.1f; // 대쉬 후 느려지는 지속시간
    public float dashSlowMultiplier = 0.1f; // 10 % 속도
    private float dashSlowTime; // 현재 남은 후딜 시간 (지금 느려지는 시간이 얼마나 남아있는가를 저장하는 변수)
    private bool isDashSlow;

    [Header("바닥체크")]
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.1f;

    [Header("점프")]
    public float jumpForce;
    public float coyoteTime = 0.1f; // 땅을 떠난 뒤에도 점프를 허용할 시간
    private float coyoteTimeCounter; // 현재 남아있는 코요테타임
    public float jumpBufferTime = 0.1f; // 점프 입력을 잠깐 기억할 시간 (누르는 순간 공중에서도 0.1초 동안은 점프를 예약함)
    private float jumpBufferCounter; // 현재 남아있는 점프 버퍼 시간

    [Header("앉기")]
    private bool isCrouching;
    public bool IsCrouching => isCrouching;
    // 원래 콜라이더 값 저장용
    private Vector2 originalColliderSize;
    private Vector2 originalColliderOffset;
    // 앉았을 때 콜라이더 값
    public Vector2 crouchColliderSize;
    public Vector2 crouchColliderOffset;

    [Header("적 머리 위 밀어내기")]
    public float enemyPushSpeed = 5f; // 적 위에서 밀려날 때의 속도
    private bool pushOffEnemy; // 이번 FixedUpdate에서 적 머리 위 밀어내기를 할 것인가?
    private float pushOffDir; // 어느 방향으로 밀어낼지 저장

    [Header("물리 재질")]
    public PhysicsMaterial2D groundMaterial;
    public PhysicsMaterial2D airMaterial;
    private float originalGravityScale; // 원래 중력값 저장 (경사면에서 정지 중 미끄러짐 방지용)
    private bool isGroundStopped;       // 지상에서 정지 중인지 (경사면에서 정지 중 미끄러짐 방지용)

    // 스프라이트 따라 콜라이더 반전 조정용
    [Header("콜라이더 반전")]
    public float colliderOffsetX;

    private bool onGroundbool;
    public bool OnGroundbool => onGroundbool; // 다른 스크립트에서도 플레이어가 바닥에 있는지 확인할 수 있도록 하되, 다른 스크립트에서 그 값을 마음대로 변경하지 못하게 하기 위해서

    private bool pressSpacebool;

    PlayerAttack playerAttack;
    PlayerHealth playerHealth;

    // 스프라이트 중심이 아닌 캐릭터 중심으로 방향전환을 위해
    public Transform visual;
    public float spriteOffsetX;

    public ShopNPC shopNPC;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
        pressSpacebool = false;
        sr.flipX = false;

        col = GetComponent<CapsuleCollider2D>();

        originalColliderSize = col.size;
        originalColliderOffset = col.offset;

        // 다른 스크립트
        playerAttack = GetComponent<PlayerAttack>();
        playerHealth = GetComponent<PlayerHealth>();

        originalGravityScale = rb.gravityScale; // 이렇게 하면 원래 중력값이 1이든 3이든 저장 가능 (경사면에서 정지 중 미끄러짐 방지용)
    }

    // Update is called once per frame
    void Update()
    {
        if ((shopNPC != null && shopNPC.IsShopOpen()) || DungeonPortal.isDungeonConfirmOpen == true) // 상점UI 열려 있을 땐 이동 차단
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        //if (playerAttack != null && playerAttack.currentAttack == PlayerAttack.AttackState.Special && playerAttack.currentAttack == PlayerAttack.AttackState.SuperSpecial) // FixedUpdate 이외에 Update에서부터 막기위해
        //{
        //    return;
        //}

        // 점프입력
        if ((Input.GetKeyDown(KeyCode.Space) || (Input.GetKeyDown(KeyCode.UpArrow))) && !isCrouching) //&& coyoteTimeCounter > 0f) //&& onGroundbool == true)
        {
            jumpBufferCounter = jumpBufferTime; // 이제 스페이스를 누르면 바로 점프확정이 아니라 점프예약입력이 jumpBufferCounter에 잠깐 저장됨.
            //pressSpacebool = true;
        }

        // 대쉬입력
        CheckDoubleTapDash();

        // 앉기 입력
        if (Input.GetKey(KeyCode.DownArrow) && onGroundbool)
        {
            isCrouching = true;
        }
        else
        {
            isCrouching = false;
        }
    }

    void FixedUpdate()
    {
        float h = Input.GetAxisRaw("Horizontal");

        if (isGroundStopped) // 매 물리 프레임마다 먼저 원래 중력을 복구하고, 이후 지상 정지 상태인 경우에만 중력을 0으로 설정 (경사면에서 정지 중 미끄러짐 방지용)
        {
            rb.gravityScale = originalGravityScale; 
            isGroundStopped = false;
        }

        // (#1 바닥체크)  CapsuleCollider2D의 맨 아래 중앙에서 아래로 Raycast
        Vector2 rayOrigin = new Vector2(col.bounds.center.x, col.bounds.min.y); // transform.position은 캐릭터 중심일 수도 있음. 그런데 바닥 체크는 발밑에서 해야 정확함. 그래서 col.bounds.center.x = 콜라이더 가로 중앙, col.bounds.min.y = 콜라이더의 맨 아래
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, groundCheckDistance, groundLayer); // (레이 시작점, 레이 방향, 레이 길이, 레이어)
        onGroundbool = hit.collider != null;

        UpdatePhysicsMaterial(); // Friction을 바닥,공중 두개를 넣어 오류를 잡기 위해

        if (playerHealth != null && playerHealth.IsHurt) // 이 스크립트의 이동속도에서 PlayerHealth의 넉백 속도를 덮어쓰지 않게 하기 위해
        {
            return;
        }

        // 적 머리 위 착지 못하게 하기
        if (pushOffEnemy)
        {
            rb.velocity = new Vector2(pushOffDir * enemyPushSpeed, rb.velocity.y);
            pushOffEnemy = false;
            return; // 일반 이동 코드가 덮어쓰지 못하게 막기 위해서
        }

        // (#2 코요테타임, 점프버퍼)
        anim.SetBool("groundBool", onGroundbool); // 점프 뒤 다시 점프했을 때 멈춤현상 버그
        // 공중에서 다른애니 이후 fall애니로 전환 가능하게 하는 핵심

        if (onGroundbool)
        {
            coyoteTimeCounter = coyoteTime;   // 땅에 있으면 코요테타임 다시 채움
        }
        else
        {
            coyoteTimeCounter -= Time.fixedDeltaTime; // 공중이면 점점 감소
        }

        if (jumpBufferCounter > 0f)
        {
            jumpBufferCounter -= Time.fixedDeltaTime;
        }

        // (#3 앉기)
        anim.SetBool("crouchBool", isCrouching); // 괄호 끝 ( ,siCrouching) 이게 true일 때만 실행 

        if (isCrouching)
        {
            col.size = crouchColliderSize;
            col.offset = new Vector2(col.offset.x, crouchColliderOffset.y);
        }
        else
        {
            col.size = originalColliderSize;
            col.offset = new Vector2(col.offset.x, originalColliderOffset.y);
        }

        // (#4 이동 상태 처리 (대쉬, 대쉬 후 슬로우, 일반이동))
        if (isDash) // 대쉬 시간 감소
        {

            //rb.velocity = new Vector2(dashDir * dashSpeed, rb.velocity.y);

            if (onGroundbool)
            {
                // Vector2 slopeDir : Vector2 자료형. X값과 Y값을 함께 가지고 있는 변수. slopeDir.x : x방향 성분
                Vector2 slopeDir = Vector2.Perpendicular(hit.normal).normalized; // 바닥 법선에 직각인 방향, 즉 경사면을 따라가는 방향 구하기
                // hit.normal : Raycast가 바닥에 맞았을 때 얻는 법선 벡터(normal(바닥에 수직))  *법선벡터: 그 표면에서 수직으로 튀어나온 방향
                // Vector2.Perpendicular(hit.normal) : 법선벡터에 직각인 방향을 구하는 것.   normal = 바닥에 수직(바닥에서 위로 솟은 방향), Perpendicular(normal) = 바닥을 따라가는 방향
                // .normalized : 벡터의 길이를 1로 맞추는 것으로 X성분과 Y성분은 각각 -1에서 1 사이의 값만 가질 수 있음. 방향만 필요하고 길이는 나중에 dashSpeed로 따로 정할 거기 때문.
                // hit.normal : 바닥에 수직인 방향.  Perpendicular(...) : 그 벡터에 직각인 방향.  결과 : 바닥을 따라가는 방향

                // 1번 방법 : 오르막길 대쉬가 내리막길과 동일하지만 부딪혀서 위로 튐
                if ((dashDir > 0 && slopeDir.x < 0) || (dashDir < 0 && slopeDir.x > 0)) // slopeDir.x와 slopeDir은 자료형이 달라서 대신 못씀 [slopeDir: (-0.8, -0.6) Vector2] [slopDir.x : -0.8 float]
                {
                    slopeDir = -slopeDir;
                }

                //// 2번 방법 : 오르막길 대쉬가 무의미 하지만 위로 튀진 않음
                //if (dashDir > 0)
                //{
                //    slopeDir.x = Mathf.Abs(slopeDir.x); // slopeDir의 x값을 무조건 양수로 만듦 (Vector2.Perpendicular()로 구한 방향은 직각 방향이긴 한데, 어느 쪽이 나올지는 상황에 따라 반대일 수도 있어서)
                //}
                //else
                //{
                //    slopeDir.x = -Mathf.Abs(slopeDir.x);
                //}

                float slopeAdjustedDashSpeed = dashSpeed / Mathf.Abs(slopeDir.x); //경사면에서 대시할 때 수평 이동 속도가 느려지는 현상을 보정

                rb.velocity = slopeDir * slopeAdjustedDashSpeed; // + Vector2.down * 1f; //이건 경사로 오르막길 대쉬 시 뜨는 현상을 제거하려고 해봄
                // 이렇게 결과적으로 평지대쉬랑 X속도의 값이 같은데 이렇게 하는 이유가 Y속도는 달라지기 때문. (이 코드의 slopeDir * 는 위의 조건문으로 음수 또는 양수가 됨)
            }
            else
            {
                rb.velocity = new Vector2(dashDir * dashSpeed, rb.velocity.y);
            }

            dashTime -= Time.fixedDeltaTime;

            if (dashTime <= 0f)
            {
                isDash = false;
                dashTime = 0f;

                isDashSlow = true;
                dashSlowTime = dashSlowDuration;
            }
        }
        else if (isDashSlow) // 대쉬 후 느려짐
        {
            if (onGroundbool) // 이렇게 조건문으로 나누니 오르막길 대쉬 후 붕뜸 현상이 사라짐
            {
                rb.velocity = new Vector2(h * moveSpeed * dashSlowMultiplier, 0f);
            }
            else
            {
                rb.velocity = new Vector2(h * moveSpeed * dashSlowMultiplier, rb.velocity.y);
            }


            dashSlowTime -= Time.fixedDeltaTime;

            if (dashSlowTime <= 0f)
            {
                isDashSlow = false;
                dashSlowTime = 0f;
            }
        }
        else // 일반 이동 + 공격 시 이동
        {
            if ((playerAttack.isAttackingA || playerAttack.isAttackingB) && OnGroundbool == true) // AB 공격 시 이동 관련. OnGroundbool은 점프시 이동제한을 풀기위함.
            {
                rb.velocity = new Vector2(0f, rb.velocity.y);
            }
            else if (playerAttack.isAttackingC) // C 공격 시 이동 관련
            {
                if (h > 0 && sr.flipX == false)
                {
                    ////if (onGroundbool)  //삼항연산자가 아닌 그냥 조건문으로 썼을 때
                    ////{
                    ////    rb.velocity = new Vector2(0.5f, rb.velocity.y);
                    ////}
                    ////else
                    ////{
                    ////    rb.velocity = new Vector2(h * moveSpeed, rb.velocity.y);
                    ////}

                    //rb.velocity = onGroundbool ? new Vector2(0.5f, rb.velocity.y) : new Vector2(h * moveSpeed, rb.velocity.y); // 삼항연산자로 썼을 때           

                    rb.velocity = new Vector2(0.5f, rb.velocity.y); // 위 코드를 무시하고 그냥 이렇게 단순화 해도 되는 이유는 애초에 PlayerAttack스크립트에는 공중에선 C공격이 안되게 해놨기 때문
                }
                else if (h < 0 && sr.flipX == true)
                {
                    //if (onGroundbool)  //삼항연산자로 공중에선 움직일 수 있게 하자
                    //{
                    //    rb.velocity = new Vector2(-0.5f, rb.velocity.y);
                    //}
                    //else
                    //{
                    //    rb.velocity = new Vector2(h * moveSpeed, rb.velocity.y);
                    //}

                    rb.velocity = new Vector2(-0.5f, rb.velocity.y); // 위 코드를 무시하고 그냥 이렇게 단순화 해도 되는 이유는 애초에 PlayerAttack스크립트에는 공중에선 C공격이 안되게 해놨기 때문
                }
            }
            else if (playerAttack.isAttackingD) // D 공격 시 이동 관련
            {
                if (onGroundbool && sr.flipX == false)
                {
                    rb.velocity = new Vector2(7f, rb.velocity.y);
                }
                else if (onGroundbool && sr.flipX == true)
                {
                    rb.velocity = new Vector2(-7f, rb.velocity.y);
                }
            }

            else // 일반 이동
            {
                if (isCrouching)
                {
                    rb.velocity = new Vector2(0f, rb.velocity.y);
                }
                else if (onGroundbool && h != 0)
                {
                    Vector2 slopeDir = Vector2.Perpendicular(hit.normal).normalized;
                    // hit.normal : 법선벡터. 바닥이 지금 어떤 각도로 기울어져 있는지 알려주는 정보  // slopeDir : 법선에 직각인 방향 (바닥면을 따라가는 방향)

                    // 입력 방향에 맞게 slopeDir 방향을 맞추는 코드 (경사면 대쉬 관련코드랑 다른점은 X,Y값을 모두 반전시킴)
                    if ((h > 0 && slopeDir.x < 0) || (h < 0 && slopeDir.x > 0)) // (h > 0 && slopeDir.x < 0) : 플레이어는 오른쪽으로 가고 싶어 하는데 현재 slopeDir 의 x방향은 왼쪽이다. 경사면 방향 벡터가 입력과 반대 방향을 보고 있는 상태
                    {
                        slopeDir = -slopeDir; // 벡터에 마이너스를 붙이면 방향이 정반대로 뒤집힘 (예시 (0.7, 0.7) >> (-0.7, -0.7))
                    }

                    float slopeAdjustedSpeed = moveSpeed / Mathf.Abs(slopeDir.x); // 경사면에서 느려지는 걸 보정하는 코드
                    rb.velocity = slopeDir * slopeAdjustedSpeed; // rb.velocity = 방향벡터 * 속도
                }
                else
                {
                    //if (onGroundbool && h == 0) // 폐기하고 아래와 같이 수정함
                    //{
                    //    rb.velocity = new Vector2(0f, 0f); // (경사면 오르다 멈출 때 붕뜸 방지) x는 0으로 멈추고 y는 아주 약하게 아래쪽으로 눌러서 캡슐이 경사면에 붙게 도와줌. (new Vector2(0f, -1f); 는 Vector2.zero; 와 같음)
                    //}
                    if (onGroundbool && h == 0) // 플레이어가 지상에서 가만히 서 있으면 속도를 0으로 만들고 중력도 잠시 비활성화 함. (경사면에서 정지 중 미끄러짐 방지용)
                    {
                        rb.velocity = Vector2.zero;
                        rb.gravityScale = 0f;
                        isGroundStopped = true;
                        // 하지만 이대로 두면 움직어거나 점프할 때 중력이 복구되지 않는 문제때문에 FixedUpdate()에서 float h = Input.GetAxisRaw("Horizontal"); 이 부분 아래에 다른 코드도 추가함.
                    }

                    else // 주로 공중 상태일 때 (onGroundbool && h == 0 이 아닌 경우)
                    {
                        rb.velocity = new Vector2(h * moveSpeed, rb.velocity.y);
                    }
                }
            }
        }

        // (#5 점프)
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f) // 점프 가능 여부 판정 (첫 점프에서는 둘 다 0보다 큰 상태라 이 조건문이 부합하는데 그렇게 공중에서 두번째 점프키를 눌렀을 땐 jumpBufferCounter 만 다시 채워지고 coyoteTimeCounter는 여전히 0이라 이 조건문에 부합하지 않음. 그래서 둘 다 0,0,으로 초기화 안됨)
        {
            pressSpacebool = true;
        }

        if (pressSpacebool == true) // 실제 점프 실행
        {
            if (playerAttack != null && playerAttack.IsAttacking) // 모든 공격 시 점프 막기
            {
                return;
            }

            // x값은 기존 그대로 유지, y값은 0으로 바꿈. (좌우속도는 유지하고 위아래 속도만 0으로 리셋)
            rb.velocity = new Vector2(rb.velocity.x, 0f); // 내려오던 속도 초기화 (이거 넣으니 점프 뒤 점프 안되는 멈칫현상 해결)
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            pressSpacebool = false;
            coyoteTimeCounter = 0f; // 이미 점프했으니 바로 소모
            jumpBufferCounter = 0f; // 이미 점프했으니 버퍼도 소모

            //anim.ResetTrigger("jump");
            anim.SetTrigger("jump");
            anim.SetBool("fallBool", false);
            anim.SetBool("groundBool", false);
        }

        if (h > 0 && onGroundbool == true)
        {
            anim.SetBool("runBool", true);
            //sr.flipX = false;
            SetDirection(false);
        }
        else if (h < 0 && onGroundbool == true)
        {
            anim.SetBool("runBool", true);
            //sr.flipX = true;
            SetDirection(true);
        }
        else// if (h == 0 && onGroundbool == true)
        {
            anim.SetBool("runBool", false);
        }

        if (onGroundbool == false)
        {
            if (h > 0)
            {
                //sr.flipX = false;
                SetDirection(false);
            }
            else if (h < 0)
            {
                //sr.flipX = true;
                SetDirection(true);
            }

            if (rb.velocity.y > 0) // 위로 상승 중
            {
                anim.SetBool("fallBool", false);
            }
            else if (rb.velocity.y < 0) // 아래로 하강 중 (rb.velocity.y < -0.1f) 로 하면 나중에 더 안정적
            {
                anim.SetBool("fallBool", true);
            }
        }
        else
        {
            anim.SetBool("fallBool", false);
        }

        if (playerAttack != null && playerAttack.currentAttack == PlayerAttack.AttackState.SuperSpecial) // 지금 playerAttack.currentAttack 값이 SuperSpecial 과 같은가? (지금 현재 공격 상태가 초필살기 상태인가?)
        {
            anim.SetBool("runBool", false);

            anim.SetBool("crouchBool", false);

            // 다음에 할것 : 여기에 앉기 애니메이션 통제 조건 등의 다른 이동관련 애니메이션의 통제도 넣어주자

            float dir = sr.flipX ? -1f : 1f;
            rb.velocity = new Vector2(dir * playerAttack.superSpecialMoveSpeed, rb.velocity.y);
            return;
        }

        // 이걸 아래에 둬서 잘되는 이유는 공중필살기 중에도 위에서 return으로 fallBool이 막히지 않으니, 필살기 중에도 fallBool이 계속 갱신되기 때문
        // 이걸 fall애니메이션 관련 코드보다 아래에 놔야 공중필살기가 끝나고 다음 FixedUpdate에서 반복할 때 return에 걸리지 않아 fallBool관련 코드가 실행될 수 있음.
        if (playerAttack != null && playerAttack.currentAttack == PlayerAttack.AttackState.Special) // 필살기 시 이동 막기
        {
            anim.SetBool("runBool", false);

            anim.SetBool("crouchBool", false);

            // 다음에 할것 : 여기에 앉기 애니메이션 통제 조건 등의 다른 이동관련 애니메이션의 통제도 넣어주자

            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }
        // 개인적인 생각으로는 이걸 위에 놓으면 공중에서 필살기모션을 플레이어가 두번 쓰는 이유는 return으로 인하여 FixedUpdate 위로 올라가 다시 FixedUpdate를 반복하고 필살기 적용시간동안 이 코드를 다시 만나 남은 필살기 적용시간에 한번 더 모션을 취하는 걸로 보임.
        // 이렇게 밑에두면 return으로 인해 FixedUpdate가 다시 반복해도 이 코드를 만나기 전에  if (onGroundbool == false) 같은 코드를 먼저 만나므로 fallBool을 먼저 만나니 fall모션을 하게 되는 거고
    }

    void CheckDoubleTapDash()
    {
        if (isCrouching)
        {
            return;
        }

        if (playerAttack != null && playerAttack.IsAttacking)
        {
            return;
        }

        // 대쉬 중에도 그리고 대쉬 후 둔화 중에도 새 대쉬 입력 무시 (## 후딜관련)
        if (isDash || isDashSlow)
            return;

        // 마지막 대쉬 이후 쿨타임이 안 지났으면 입력 무시 (## 후딜관련)
        if (Time.time - lastDashTime < dashCoolTime)
            return;

        // 오른쪽 더블탭 체크 (오른쪽 화살표)
        if (Input.GetKeyDown(KeyCode.RightArrow))  
        { 
            if (Time.time - lastRightTapTime <= doubleTapTime)
            {
                StartDash(1f);
            }

            lastRightTapTime = Time.time; // 더블탭 판정 때문에 이전에 언제 눌렀는지 기억하기 위해 오른쪽 키를 누를 때마다 그 시각을 저장
            // FixedUpdate 안에 ("Horizontal")가 있으므로 여기의 (KeyCode.RightArrow)는 최초에 움직일 땐 단순히 lastRightTapTime = Time.time;를 저장하기 위한 용도이고 
            // 두번째 RightArrow를 doubleTapTime 이내에 눌렀다면 그때서야 StartDash(1f); 가 유효하다.
        }

        // 왼쪽 더블탭 체크 (왼쪽 화살표)
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (Time.time - lastLeftTapTime <= doubleTapTime)
            {
                StartDash(-1f);
            }

            lastLeftTapTime = Time.time;
        }
    }

    // 이 함수가 대쉬시작, 방향결정, 대쉬시간 세팅을 하는 곳이라 Trigger애니메이션을 넣어주기 적합
    void StartDash(float dir) // 함수로 안쓰면 왼쪽에 중복으로 또 써야하기 때문에
    {
        isDash = true; // 대쉬 상태 시작
        dashTime = dashDuration; // 대쉬 시간 초기화 (남은 대쉬 시간을, 대쉬 지속시간으로 설정한다)
        // 예를 들어 dashDuration = 0.1f 라면 대쉬 시작 순간 dashTime = 0.1f; 이 됨. 그 뒤 FixedUpdate() 에서 dashTime -= Time.fixedDeltaTime; 이렇게 줄어듦. 즉 이 줄은 대쉬 타이머를 시작함.
        dashDir = dir; // 대쉬 방향 저장
        lastDashTime = Time.time; // 마지막 대쉬 시간 기록 (## 후딜관련)

        isDashSlow = false; // 나중에 혹시 상태가 꼬일 수 있으니 대쉬 시작 시 초기화
        dashSlowTime = 0f; // 나중에 혹시 상태가 꼬일 수 있으니 대쉬 시작 시 초기화

        anim.SetTrigger("dash");

        if (dir > 0)
        { 
            SetDirection(false);
        }
        else if (dir < 0)
        {
            SetDirection(true);
        }
    }

    void SetDirection(bool isLeft) // 반대방향 콜라이더박스 불일치 수정 전용 함수 // (bool isLeft) = 외부에서 bool 값을 하나 받음 (함수를 호출하는 코드가 값을 넣어줌)
    {
        if (playerAttack != null && playerAttack.IsAttacking) // 모든 공격 시에 방향전환 금지
        {
            return;
        }

        //if (playerAttack.isAttackingC || playerAttack.currentAttack == PlayerAttack.AttackState.Special || playerAttack.currentAttack == PlayerAttack.AttackState.SuperSpecial)
        //{
        //    return; // 위가 전부 해결인가?
        //}

        sr.flipX = isLeft;

        if (isLeft)
        {
            col.offset = new Vector2(-colliderOffsetX, col.offset.y); // col.offset.y 를 그대로 두는 이유는 바꾸고 싶은 건 좌우위치뿐이라서

            if (visual != null)
            {
                visual.localPosition = new Vector2(-spriteOffsetX, visual.localPosition.y); // 스프라이트 중심이 아닌 캐릭터 중심으로 방향전환을 하기 위해
            }
        }
        else
        {
            col.offset = new Vector2(colliderOffsetX, col.offset.y); // 이것들을 쓰기 전엔 콜라이더박스가 스프라이트에 따라 반전되지 않고 늘 고정되어 있었다.

            if (visual != null)
            {
                visual.localPosition = new Vector2(spriteOffsetX, visual.localPosition.y); // localPosition : 부모기준, position : 월드기준
            }
        }

        if (playerAttack != null)
        {
            playerAttack.SetAttackDirection(isLeft);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Enemy") && !collision.transform.CompareTag("Enemy"))
            return;

        // 플레이어가 땅 위에 있으면 정면으로 붙은 상황일 가능성이 높으니 밀어내지 않음
        if (onGroundbool)
            return;

        pushOffDir = transform.position.x < collision.transform.position.x ? -1f : 1f;
        pushOffEnemy = true; // 밀어내기 예약 (다음 FixedUPdate에서 밀어내라)
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Enemy") && !collision.transform.CompareTag("Enemy"))
            return;

        pushOffEnemy = false;
    }

    private void UpdatePhysicsMaterial()
    {
        if (col == null)
            return;

        if (onGroundbool)
        {
            col.sharedMaterial = groundMaterial; // col.sharedMaterial은 플레이어의 CapsuleCollider2D에 들어가는 물리 재질을 코드로 바꾼 부분
        }
        else
        {
            col.sharedMaterial = airMaterial;
        }
    }

}
