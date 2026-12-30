using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GamePauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject savePanel;
    public GameObject settingsPanel;

    private bool isPause = false;

    public SaveManager saveManager;

    public GameObject slot1SelectImage;
    public GameObject slot2SelectImage;
    public GameObject slot3SelectImage;

    public GameObject player;
    public GameObject gameCamera;

    void Start()
    {
        pausePanel.SetActive(false);
        savePanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPause)
            {
                CloseMenu();
            }
            else
            {
                OpenMenu();
            }
        }
    }

    public void OpenMenu()
    {
        isPause = true;

        pausePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void CloseMenu()
    {
        isPause = false;

        pausePanel.SetActive(false);
        savePanel.SetActive(false);
        settingsPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void SelectSlot(int slotNumber)
    {
        slot1SelectImage.SetActive(slotNumber == 1);
        slot2SelectImage.SetActive(slotNumber == 2);
        slot3SelectImage.SetActive(slotNumber == 3);
    }

    public void SaveSlotButton(int slotNumber)
    {
        saveManager.SaveGame(slotNumber);
 
        savePanel.SetActive(false);
    }

    public void OpenSavePanel()
    {
        savePanel.SetActive(true);

        SelectSlot(0);
    }

    public void CloseSavePanel()
    {
        savePanel.SetActive(false);
    }

    public void OpenSettingsPanel()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettingsPanel()
    {
        PlayerPrefs.Save(); // 소리 설정값 저장

        CloseMenu(); // 모든 메뉴 닫고 게임 재개

        //settingsPanel.SetActive(false);
    }

    public void GoMainMenu()
    {
        Time.timeScale = 1f;

        Destroy(player);
        Destroy(gameCamera);

        SceneManager.LoadScene("MainScene");

        Destroy(gameObject);
    }
}
