using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using System.Xml.Serialization;

public class MainButtonManager : MonoBehaviour
{
    public GameObject mainCanvas;
    public GameObject settingsCanvas;
    public GameObject loadSlotCanvas;

    public GameObject slot1SelectImage;
    public GameObject slot2SelectImage;
    public GameObject slot3SelectImage;

    private int selectedSlot = 0;

    [Header("Audio Mixer")]
    public AudioMixer audioMixer;
    public Slider masterVolSlider;
    public Slider BGMVolSlider;
    public Slider SFXVolSlider;
    public Slider UIVolSlider;

    [Header("BGM")]
    public AudioSource BGMAudio;

    //public AudioSource buttonAudio;

    public SaveManager saveManager;

    void Awake()
    {
        //if (PlayerPrefs.GetInt("FirstPlay") == 0)
        //{
        //    masterVolSlider.value = 0.5f;
        //    BGMVolSlider.value = 0.5f;
        //    SFXVolSlider.value = 0.5f;
        //    UIVolSlider.value = 0.5f;
        //}
        //else if (PlayerPrefs.GetInt("FirstPlay") != 0)
        //{
        //    masterVolSlider.value = PlayerPrefs.GetFloat("Master");
        //    BGMVolSlider.value = PlayerPrefs.GetFloat("BGM");
        //    SFXVolSlider.value = PlayerPrefs.GetFloat("SFX");
        //    UIVolSlider.value = PlayerPrefs.GetFloat("UI");
        //}

        // 저장된 음량 불러오기
        masterVolSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("Master", 0.5f));
        BGMVolSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("BGM", 0.5f));
        SFXVolSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("SFX", 0.5f));
        UIVolSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("UI", 0.5f));
    }

    // Start is called before the first frame update
    void Start()
    {
        mainCanvas.SetActive(true);
        settingsCanvas.SetActive(false);
        loadSlotCanvas.SetActive(false);

        BGMAudio.Play();

        // 저장된 음량 적용
        SetMasterVolume();
        SetBGMVolume();
        SetSFXVolume();
        SetUIVolume();
    }

    public void SetMasterVolume()
    {
        float volume = masterVolSlider.value;  //volume은 변수니까 소문자
        audioMixer.SetFloat("Master", Mathf.Log10(volume) * 20); // Mathf.Log10(volume) * 20 //(이건 암기)

        PlayerPrefs.SetFloat("Master", volume);
    }

    public void SetBGMVolume()
    {
        float volume = BGMVolSlider.value;
        audioMixer.SetFloat("BGM", Mathf.Log10(volume) * 20);

        PlayerPrefs.SetFloat("BGM", volume);
    }

    public void SetSFXVolume()
    {
        float volume = SFXVolSlider.value;
        audioMixer.SetFloat("SFX", Mathf.Log10(volume) * 20);

        PlayerPrefs.SetFloat("SFX", volume);
    }

    public void SetUIVolume()
    {
        float volume = UIVolSlider.value;
        audioMixer.SetFloat("UI", Mathf.Log10(volume) * 20);

        PlayerPrefs.SetFloat("UI", volume);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GameStartButton()
    {
        //buttonAudio.Play();
        //PlayerPrefs.SetFloat("Master", masterVolSlider.value);
        //PlayerPrefs.SetFloat("BGM", BGMVolSlider.value);
        //PlayerPrefs.SetFloat("SFX", SFXVolSlider.value);
        //PlayerPrefs.SetFloat("UI", UIVolSlider.value);

        PlayerPrefs.SetInt("FirstPlay", 1); // FirstPlay 라는 이름표를 가진 저장공간에 정수 1을 저장 (지피티 Awake부분 설명 있음)

        PlayerPrefs.Save();

        ReturnPortal.isReturningToVillage = false;

        LoadingManager.LoadScene("VillageScene");
    }

    public void ContinueButton() // 이어하기 버튼 눌렀을 때 슬롯창 띄우는 함수
    {
        //buttonAudio.Play();

        mainCanvas.SetActive(false);
        loadSlotCanvas.SetActive(true);

        SelectSlot(0);
    }

    public void LoadSlotBackButton() // 슬롯창에서 뒤로가기 버튼을 눌렀을 때 다시 메인메뉴로 돌아오게 하는 함수
    {
        //buttonAudio.Play();

        mainCanvas.SetActive(true);
        loadSlotCanvas.SetActive(false);

        SelectSlot(0);
    }

    public void SelectSlot(int slotNumber)
    {
        selectedSlot = slotNumber;

        slot1SelectImage.SetActive(slotNumber == 1);
        slot2SelectImage.SetActive(slotNumber == 2);
        slot3SelectImage.SetActive(slotNumber == 3);
    }

    public void LoadSlotButton(int slotNumber) // 슬롯버튼을 눌렀을 때 어떤 슬롯인지 확인하기 위한 함수
    {
        //buttonAudio.Play();

        SaveData data = saveManager.LoadGame(slotNumber); // 예를 들어 저장 2 버튼을 눌렀다면 LoadGame(2) 가 됨.

        if (data != null)
        {
            PlayerPrefs.Save();

            ReturnPortal.isReturningToVillage = false;

            LoadingManager.LoadScene(data.sceneName); // 저장했던 씬에 들어감
        }
        else
        {
            Debug.Log(slotNumber + "번 슬롯에는 저장된 게임이 없습니다.");
        }
    }

    public void SettingsCanvasOnButton()
    {
        //buttonAudio.Play();
        mainCanvas.SetActive(false);
        settingsCanvas.SetActive(true);
    }

    public void SettingCanvasOffButton()
    {
        PlayerPrefs.Save();

        //buttonAudio.Play();
        mainCanvas.SetActive(true);
        settingsCanvas.SetActive(false);
    }

    public void GameExitButton()
    {
        //buttonAudio.Play();
        //PlayerPrefs.SetFloat("Master", masterVolSlider.value);
        //PlayerPrefs.SetFloat("BGM", BGMVolSlider.value);
        //PlayerPrefs.SetFloat("SFX", SFXVolSlider.value);
        //PlayerPrefs.SetFloat("UI", UIVolSlider.value);

        PlayerPrefs.SetInt("FirstPlay", 1);

        PlayerPrefs.Save();

        Application.Quit();
    }
}
