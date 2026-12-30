using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Xml.Serialization;
using UnityEngine;
using static PlayerElement;

public class FireBall : MonoBehaviour
{
    public float speed;
    public float dir = 1f;

    public float distance;
    public LayerMask isLayer;

    private Animator anim;
    private bool isHit = false; // 이미 뭔가에 맞았는지

    public bool isComboSpecial = false; // true면 콤보로 이어진 장풍, false면 단독 장풍

    private Collider2D ignoredCollider; // 이미 장풍 회피에 성공한 보스의 Collider를 기억하는 변수. (스테이지1보스 장풍 무시)

    public ComboUI comboUI;

    private SpriteRenderer sr;

    public SpecialElement element = SpecialElement.Fire; // 이 장풍이 어떤 속성인지 저장

    void Awake()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    // Start is called before the first frame update
    void Start()
    {
        if (sr != null)
        {
            sr.flipX = dir < 0; // PlayerAttack스크립트에서 정해진 dir값을 보고 장풍 그림을 뒤집을지 결정함 (이 스크립트가 장풍오브젝트에 할당될거기 때문에 이 코드로 인해 장풍 스프라이트가 뒤집히던지 됨)
        }

        Invoke("DestroyBullet", 2f); // 장풍이 생성되자마자 2초 뒤 DestroyBullet() 함수 실행
    }

    // Update is called once per frame
    void Update()
    {
        if (isHit) // 이미 맞은 상태면 더 이상 이동/충돌검사 X
        {
            return;
        }

        RaycastHit2D ray = Physics2D.Raycast(transform.position, transform.right * dir, distance, isLayer); // 예를 들어 왼쪽으로 쏠 때는 dir = -1인데, Raycast 방향이 계속 transform.right만 보면 오른쪽 검사로 남을 수 있어서 장풍 이동 방향과 Raycast 검사 방향을 맞춰주는 게 좋다.

        if (ray.collider != null && ray.collider == ignoredCollider) // 이미 회피한 보스면 무시 (이미 장풍을 보스 너머로 강제로 넘겼으니 없어도 될 듯. 안전장치로 넣은 것. 근데 해보니 안넣으면 장풍이 보스 통과를 안하고 터짐)
        {
            transform.Translate(Vector2.right * dir * speed * Time.deltaTime);
            return;
        }

        if (ray.collider != null)
        {
            if(ray.collider.tag == "Enemy")
            {
                Stage1Boss boss = ray.collider.GetComponent<Stage1Boss>(); // 감지된 Enemy가 Stage1Boss 인지 확인 (맞으면 boss에 들어감)
                if (boss != null)
                {
                    if (boss.TryAvoidFireBall(isComboSpecial)) // 이 장풍을 회피할 수 있나요?
                    {
                        ignoredCollider = ray.collider; // 이 보스를 기억함. 이 보스는 이번 장풍에서 회피 성공한 대상이다. 앞으로 이 장풍은 이 보스를 무시해라
                        transform.position += transform.right * dir * 2f; // 장풍의 위치를 앞으로 확 옮김
                        return;
                    }
                }


                Debug.Log("명중");

                EnemyBase enemy = ray.collider.GetComponent/*InParent*/<EnemyBase>();
                if (enemy != null)
                {
                    int damage = GetDamageByElement();

                    enemy.TakeHit(damage);

                    EnemyStatusEffect status = ray.collider.GetComponent<EnemyStatusEffect>();

                    if (status != null)
                    {
                        status.ApplyElementEffect(element);
                    }

                    if (comboUI != null)
                    {
                        comboUI.AddCombo();
                    }
                }
            }

            HitBullet();
            return;
        }

        transform.Translate(Vector2.right * dir * speed * Time.deltaTime);

        //if (transform.rotation.y == 0) // 위와 같은 의미 다른방식
        //{
        //    transform.Translate(transform.right * speed * Time.deltaTime);
        //}
        //else
        //{
        //    transform.Translate(transform.right * -1 * speed * Time.deltaTime);
        //}
    }

    void HitBullet()
    {
        isHit = true; // 이제부터 이동 멈춤

        CancelInvoke("DestroyBullet"); // 2초 뒤 삭제 예약 취소

        if (anim != null)
        {
            anim.SetTrigger("hitBullet"); // FireHit로 넘어갈 트리거. 맞는 애니 실행
            Invoke("DestroyBullet", 0.2f); // 잠깐 보여준 뒤 삭제
        }
        else // 애니가 없으면 (안전장치)
        {
            DestroyBullet();
        }
    }

    void DestroyBullet()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        float checkDir = dir;

        Gizmos.DrawLine(
            transform.position,
            transform.position + transform.right * checkDir * distance
        );
    }

    private int GetDamageByElement()
    {
        if (element == SpecialElement.Fire)
        {
            return 5;
        }

        if (element == SpecialElement.Water)
        {
            return 1;
        }

        if (element == SpecialElement.Electric)
        {
            return 5;
        }

        if (element == SpecialElement.Ice)
        {
            return 1;
        }

        return 5;
    }
}
