using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnPortal : MonoBehaviour
{
    private bool isPlayerNear = false;

    public static bool isReturningToVillage = false;

    private void Update()
    {
        if (isPlayerNear == true && Input.GetKeyDown(KeyCode.F))
        {
            isReturningToVillage = true;

            LoadingManager.LoadScene("VillageScene");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
        }
    }
}
