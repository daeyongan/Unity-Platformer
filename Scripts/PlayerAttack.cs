using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static PlayerElement; // PlayerElement 클래스 내부에 선언된 열거형 등의 멤버를 클래스 이름을 붙이지 않고 사용 가능

public class PlayerAttack : MonoBehaviour
{
    Animator anim;
    PlayerMoveController playerMoveController;
    SpriteRenderer sr;

    private PlayerHealth playerHealth;

    private PlayerMP playerMP;

    public ComboUI comboUI;

    public PlayerElement playerElement;

    [Header("A 공격 판정 위치 / 크기")]
    public Transform attackAPos;
    public Vector2 attackABoxSize = new Vector2(2f, 2f);

    [Header("B 공격 판정 위치 / 크기")]
    public Transform attackBPos;
    public Vector2 attackBBoxSize = new Vector2(2f, 2f);

    [Header("C 공격 판정 위치 / 크기")]
    public Transform attackCPos;
    public Vector2 attackCBoxSize = new Vector2(2.3f, 2f);

    [Header("D 공격 판정 위치 / 크기")]
    public Transform attackDPos;
    public Vector2 attackDBoxSize = new Vector2(1f, 1f);

    [Header("점프 공격 판정 위치 / 크기")]
    public Transform jumpAttackPos;
    public Vector2 jumpAttackBoxSize = new Vector2(2f, 2f);

    [Header("필살기 판정 위치 / 크기")]
    public Transform specialPos;
    public Vector2 specialBoxSize = new Vector2(2.5f, 2f);

    [Header("초필살기 판정 위치 / 크기")]
    public Transform superSpecialPos;
    public Vector2 superSpecialBoxSize = new Vector2(3f, 2f);

    [Header("공격 대상 레이어")]
    public LayerMask targetLayer;

    public enum AttackState // 현재 어떤 공격을 하고 있는지 저장
    { 
        None, AttackA, AttackB, AttackC, AttackD, JumpAttack, Special, SuperSpecial  
    }

    public enum ComboAttack // 다음 공격으로 무엇을 예약했는지 저장
    { 
        None, AttackA, AttackB, AttackC, Special, SuperSpecial
    }

    public enum MotionInput
    {
        None, Down, Forward
    }

    public AttackState currentAttack = AttackState.None; // 초기값이라 None
    public ComboAttack nextComboAttack = ComboAttack.None;

    //private bool reserveSpecial = false; // true 이면 필살기 예약
    //private bool reserveSuperSpecial = false; // true 이면 초필살기 예약

    public float superSpecialMoveSpeed = 3f; // PlayerMoveController스크립트에서 쓰임

    private bool isAttacking = false; // 현재 공격 중인지
    public bool IsAttacking => isAttacking;  // public bool IsAttacking { get; private set; } = false; 이것과 방식만 다르고 목적인 같거나 비슷하다.

    public bool IsComboEnded => !isAttacking && currentAttack == AttackState.None; // 플레이어 콤보 끊겼을 시 적 반격에 관한 코드

    private bool canInputCombo = false; // 현재 다음 공격 입력을 받을 수 있는지

    //private bool reservelFollowAttackB = false; // A에서 B로 이어지는 연속기용 예약

    public bool isAttackingA = false; // A공격 유무
    public bool isAttackingB = false; // B공격 유무
    public bool isAttackingC = false; // C공격 유무
    public bool isAttackingD = false; // D공격 유무

    public float attackAOffsetX; // A공격 기즈모 박스 반전
    public float attackBOffsetX;
    public float attackCOffsetX;
    public float attackDOffsetX;
    public float jumpAttackOffsetX;
    public float specialOffsetX;
    public float superSpecialOffsetX;

    [Header("D 공격 쿨타임")]
    public float attackDCoolTime = 1f;
    private float lastAttackDTime = -999f;

    [Header("공격 시간 설정")]
    public float attackAComboOpenTime = 0.1f; // 공격 시작 후 @초 뒤 콤보 입력 가능 시작
    public float attackAComboCloseTime = 0.45f; // 공격 시작 후 @초 뒤 콤보 입력 가능 끝
    public float attackAEndTime = 0.5f; // 공격 시작 후 @초 뒤 공격 종료

    public float attackBComboOpenTime = 0.1f;
    public float attackBComboCloseTime = 0.45f;
    public float attackBEndTime = 0.5f;

    public float attackCComboOpenTime = 0.1f;
    public float attackCComboCloseTime = 0.7f;
    public float attackCEndTime = 0.9f;

    public float attackDComboOpenTime = 0.1f;
    public float attackDComboCloseTime = 0.29f;
    public float attackDEndTime = 0.3f;

    public float jumpAttackEndTime = 0.4f;

    public float specialEndTime = 0.6f;
    public float superSpecialEndTime = 1.2f;

    private Coroutine attackRoutine;

    private List<MotionInput> motionBuffer = new List<MotionInput>();  // motionBuffer : 최근 방향 입력 기록 
    private float lastMotionInputTime = 0f; // 마지막 입력 시각
    public float motionInputLimit = 0.2f; // 너무 오래된 입력은 무효 처리

    private HashSet<Collider2D> hitTargets = new HashSet<Collider2D>(); // 애니 이벤트 프레임 당 중복 히트 방지용 (이번 공격에서 이미 맞은 적들을 저장하는 상자) : “이 스크립트 안에서만 사용할 수 있는, 이미 맞은 Collider2D들을 중복 없이 저장하는 빈 상자를 하나 만든다”
    // HashSet<Collider2D> : Collider2D를 여러 개 저장하는 자료구조. 단 같은 것을 중복으로 넣지 않는 상자.

    private bool usedAirAttack = false; // 이번 점프에서 공중공격을 이미 썼는지

    [Header("장풍")]
    public GameObject bullet; // 이 스크립트 내에선 사용하지 않음
    public Transform pos;
    private bool isComboSpecialAttack = false; // 단독장풍인지 콤보장풍인지 구별하기 위해

    [Header("속성 장풍 프리팹")]
    public GameObject fireBullet;
    public GameObject waterBullet;
    public GameObject electricBullet;
    public GameObject iceBullet;

    private AudioSource audioSource;

    [Header("플레이어 공격 효과음")]
    public AudioClip attackASound;
    public AudioClip attackBSound;
    public AudioClip attackCSound;
    //public AudioClip attackDSound;
    public AudioClip jumpAttackSound;
    //public AudioClip specialSound;
    public AudioClip superSpecialSound;

    [Header("속성별 장풍 효과음")]
    public AudioClip fireSound;
    public AudioClip waterSound;
    public AudioClip electricSound;
    public AudioClip iceSound;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();

        playerMoveController = GetComponent<PlayerMoveController>();
        sr = GetComponentInChildren<SpriteRenderer>();

        playerHealth = GetComponent<PlayerHealth>(); 

        playerMP = GetComponent<PlayerMP>();

        playerElement = GetComponent<PlayerElement>();

        audioSource = GetComponent<AudioSource>();

        //isAttackingC = false;   // 시작 시 초기화
    }

    void PlayAttackSound(AudioClip sound) // 공격 효과음 재생
    {
        if (audioSource != null && sound != null)
        {
            audioSource.PlayOneShot(sound);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playerMoveController != null && playerMoveController.OnGroundbool)
        {
            usedAirAttack = false;
        }

        RecordMotionInput();
        HandleAttackInput();    
    }

    void HandleAttackInput()
    {
        //if (playerMoveController != null && playerMoveController.IsCrouching)
        //{
        //    return;
        //}

        if (Input.GetKeyDown(KeyCode.Z)) // Z를 눌렀다고 해서 그 순간 자동으로 isAttacking == true가 되는 게 아님.
        {
            bool forwardInput = IsForwardInput();

            if (playerMoveController != null && playerMoveController.OnGroundbool == false) // 공중에선 방향키와 상관없이 z 한 번만 A공격 가능
            {
                if (usedAirAttack || isAttacking) // usedAirAttack만 써도 됨 (usedAirAttack이 메인, isAttacking은 보조용 안전장치)
                {
                    return;
                }

                if (IsSpecialCommand()) // 이걸 StartAttackA 보다 먼저 쓰는 이유는 그렇게 하면 겉으로는 정상처럼 보여도 내부적으로 불필요하게 A공격을 한 번 시작했다가 끊는 구조라
                {
                    StartSpecialAttack();
                    return;
                }

                StartJumpAttack();

                usedAirAttack = true;
                return;
            }

            if (!isAttacking) // 1. 지금 공격 중이 아닐 때
            {
                if (comboUI != null) // (!isAttacking) 은 현재 공격 중이 아닐 때 새 공격을 시작하는 구간이므로 여기 안에서 공격 시작 전에 콤보를 리셋하면 됨
                {
                    comboUI.ResetCombo();
                }

                if (IsSuperCommand())
                {
                    StartSuperSpecialAttack();
                    return;
                }

                if (IsSpecialCommand())
                {
                    isComboSpecialAttack = false; //보스회피 관련
                    StartSpecialAttack();
                    return;
                }

                if (forwardInput && !playerMoveController.IsCrouching) // 코드 순서 : 이번 프레임에 Z를 새로 눌렀나? >> 그렇다면, 그 순간 전방키가 눌려 있는 상태인가?(IsForwardInput함수 안이 Input.GetKey(방금 눌렀냐가 아닌 현재 누르고 있냐)이기 때문) >>  눌려 있으면 C공격 
                {
                    StartAttackC();
                }
                else if(playerMoveController.IsCrouching)
                {
                    if (Time.time - lastAttackDTime >= attackDCoolTime) // D공격 쿨타임 관련
                    {
                        StartAttackD();
                    }
                }
                else if(!playerMoveController.IsCrouching)
                {
                    StartAttackA();
                }

                return;
            }

            // 2. A 공격 중일 때
            if (currentAttack == AttackState.AttackA)
            {
                if (forwardInput && canInputCombo)
                {
                    nextComboAttack = ComboAttack.AttackC; // 바로 실행되진 않고 다음 공격 예약표만 써둠. (EndAttack 함수에 StartAttackC 함수 안내 있음)
                }
                else
                {
                    nextComboAttack = ComboAttack.AttackB;

                    //// A -> B 는 콤보 시간창 무시
                    //reservelFollowAttackB = true;
                }

                return;
            }

            // 3. B 공격 중일 때
            if (currentAttack == AttackState.AttackB)
            {

                // B -> C 는 기존처럼 콤보 시간창 안에서만 가능
                if (forwardInput)// && canInputCombo) // 이걸 빼면 더 쉽게쉽게 콤보 나감
                {
                    nextComboAttack = ComboAttack.AttackC;
                }

                return;
            }

            // 4/ C 공격 중일 때
            if (currentAttack == AttackState.AttackC)
            {
                if (canInputCombo)
                {
                    if (IsSuperCommand())
                    {
                        //reserveSuperSpecial = true; // C 도중에 필살기 입력 후, 나중에 초필살기 입력을 또하면 보통 초필살기가 더 우선이 자연스러워서
                        //reserveSpecial = false; // 초필살기 예약이 들어오면 필살기 예약은 지움.

                        nextComboAttack = ComboAttack.SuperSpecial;

                        motionBuffer.Clear(); // 입력 버퍼를 비움. 이유는 지금 초필살기 커맨드를 이미 예약했는데 그 입력 기록이 계속 남아 있으면 같은 입력이 다음 프레임에도 다시 판정될 수 있기 때문. 즉 이미 사용한 커맨드 입력은 깨끗이 지워서 중복 판정을 막는 것.
                        return; // 초필살기 예약을 저장했으면 더 아래 코드로 내려가지 않고 여기서 함수 실행을 끝내고 바로 종료
                        //StartSuperSpecialAttack();
                        //return;
                    }

                    if (IsSpecialCommand())
                    {
                        //if (!reserveSuperSpecial) // 초필살기 예약이 우선
                        //{
                        //    reserveSpecial = true;
                        //}
                        isComboSpecialAttack = true; // 보스회피 관련
                        nextComboAttack = ComboAttack.Special;

                        motionBuffer.Clear();
                        return;

                        //StartSpecialAttack();
                        //return;
                    }
                }

                return;
            }

            // 4 D 공격 중일 때
            if (currentAttack == AttackState.AttackD)
            {
                if (canInputCombo)
                {
                    StartAttackA();
                    //nextComboAttack = ComboAttack.AttackA; // 이건 캔슬이 안됨
                }

                return;
            }
        }
    }

    bool IsForwardInput() // 플레이어가 현재 전방 입력을 하고 있는가 알려주는 함수 (공격 종류를 나누기 위한 조건 검사 용도)
    {
        // 캐릭터가 어느 방향을 보고 있는지에 따라 "앞"을 판정
        // 여기서는 localScale.x 기준 예시
        // 만약 사용자분이 SpriteRenderer.flipX를 쓴다면 그에 맞게 바꿔야 함

        bool isFacingLeft = sr != null && sr.flipX; // 지금 캐릭터가 왼쪽을 보고있나 저장하는 코드 (sr이 존재하고 flipX도 true이면 isFacingLeft = true (즉 왼쪽을 보고 있으면 true))

        if (isFacingLeft) // 만약 캐릭터가 왼쪽을 보고 있다면 왼쪽 방향키를 누르고 있는지를 검사해서 그대로 반환
        {
            return Input.GetKey(KeyCode.LeftArrow); // 여기의 return은 결과의 true 또는 false를 함수의 결과값으로 돌려줌. (보통 bool, int, float, string 같은 반환형이 있는 함수에서 씀)
        }
        else
        {
            return Input.GetKey(KeyCode.RightArrow);
        }
    }

    void RecordMotionInput() // 방향 기록 (입력 판정 보조 함수)
    {
        if (Time.time - lastMotionInputTime > motionInputLimit)
        {
            motionBuffer.Clear();
        }

        bool isFacingLeft = sr != null && sr.flipX;

        bool downPressed = Input.GetKeyDown(KeyCode.DownArrow); // 아래 방향키를 이번 프레임에 새로 눌렀는지 검사
        bool forwardPressed = false; // 왼쪽이 전방인지 오른쪽이 전방인지 판단 전이기 때문에 false

        if (isFacingLeft)
        {
            forwardPressed = Input.GetKeyDown(KeyCode.LeftArrow); // 이번 프레임에 왼쪽 방향키를 새로 눌렀는지 검사하고, 그 결과를 forwardPressed에 저장

            //if (Input.GetKeyDown(KeyCode.LeftArrow)) // 위 코드와 이코드와 같은 의미
            //{
            //    forwardPressed = true;
            //}
        }
        else
        {
            forwardPressed = Input.GetKeyDown(KeyCode.RightArrow);
        }
        // Input.GetKeyDown()은 키를 누르게 만드는 함수가 아니고 이전에 실행했던 GetKeyDown()의 결과를 자동으로 가져오는 것도 아님. 이전에 실행했던 GetKeyDown()의 결과를 자동으로 가져오는 것도 아님.호출할 때마다 현재 프레임의 입력 상태를 검사하여 true 또는 false를 반환함

        if (downPressed)
        {
            motionBuffer.Add(MotionInput.Down); // motionBuffer의 리스트 맨 뒤에 MotionInput의 Down을 추가
            lastMotionInputTime = Time.time;
        }

        if (forwardPressed)
        {
            motionBuffer.Add(MotionInput.Forward);
            lastMotionInputTime = Time.time;
        }

        if (motionBuffer.Count > 4) // 리스트 길어지는 걸 막는 것을 4개까지만 유지하는 이유: 초필살기 판정이 최대 4개의 입력만 필요로 하기 때문
        {
            motionBuffer.RemoveAt(0); // 리스트의 0번 인덱스인 맨 앞 요소를 삭제함
        }
    }

    bool IsSpecialCommand()
    {
        if (motionBuffer.Count < 2)
            return false;

        int count = motionBuffer.Count; // 변수를 선언 안하고 밑에 motionBuffer[motionBuffer.Count - 2] 이렇게 쓰면 가독성이 떨어져서

        return motionBuffer[count - 2] == MotionInput.Down &&
            motionBuffer[count - 1] == MotionInput.Forward; // 리스트의 길이 count는 2이고 리스트는 0번부터 시작하기 때문에
        // [count - 2] [count - 1] : 마지막 2개의 입력만 본다는 것 // 참고로 배열은 0부터 시작하는 인덱스라 1을 더 빼준 것
    }

    bool IsSuperCommand()
    {
        if (motionBuffer.Count < 4)
            return false;

        int count = motionBuffer.Count;

        return motionBuffer[count - 4] == MotionInput.Down &&
           motionBuffer[count - 3] == MotionInput.Forward &&
           motionBuffer[count - 2] == MotionInput.Down &&
           motionBuffer[count - 1] == MotionInput.Forward;
    }

    void StartAttackA()
    {
        //hitTargets.Clear(); // 이번 A공격은 새로 시작하는 공격이니까, 이전에 맞은 적 기록은 지워라 (위에는 중복이라함)

        if (attackRoutine != null) // 이전 공격 코루틴이 있으면 중지
        {
            StopCoroutine(attackRoutine);
        }

        hitTargets.Clear(); // 애니 이벤트 프레임 당 중복 히트 방지용1 '이번 A공격은 새로 시작하는 공격이니 이전에 맞은 적 기록은 지워라'

        isAttacking = true;
        isAttackingA = true;
        isAttackingB = false;
        isAttackingC = false;   // A는 C공격이 아니므로 false
        isAttackingD = false;
        canInputCombo = false;
        nextComboAttack = ComboAttack.None;
        //reservelFollowAttackB = false;
        currentAttack = AttackState.AttackA;

        anim.ResetTrigger("attackB"); // ResetTrigger : 트리거가 켜져 있으면 꺼라
        anim.ResetTrigger("attackC");
        anim.ResetTrigger("attackD");
        anim.SetTrigger("attackA");

        PlayAttackSound(attackASound);

        attackRoutine = StartCoroutine(AttackARoutine()); // AttackARoutine을 실행 시작하고, 그 실행 중인 코루틴을 attackRoutine이라는 변수에 기억해둔다
    }

    void StartAttackB()
    {
        //hitTargets.Clear();

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
        }

        hitTargets.Clear(); // 애니 이벤트 프레임 당 중복 히트 방지용1

        isAttacking = true;
        isAttackingA = false;
        isAttackingB = true;
        isAttackingC = false;   // B는 C공격이 아니므로 false
        isAttackingD = false;
        canInputCombo = false;
        nextComboAttack = ComboAttack.None;
        //reservelFollowAttackB = false;
        currentAttack = AttackState.AttackB;

        anim.ResetTrigger("attackA");
        anim.ResetTrigger("attackC");
        anim.ResetTrigger("attackD");
        anim.SetTrigger("attackB");

        PlayAttackSound(attackBSound);

        attackRoutine = StartCoroutine(AttackBRoutine());
    }

    void StartAttackC()
    {
        hitTargets.Clear();

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
        }

        hitTargets.Clear(); // 애니 이벤트 프레임 당 중복 히트 방지용1

        isAttacking = true;
        isAttackingA = false;
        isAttackingB = false;
        isAttackingC = true;    // C공격 시작
        isAttackingD = false;
        canInputCombo = false;
        nextComboAttack = ComboAttack.None;
        //reservelFollowAttackB = false;
        currentAttack = AttackState.AttackC;

        //reserveSpecial = false; // 밑코드와 함께 C공격이 새로 시작될 때 예약을 비우는 초기화 코드
        //reserveSuperSpecial = false;

        anim.ResetTrigger("attackA");
        anim.ResetTrigger("attackB");
        anim.ResetTrigger("attackD");
        anim.SetTrigger("attackC");

        PlayAttackSound(attackCSound);

        attackRoutine = StartCoroutine(AttackCRoutine());
    }

    void StartAttackD()
    {
        lastAttackDTime = Time.time; // D공격 쿨타임 관련

        hitTargets.Clear();

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
        }

        hitTargets.Clear(); // 애니 이벤트 프레임 당 중복 히트 방지용1

        isAttacking = true;
        isAttackingA = false;
        isAttackingB = false;
        isAttackingC = false;
        isAttackingD = true;
        canInputCombo = false;
        nextComboAttack = ComboAttack.None;
        //reservelFollowAttackB = false;
        currentAttack = AttackState.AttackD;

        anim.ResetTrigger("attackA");
        anim.ResetTrigger("attackB");
        anim.ResetTrigger("attackC");
        anim.SetTrigger("attackD");

        //PlayAttackSound(attackDSound);

        attackRoutine = StartCoroutine(AttackDRoutine());
    }

    void StartJumpAttack()
    {
        hitTargets.Clear();

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
        }

        isAttacking = true;
        isAttackingA = false;
        isAttackingB = false;
        isAttackingC = false;
        isAttackingD = false;
        canInputCombo = false;
        nextComboAttack = ComboAttack.None;
        currentAttack = AttackState.JumpAttack;

        anim.ResetTrigger("attackA");
        anim.ResetTrigger("attackB");
        anim.ResetTrigger("attackC");
        anim.ResetTrigger("attackD");
        anim.SetTrigger("jumpAttack");

        PlayAttackSound(jumpAttackSound);

        attackRoutine = StartCoroutine(JumpAttackRoutine());

    }

    void StartSpecialAttack()
    {
        if (playerMP != null && playerMP.CanUseSpecial() == false)
        {
            EndAttack(); // MP부족으로 멈춤버그 되는 것 막기 위해
            return;
        }

        if (playerMP != null)
        {
            playerMP.UseSpecialMP();
        } // 여기까지 MP관련

        hitTargets.Clear();

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
        }

        hitTargets.Clear(); // 중복 히트 방지용1

        isAttacking = true;
        isAttackingA = false;
        isAttackingB = false;
        isAttackingC = false;
        isAttackingD = false;
        canInputCombo = false;
        nextComboAttack = ComboAttack.None;
        //reservelFollowAttackB = false;
        currentAttack = AttackState.Special;

        anim.ResetTrigger("attackA");
        anim.ResetTrigger("attackB");
        anim.ResetTrigger("attackC");
        anim.ResetTrigger("attackD");
        anim.SetTrigger("special");

        motionBuffer.Clear();

        SpecialElement element = SpecialElement.Fire; // element부분 여기부터

        if (playerElement != null)
        {
            element = playerElement.CurrentElement();
        }

        GameObject bulletPrefab = GetBulletPrefab(element); // element부분 여기까지

        AudioClip bulletSound = GetBulletSound(element);

        GameObject obj = Instantiate(bulletPrefab, pos.position, Quaternion.identity); // element부분 중 bulletPrefab 이렇게 바꿈

        PlayAttackSound(bulletSound);

        FireBall fireball = obj.GetComponent<FireBall>();
        if (fireball != null)
        {
            fireball.dir = sr.flipX ? -1f : 1f; // 장풍의 이동 방향값 dir을 정함. (dir 값은 여기서 바뀌어서 FireBall스크립트로 넘어가서 양수 음수 판별함.)
            fireball.comboUI = comboUI;

            fireball.isComboSpecial = isComboSpecialAttack; // 단독장풍인지 콤보장풍인지 구별하기 위해
            isComboSpecialAttack = false; // 보스 장풍 회피 관련
        }

        //if (sr.flipX) // 바로 위 코드와 같은 의미 다른방식
        //{
        //    Instantiate(bullet, pos.position, Quaternion.Euler(0, 180, 0));
        //}
        //else
        //{
        //    Instantiate(bullet, pos.position, Quaternion.identity);
        //}

        attackRoutine = StartCoroutine(SpecialRoutine());
    }

    void StartSuperSpecialAttack()
    {
        if (playerMP != null && playerMP.CanUseSuperSpecial() == false)
        {
            EndAttack(); // MP부족으로 멈춤버그 되는 것 막기 위해
            return;
        }

        if (playerMP != null)
        {
            playerMP.UseSuperSpecialMP();
        } // 여기까지 MP

        hitTargets.Clear();

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
        }

        isAttacking = true;
        isAttackingA = false;
        isAttackingB = false;
        isAttackingC = false;
        isAttackingD = false;
        canInputCombo = false;
        nextComboAttack = ComboAttack.None;
        //reservelFollowAttackB = false;
        currentAttack = AttackState.SuperSpecial;

        if (playerHealth != null) //무적
        {
            playerHealth.StartInvincible();
        }

        //anim.SetBool("runBool", false); // 이 세개는 이동관련 애니를 전부 잠그기 위해
        //anim.SetBool("crouchBool", false);
        //anim.SetBool("fallBool", false);

        anim.ResetTrigger("attackA");
        anim.ResetTrigger("attackB");
        anim.ResetTrigger("attackC");
        anim.ResetTrigger("attackD");
        anim.SetTrigger("superSpecial");

        PlayAttackSound(superSpecialSound);

        motionBuffer.Clear();

        attackRoutine = StartCoroutine(SuperSpecialRoutine());
    }

    IEnumerator AttackARoutine()
    {
        yield return new WaitForSeconds(attackAComboOpenTime); // A공격 시작 후 0.1초 기다림. 이 시간 동안 아직 콤보 입력을 받지 않음.
        OpenComboWindow(); // 0.1초가 지나면 이게 실행되고, 그 안에서 canInputcombo = true 가 됨. 즉 이제부터 다음 공격 예약 입력 가능 시간이 열림.

        yield return new WaitForSeconds(attackAComboCloseTime - attackAComboOpenTime);
        CloseComboWindow(); // canInputCombo = false; 가 됨.

        yield return new WaitForSeconds(attackAEndTime - attackAComboCloseTime);
        EndAttack();
    }

    IEnumerator AttackBRoutine()
    {
        yield return new WaitForSeconds(attackBComboOpenTime);
        OpenComboWindow();

        yield return new WaitForSeconds(attackBComboCloseTime - attackBComboOpenTime);
        CloseComboWindow();

        yield return new WaitForSeconds(attackBEndTime - attackBComboCloseTime);
        EndAttack();
    }

    IEnumerator AttackCRoutine() // C는 canInputCombo 기반이 아님.
    {
        yield return new WaitForSeconds(attackCComboOpenTime);
        OpenComboWindow();

        yield return new WaitForSeconds(attackCComboCloseTime - attackCComboOpenTime);
        CloseComboWindow();

        if (nextComboAttack == ComboAttack.SuperSpecial) //(reserveSuperSpecial)
        {
            isComboSpecialAttack = true; // 보스 장풍회피 관련
            StartSuperSpecialAttack();
            yield break;
        }

        if (nextComboAttack == ComboAttack.Special) //(reserveSpecial)
        {
            StartSpecialAttack();
            yield break;
        }

        yield return new WaitForSeconds(attackCEndTime - attackCComboCloseTime);
        EndAttack();
    }

    IEnumerator AttackDRoutine()
    {
        yield return new WaitForSeconds(attackDComboOpenTime);
        OpenComboWindow();

        yield return new WaitForSeconds(attackDComboCloseTime - attackDComboOpenTime);
        CloseComboWindow();

        yield return new WaitForSeconds(attackDEndTime - attackDComboCloseTime);
        EndAttack();
    }

    IEnumerator JumpAttackRoutine()
    {
        yield return new WaitForSeconds(jumpAttackEndTime);
        EndAttack();
    }

    IEnumerator SpecialRoutine() // 필살기도 코루틴 안해주면 EndAttack의 isAttacking == false로 돌아가지 않아서 다음 A,B,C 공격이 막힘
    {
        yield return new WaitForSeconds(specialEndTime); // 필살기 상태를 specialEndTime 만큼 유지한 뒤, 그 다음에 EndAttack() 을 호출하자.
        EndAttack();
    }

    IEnumerator SuperSpecialRoutine()
    {
        yield return new WaitForSeconds(superSpecialEndTime);

        if (playerHealth != null) // 무적
        {
            playerHealth.EndInvincible();
        }


        EndAttack();
    }

    // -----------------------------
    // 아래 함수들은 애니메이션 이벤트로 호출 추천
    // -----------------------------

    public void OpenComboWindow() // 콤보 입력 가능 시간 시작
    {
        canInputCombo = true;
    }

    public void CloseComboWindow()
    {
        canInputCombo = false;
    }

    public void AttackAHit() // A 공격 전용 판정 (A공격이 들어가는 순간, 공격 범위 안에 있는 오브젝트들 중 적(Enemy)만 골라서 맞았다고 처리하는 함수)
    {
        if (attackAPos == null)
            return;

        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(attackAPos.position, attackABoxSize, 0, targetLayer); // 1# 공격범위 안에서 몬스터 찾음
        // attackAPos 위치를 중심으로 attackABoxSize 크기의 박스를 하나 만들고, 그 박스 안에 들어와 있는 2D 콜라이더들을 전부 찾아라

        foreach (Collider2D collider in collider2Ds) // collider2Ds 안에 들어있는 모든 Collider2D를 하나씩 collider라는 이름으로 꺼내서 처리 // 2# foreach에서 collider = 몬스터의 Collider 가 됨.
        {
            if (collider.gameObject == gameObject) // 자기 자신을 때리지 않게 하는 코드 (지금 검사 중인 collider가 내 오브젝트 자신이면 건너 뛰어라)
                continue; // 반복문 안에서 “이번 대상은 여기서 그만 보고, 다음 대상으로 넘어가라”

            if (hitTargets.Contains(collider)) // 이미 맞은 대상을 또 때리지 않게 하는 코드. Contains(collider) : 이 리스트 안에 지금 이 collider가 이미 들어있냐?
                continue; // 맨아래 Tip
            // 3# 처음 땐 현재 hitTargets[] 비어 있으니까 hitTargets.Contains(몬스터) 결과는 false 그다음 두번째 다시 돌아오면 true가 돼서 같은 A공격으로 같은 적이 여러 번 맞는 것을 방지

            hitTargets.Add(collider); // 중복 히트 방지용2 // 3# hitTargets.Add(collider); 가 실행되어 hitTargets[몬스터] 가 됨.
            // Contains 다음에 Add를 하는 이유: 순서가 중요. 먼저 맞았는지 검사하고 아니면 새로 추가. 그래야 다음에 또 같은 오브젝트를 검사할 때 hitTargets.Contains(collider) 가 true가 되어 중복을 막을 수 있음.

            // Contains와 Add는 세트로 이해하는게 좋음 (이미 때렸으면 넘어가고, 처음 때리는 거면 '때린 적 명단'에 등록함.)

            Debug.Log("A 공격 적중 : " + collider.tag);

            if (!collider.CompareTag("Enemy")) // CompareTag("Enemy") : 이 오브젝트의 태그가 Enemy냐?
            {
                continue;
            }

            EnemyBase enemy = collider.GetComponent<EnemyBase>(); // 지금 검사 중인 그 오브젝트에 EnemyBase 스크립트가 붙어 있으면 가져와서 enemy라는 변수에 넣어라.

            if (enemy != null)
            {
                enemy.TakeHit(5);

                if (playerMP != null) // 공격 시 MP회복
                {
                    playerMP.GainMP(playerMP.normalHitGain);
                }

                if (comboUI != null)
                {
                    comboUI.AddCombo();
                }
            }

            // 예시:
            // Enemy enemy = collider.GetComponent<Enemy>();
            // if (enemy != null)
            // {
            //     enemy.TakeDamage(10);
            // }
        }
    }

    public void AttackBHit() // B 공격 전용 판정
    {
        if (attackBPos == null)
            return;

        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(attackBPos.position, attackBBoxSize, 0, targetLayer); // targetLayer는  ,0);  이런식으로 뺄 수 있나봄

        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.gameObject == gameObject)
                continue;

            if (hitTargets.Contains(collider))
                continue;

            hitTargets.Add(collider);

            Debug.Log("B 공격 적중 : " + collider.tag);

            if (!collider.CompareTag("Enemy"))
            {
                continue;
            }

            EnemyBase enemy = collider.GetComponent<EnemyBase>();

            if (enemy != null)
            {
                enemy.TakeHit(5);

                if (playerMP != null) // 공격 시 MP회복
                {
                    playerMP.GainMP(playerMP.normalHitGain);
                }

                if (comboUI != null)
                {
                    comboUI.AddCombo();
                }
            }
        }
    }

    public void AttackCHit() // c 공격 전용 판정
    {
        if (attackCPos == null)
            return;

        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(attackCPos.position, attackCBoxSize, 0, targetLayer);

        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.gameObject == gameObject)
                continue;

            if (hitTargets.Contains(collider))
                continue;

            hitTargets.Add(collider);

            Debug.Log("C 공격 적중 : " + collider.tag);

            if (!collider.CompareTag("Enemy"))
            {
                continue;
            }

            EnemyBase enemy = collider.GetComponent<EnemyBase>();

            if (enemy != null)
            {
                enemy.TakeHit(10);

                if (playerMP != null) // 공격 시 MP회복
                {
                    playerMP.GainMP(playerMP.normalHitGain);
                }

                if (comboUI != null)
                {
                    comboUI.AddCombo();
                }
            }
        }
    }

    public void AttackDHit() // d 공격 전용 판정
    {
        if (attackDPos == null)
            return;

        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(attackDPos.position, attackDBoxSize, 0, targetLayer);

        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.gameObject == gameObject)
                continue;

            if (hitTargets.Contains(collider))
                continue;

            hitTargets.Add(collider);

            Debug.Log("D 공격 적중 : " + collider.tag);

            if (!collider.CompareTag("Enemy"))
            {
                continue;
            }

            EnemyBase enemy = collider.GetComponent<EnemyBase>();

            if (enemy != null)
            {
                enemy.TakeHit(2);

                if (playerMP != null) // 공격 시 MP회복
                {
                    playerMP.GainMP(playerMP.normalHitGain);
                }

                if (comboUI != null)
                {
                    comboUI.AddCombo();
                }
            }
        }
    }

    public void JumpAttackHit()
    {
        if (jumpAttackPos == null)
            return;

        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(jumpAttackPos.position, jumpAttackBoxSize, 0, targetLayer);

        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.gameObject == gameObject)
                continue;

            if (hitTargets.Contains(collider))
                continue;

            hitTargets.Add(collider);

            if (!collider.CompareTag("Enemy"))
                continue;

            EnemyBase enemy = collider.GetComponent<EnemyBase>();

            if (enemy != null)
            {
                enemy.TakeHit(5);

                if (playerMP != null) // 공격 시 MP회복
                {
                    playerMP.GainMP(playerMP.jumpAttackHitGain);
                }

                if (comboUI != null)
                {
                    comboUI.AddCombo();
                }
            }
        }
    }

    public void SpecialAttackHit() // 필살기 전용 판정 (애니메이션 이벤트를 제거했기 때문에 장풍만 hit 판정)
    {
        if (specialPos == null)
            return;

        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(specialPos.position, specialBoxSize, 0, targetLayer);

        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.gameObject == gameObject)
                continue;

            if (hitTargets.Contains(collider))
                continue;

            hitTargets.Add(collider);

            Debug.Log("필살기 적중 : " + collider.tag);

            if (!collider.CompareTag("Enemy"))
            {
                continue;
            }

            EnemyBase enemy = collider.GetComponent<EnemyBase>();

            if (enemy != null)
            {
                enemy.TakeHit(5);

                if (comboUI != null)
                {
                    comboUI.AddCombo();
                }
            }
        }
    }

    public void SuperSpecialAttackHit() // 초필살기 전용 판정
    {
        if (superSpecialPos == null)
            return;

        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(superSpecialPos.position, superSpecialBoxSize, 0, targetLayer);

        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.gameObject == gameObject)
                continue;

            if (hitTargets.Contains(collider))
                continue;

            Debug.Log("초필살기 적중 : " + collider.tag);

            if (!collider.CompareTag("Enemy"))
            {
                continue;
            }

            EnemyBase enemy = collider.GetComponent<EnemyBase>();

            if (enemy != null)
            {
                enemy.TakeHit(10);

                if (comboUI != null)
                {
                    comboUI.AddCombo();
                }
            }
        }
    }

    public void EndAttack() // 현재 공격 애니메이션이 끝났을 때 호출
    {
        //if (attackRoutine != null) // 현재 실행 중인 공격 코루틴을 강제로 중지함
        //{
        //    StopCoroutine(attackRoutine);
        //    attackRoutine = null;
        //}

        attackRoutine = null; // 위 대신 이렇게 씀 // 이제 기억해둔 공격 코루틴 없음. 현재 공격 코루틴이 끝났다고 표시

        //if (currentAttack == AttackState.AttackA && reservelFollowAttackB)
        //{
        //    StartAttackB();
        //    return;
        //}

        if (nextComboAttack == ComboAttack.AttackA)
        {
            StartAttackA();
            return;
        }

        if (nextComboAttack == ComboAttack.AttackB)
        {
            StartAttackB();
            return;
        }

        if (nextComboAttack == ComboAttack.AttackC)
        {
            StartAttackC();
            return;
        }

        isAttacking = false; // 콤보 중일 땐 위 코드들의 return때문에 isAttacking이 계속 true라서 
        isAttackingA = false;
        isAttackingB = false;
        isAttackingC = false;   // C공격 종료
        isAttackingD = false;
        canInputCombo = false;
        nextComboAttack = ComboAttack.None;
        //reservelFollowAttackB = false;
        currentAttack = AttackState.None;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        if (attackAPos != null)
        {
            Gizmos.DrawWireCube(attackAPos.position, attackABoxSize);
        }

        Gizmos.color = Color.green;
        if (attackBPos != null)
        {
            Gizmos.DrawWireCube(attackBPos.position, attackBBoxSize);
        }

        Gizmos.color = Color.red;
        if (attackCPos != null)
        {
            Gizmos.DrawWireCube(attackCPos.position, attackCBoxSize);
        }

        Gizmos.color = Color.yellow;
        if (attackDPos != null)
        {
            Gizmos.DrawWireCube(attackDPos.position, attackDBoxSize);
        }

        Gizmos.color = Color.white;
        if (jumpAttackPos != null)
        {
            Gizmos.DrawWireCube(jumpAttackPos.position, jumpAttackBoxSize);
        }

        Gizmos.color = Color.magenta;
        if (specialPos != null)
        {
            Gizmos.DrawWireCube(specialPos.position, specialBoxSize);
        }

        Gizmos.color = Color.cyan;
        if (superSpecialPos != null)
        {
            Gizmos.DrawWireCube(superSpecialPos.position, superSpecialBoxSize);
        }
    }

    public void SetAttackDirection(bool isLeft) // 기즈모 박스 반전
    {
        if (isLeft)
        {
            attackAPos.localPosition = new Vector2(-attackAOffsetX, attackAPos.localPosition.y);
            attackBPos.localPosition = new Vector2(-attackBOffsetX, attackBPos.localPosition.y);
            attackCPos.localPosition = new Vector2(-attackCOffsetX, attackCPos.localPosition.y);
            attackDPos.localPosition = new Vector2(-attackDOffsetX, attackDPos.localPosition.y);
            jumpAttackPos.localPosition = new Vector2(-jumpAttackOffsetX, jumpAttackPos.localPosition.y);
            specialPos.localPosition = new Vector2(-specialOffsetX, specialPos.localPosition.y);
            superSpecialPos.localPosition = new Vector2(-superSpecialOffsetX, superSpecialPos.localPosition.y);
        }
        else
        {
            attackAPos.localPosition = new Vector2(attackAOffsetX, attackAPos.localPosition.y);
            attackBPos.localPosition = new Vector2(attackBOffsetX, attackBPos.localPosition.y);
            attackCPos.localPosition = new Vector2(attackCOffsetX, attackCPos.localPosition.y);
            attackDPos.localPosition = new Vector2(attackDOffsetX, attackDPos.localPosition.y);
            jumpAttackPos.localPosition = new Vector2(jumpAttackOffsetX, jumpAttackPos.localPosition.y);
            specialPos.localPosition = new Vector2(specialOffsetX, specialPos.localPosition.y);
            superSpecialPos.localPosition = new Vector2(superSpecialOffsetX, superSpecialPos.localPosition.y);
        }
    }

    private GameObject GetBulletPrefab(SpecialElement element)
    {
        if (element == SpecialElement.Fire)
        {
            return fireBullet;
        }

        if (element == SpecialElement.Water)
        {
            return waterBullet;
        }

        if (element == SpecialElement.Electric)
        {
            return electricBullet;
        }

        if (element == SpecialElement.Ice)
        {
            return iceBullet;
        }

        return fireBullet; // 네 가지 조건문이 모두 거짓을 때처럼 예상하지 못한 값이 들어오더라도 불속성 장풍 프리팹을 반환하도록 만든 일종의 안전장치
    }

    private AudioClip GetBulletSound(SpecialElement element) //장풍 속성에 따라 효과음 반환
    {
        if (element == SpecialElement.Fire)
        {
            return fireSound;
        }

        if (element == SpecialElement.Water)
        {
            return waterSound;
        }

        if (element == SpecialElement.Electric)
        {
            return electricSound;
        }

        if (element == SpecialElement.Ice)
        {
            return iceSound;
        }

        return fireSound;
    }
}

// Continue 팁)
// 1. continue : 이번 것만 건너뛰고 다음 반복으로 감
// 2. break : 반복문 자체를 끝냄
// 3. return : 함수 자체를 끝냄
