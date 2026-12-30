using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossItemDrop : MonoBehaviour
{
    public GameObject iceMaterialPrefab;

    [Header("µå·Ó Æ¨±è")]
    public Transform player;
    public float minHorizontalForce = 2f;
    public float maxHorizontalForce = 4f;
    public float minUpForce = 4f;
    public float maxUpForce = 6f;

    public int minDropCount = 1;
    public int maxDropCount = 3;

    private EnemyBase enemyBase;

    private void Awake()
    {
        enemyBase = GetComponent<EnemyBase>();
    }

    private void OnEnable()
    {
        if (enemyBase != null)
        {
            enemyBase.OnDead += DropIceMaterial;
        }
    }

    private void OnDisable()
    {
        if (enemyBase != null)
        {
            enemyBase.OnDead -= DropIceMaterial;
        }
    }

    private void DropIceMaterial()
    {
        if (iceMaterialPrefab == null)
        {
            return;
        }

        int dropCount = Random.Range(minDropCount, maxDropCount + 1);

        for (int i = 0; i < dropCount; i++)
        {
            GameObject item = Instantiate(iceMaterialPrefab, transform.position, Quaternion.identity);

            Rigidbody2D itemRb = item.GetComponent<Rigidbody2D>();

            if (itemRb != null)
            {
                float dropDir = 1f;

                if (player != null)
                {
                    if (player.position.x < transform.position.x)
                    {
                        dropDir = 1f;
                    }
                    else
                    {
                        dropDir = -1f;
                    }
                }

                float randomHorizontalForce = Random.Range(minHorizontalForce, maxHorizontalForce);

                float randomUpForce = Random.Range(minUpForce, maxUpForce);

                itemRb.velocity = new Vector2(dropDir * randomHorizontalForce, randomUpForce);
            }
        }
    }
}
