using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElfArrow : MonoBehaviour
{
    public float speed = 7f;
    public float destroyTime = 3f;

    public LayerMask groundLayer; // 바닥 레이어

    private float moveDir; // 화살이 어느 방향으로 날아갈지를 저장
    private int damage;
    private LayerMask playerLayer;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;
    private Collider2D col;

    private bool isHit = false; // 이미 플레이어에게 맞은 화살인지

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
    }

    private void Start()
    {
        Destroy(gameObject, destroyTime); // 아무것에도 맞지 않은 화살은 일정 시간이 지나면 자동 삭제
    }

    public void SetArrow(float dir, int arrowDamage, LayerMask targetLayer) // 엘프가 화살을 생성한 직후 화살에게 필요한 정보를 전달하는 함수
    {
        moveDir = dir;
        damage = arrowDamage;
        playerLayer = targetLayer;

        if (sr != null)
        {
            sr.flipX = moveDir < 0f; // 화살 원본 이미지가 오른쪽을 본다고 가정. 왼쪽으로 날아갈 때만 뒤집음
        }

        if (rb != null)
        {
            rb.velocity = new Vector2(moveDir * speed, 0f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isHit) // 이미 충돌처리가 끝난 화살이면 아무것도 하지 않고 종료
        {
            return;
        }

        //bool isPlayer = ((1 << other.gameObject.layer) & playerLayer.value) != 0;
        //// 방금 화살과 부딪힌 other 의 Layer 가 우리가 지정한 Player Layer 에 포함되어 있는가? 를 검사.
        //// 플레이어라면 is Player = true.  바닥같은 물체라면 is Player = false.
        bool isPlayer = other.CompareTag("Player"); // 위 코드 헷갈려서 이렇게 수정
        // other 오브젝트의 Tag가 "Player" 인가?

        if (isPlayer)
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>(); // 화살과 부딪힌 플레이어 에게서 PlayerHealth 스크립트를 찾음.

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage, transform);
            }

            isHit = true;
            Destroy(gameObject);
            return;
        }

        //bool isGround = ((1 << other.gameObject.layer) & groundLayer.value) != 0;
        bool isGround = other.CompareTag("Ground"); // 위 코드 헷갈려서 이렇게 수정

        if (isGround)
        {
            isHit = true;
            Destroy(gameObject);
        }
    }
}