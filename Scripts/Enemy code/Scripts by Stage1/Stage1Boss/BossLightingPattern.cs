using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossLightingPattern : MonoBehaviour
{
    [Header("낙뢰 패턴")]
    public GameObject lightningPrefab;
    public GameObject warningLinePrefab;

    public float coolTime = 5f; // 낙뢰 몇초마다? 쿨타임
    public float chance = 0.7f; // 실제 발동 확률

    [Header("낙뢰 위치")]
    public float minFrontDistance = 2f; // 보스 앞 최소 거리
    public float maxFrontDistance = 10f; // 보스 앞 최대 거리
    public float lightningY = 0f; // 낙뢰가 생성될 y 위치

    [Header("경고 시간")]
    public float warningTime = 2f;

    [Header("데미지")]
    public int damage = 20;
    public Vector2 hitBoxSize = new Vector2(1.5f, 5f);
    public LayerMask playerLayer;

    public float lightningDestroyTime = 0.5f;

    private float lastUseTime;

    private Vector3 lastSpawnPos; // 낙뢰 기즈모 낙뢰에서 보이게 하기 위한 변수 추가

    [Header("공격 효과음")]
    public AudioClip lightningSound;

    private Stage1Boss boss;
    private SpriteRenderer sr;

    void Awake()
    {
        boss = GetComponent<Stage1Boss>();
        sr = GetComponent<SpriteRenderer>();    

        lastUseTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (boss == null || sr == null)
        {
            return;
        }

        if (boss.IsDead)
        {
            return;
        }

        if (boss.phase < 2)
        {
            return;
        }

        if (Time.time - lastUseTime < coolTime)
        {
            return;
        }

        lastUseTime = Time.time; // 낙뢰 사용 시도 시간

        if (Random.value > chance) // Random.value는 0 이상 1 이하의 랜덤 실수를 만듦
        {
            return;
        }

        StartCoroutine(LightningRoutine());
    }

    private IEnumerator LightningRoutine()
    {
        float dir = sr.flipX ? -1f : 1f; // 보스가 보는 방향
        float randomDistance = Random.Range(minFrontDistance, maxFrontDistance); // 보스 앞 몇 칸? 랜덤

        Vector3 spawnPos = new Vector3(transform.position.x + dir * randomDistance, lightningY, 0f); // 낙뢰가 떨어질 위치

        lastSpawnPos = spawnPos; // 낙뢰 기즈모 낙뢰에 적용되게 하기 위한 

        GameObject warning = null;

        if (warningLinePrefab != null)
        {
            warning = Instantiate(warningLinePrefab, spawnPos, Quaternion.identity); // 경고선 생성
        }

        yield return new WaitForSeconds(warningTime); // 경고선을 보여준 채로 기다림

        if (warning != null)
        {
            Destroy(warning); // 시간이 지나면 경고선 삭제
        }

        boss.PlayAttackSound(lightningSound);

        if (lightningPrefab != null)
        {
            GameObject lightning = Instantiate(lightningPrefab, spawnPos, Quaternion.identity); // 1.낙뢰 이펙트를 만들고
            Destroy(lightning, lightningDestroyTime); // 2. 잠시 뒤 삭제
        }

        Collider2D hit = Physics2D.OverlapBox(spawnPos, hitBoxSize, 0f, playerLayer); // 낙뢰 위치에 박스 판정을 만들어서 플레이어가 있는지 검사
        //spawnPos 위치를 중심으로 hitBoxSize 크기의 박스를 만들고 playerLayer에 해당하는 오브젝트가 그 안에 있는지 검사해라

        if (hit != null) // 박스 안에서 플레이어를 찾았다면
        {
            PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>(); // 찾은 오브젝트에서 PlayerHealth 스크립트를 가져옴. '이 오브젝트가 체력을 가진 프렐이어인가?' 를 확인

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage, transform); // 플레이어에게 damage만큼 데미지를 주고, 공격자는 이 낙뢰 패턴 오브젝트로 전달한다
                // transform은 현재 BossLightingPattern 스크립트가 붙어있는 보스의 Transform 임.
                // 데미지를 주기 위해서 transform이 필요한 것이 아니라, "누가 공격했는지"를 알려주기 위해 전달하는 것
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(lastSpawnPos, hitBoxSize);
    }
}
