using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ComboUI : MonoBehaviour
{
    public TextMeshProUGUI comboText; // Canvas 안에 있는 UI텍스트

    public float comboResetTime = 1.0f; // 마지막 타격 후 몇 초 동안 추가타가 없으면 콤보를 초기화할지 정하는 시간

    private int comboCount = 0; // 현재 콤보 수
    private float comboTimer = 0f; // 콤보가 유지되는 남은 시간

    void Start()
    {
        comboText.gameObject.SetActive(false);  // 게임 시작 시 콤보 텍스트 숨김
    }

    // Update is called once per frame
    void Update()
    {
        if (comboCount > 0) // 콤보가 1 이상이면 타이머를 줄임
        {
            comboTimer -= Time.deltaTime;

            if (comboTimer <= 0f)
            {
                ResetCombo();
            }
        }
    }

    public void AddCombo()
    {
        Debug.Log("AddCombo 실행됨");

        comboCount++;
        comboTimer = comboResetTime;

        if (comboCount >= 2) //2Hit 이상일 때만 화면에 보여줌
        {
            comboText.gameObject.SetActive(true);
            comboText.text = comboCount + "Hit";
        }
    }

    public void ResetCombo()
    {
        comboCount = 0;
        comboTimer = 0f;
        comboText.gameObject.SetActive(false);
    }
}
