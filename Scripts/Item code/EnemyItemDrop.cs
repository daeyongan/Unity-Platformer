using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyItemDrop : MonoBehaviour // 이 모몬스터가 죽었다는 신호를 받으면, 확률을 계산해서 성공할 경우 아이템을 생성.
{
    [Header("드롭 아이템")]
    public GameObject dropItemPrefab;

    [Header("드롭 확률")]
    [Range(0f, 1f)]
    public float dropChance = 0.8f;

    [Header("드롭 튕김")]
    public Transform player;
    public float dropHorizontalForce = 3f;
    public float dropUpForce = 5f;

    private EnemyBase enemyBase;

    private void Awake()
    {
        enemyBase = GetComponent<EnemyBase>();
    }

    private void OnEnable() // 오브젝트가 활성화 될 때
    {
        if (enemyBase != null)
        {
            enemyBase.OnDead += DropItem; // EnemyBase가 "죽었다" 신호를 보내면 DropItem() 함수를 실행해라
        }
        // 처음 OnDead의 호출목록은 [비어있음] 인데 위 코드로 OnDead의 호출목록 [DropItem] 이 됨
    }

    private void OnDisable() // 오브젝트가 비활성화 될 때
    {
        if (enemyBase != null)
        {
            enemyBase.OnDead -= DropItem; // 이제 DropItem() 연결을 해제해줘
        }
    }

    private void DropItem()
    {
        if (dropItemPrefab == null) // 만약 Inspector에서 Drop Item Prefab 을 깜빡하고 아무것도 넣지 않았다면 그 상태에서 아이템을 만들려고 하면 문제가 생길 수 있으므로 그냥 함수를 끝냄.
        {
            return;
        }

        float random = Random.Range(0f, 1f); // 실제 확률 판정은 여기서 0~1 사이의 랜덤 숫자를 하나 뽑음.

        if (random <= dropChance) // random값이 dropChance(0.3f)값보다 작거나 같으면
        {
            GameObject item = Instantiate(dropItemPrefab, transform.position, Quaternion.identity); // 몬스터가 죽은 위치에 재료아이템 생성
            // 이 순간 프리팹이 복제되어 새로운 아이템 오브젝트가 실제로 생성됨 (itemRb는 아이템 오브젝트에 실제로 붙어 있는 Rigidbody2D를 가리키고 있는 변수)

            Rigidbody2D itemRb = item.GetComponent<Rigidbody2D>(); // 방금 생성한 item에서 Rigidbody2D 컴포넌트를 찾아서 Rigidbody2D itemRb 에 넣어라.
            // item : 생성된 아이템 GameObject 자체를 가리킴
            // itemRb : 그 GameObject의 Inspector에 붙어 있는 Rigidbody2D 컴포넌트를 가리킴
            // item은 어떤 GameObject인지 지정해주는 역할을 하고 GetComponent<>()는 그 GameObject 안에서 내가 필요한 컴포넌트를 꺼내오는 역할
            // 여담으로 스크립트 내에 rb를 선언하면 스크립트 내에서 rb.velocity로 사용 가능한 듯

            if (itemRb != null)
            {
                float dropDir = 1f;

                if (player != null)
                {
                    if (player.position.x < transform.position.x)
                    {
                        dropDir = 1f; // 플레이어를 할당 해줘야 의도대로 템 떨어지고 할당 안하면 기본값 대로만 떨어짐
                    }
                    else
                    {
                        dropDir = -1f;
                    }
                }

                itemRb.velocity = new Vector2(dropDir * dropHorizontalForce, dropUpForce);
            }
        }
    }
}
