using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class GameAudioSettings : MonoBehaviour // VillageScene 설정창 전용 (MainScene의 MainButtonManager의 설정창 부분과 같음)
{
    [Header("오디오 믹서")]
    public AudioMixer audioMixer;

    [Header("소리 설정 슬라이더")]
    public Slider masterVolSlider;
    public Slider bgmVolSlider;
    public Slider sfxVolSlider;
    public Slider uiVolSlider;

    private void Awake()
    {
        // 저장된 소리 설정값 불러오기
        masterVolSlider.SetValueWithoutNotify(
            PlayerPrefs.GetFloat("Master", 0.5f));

        bgmVolSlider.SetValueWithoutNotify(
            PlayerPrefs.GetFloat("BGM", 0.5f));

        sfxVolSlider.SetValueWithoutNotify(
            PlayerPrefs.GetFloat("SFX", 0.5f));

        uiVolSlider.SetValueWithoutNotify(
            PlayerPrefs.GetFloat("UI", 0.5f));
    }

    private void Start()
    {
        // 불러온 설정값을 실제 소리에 적용
        SetMasterVolume();
        SetBGMVolume();
        SetSFXVolume();
        SetUIVolume();
    }

    // 전체 소리
    public void SetMasterVolume()
    {
        float volume = masterVolSlider.value;

        if (volume <= 0f)
        {
            audioMixer.SetFloat("Master", -80f);
        }
        else
        {
            audioMixer.SetFloat("Master",
                Mathf.Log10(volume) * 20f);
        }

        PlayerPrefs.SetFloat("Master", volume);
    }

    // 배경음악
    public void SetBGMVolume()
    {
        float volume = bgmVolSlider.value;

        if (volume <= 0f)
        {
            audioMixer.SetFloat("BGM", -80f);
        }
        else
        {
            audioMixer.SetFloat("BGM",
                Mathf.Log10(volume) * 20f);
        }

        PlayerPrefs.SetFloat("BGM", volume);
    }

    // 효과음
    public void SetSFXVolume()
    {
        float volume = sfxVolSlider.value;

        if (volume <= 0f)
        {
            audioMixer.SetFloat("SFX", -80f);
        }
        else
        {
            audioMixer.SetFloat("SFX",
                Mathf.Log10(volume) * 20f);
        }

        PlayerPrefs.SetFloat("SFX", volume);
    }

    // UI 효과음
    public void SetUIVolume()
    {
        float volume = uiVolSlider.value;

        if (volume <= 0f)
        {
            audioMixer.SetFloat("UI", -80f);
        }
        else
        {
            audioMixer.SetFloat("UI",
                Mathf.Log10(volume) * 20f);
        }

        PlayerPrefs.SetFloat("UI", volume);
    }

    // 설정값 저장
    public void SaveAudioSettings()
    {
        PlayerPrefs.Save();
    }
}
