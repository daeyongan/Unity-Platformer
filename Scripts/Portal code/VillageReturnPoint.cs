using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VillageReturnPoint : MonoBehaviour
{
    private void Start()
    {
        if (ReturnPortal.isReturningToVillage == false)
        {
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            player.transform.position = transform.position;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.velocity = Vector2.zero;
            }

            ReturnPortal.isReturningToVillage = false;
        }
    }
}
