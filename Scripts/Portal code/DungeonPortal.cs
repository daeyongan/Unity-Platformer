using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DungeonPortal : MonoBehaviour
{
    private bool isPlayerNear = false;

    public GameObject dungeonConfirmPanel;

    private bool isConfirmOpen = false;

    // 다른 스크립트에서도 확인창이 열려 있는지 확인하기 위한 변수
    public static bool isDungeonConfirmOpen = false;

    private void Update()
    {
        if (isConfirmOpen == true)
        {
            if (Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                YesButton();
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                NoButton();
            }

            return;
        }

        if (isPlayerNear == true && Input.GetKeyDown(KeyCode.F))
        {
            dungeonConfirmPanel.SetActive(true);

            isConfirmOpen = true;
            isDungeonConfirmOpen = true;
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

    public void YesButton()
    {
        dungeonConfirmPanel.SetActive(false);

        isConfirmOpen = false;
        isDungeonConfirmOpen = false;

        LoadingManager.LoadScene("Stage1Boss");
    }

    public void NoButton()
    {
        dungeonConfirmPanel.SetActive(false);

        isConfirmOpen = false;
        isDungeonConfirmOpen = false;
    }

    private void OnDisable()
    {
        isDungeonConfirmOpen = false;
    }
}
