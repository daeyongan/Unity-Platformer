using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public PlayerMP playerMP;

    public TextMeshProUGUI hpText;
    public Slider hpSlider;

    public TextMeshProUGUI mpText;
    public Slider mpSlider;

    void Start()
    {
        hpSlider.maxValue = playerHealth.maxHp;
        mpSlider.maxValue = playerMP.maxMp;
    }

    // Update is called once per frame
    void Update()
    {
        hpText.text = "HP : " + playerHealth.currentHp + " / " + playerHealth.maxHp;
        hpSlider.value = playerHealth.currentHp;

        mpText.text = "MP : " + playerMP.currentMp + " / " + playerMP.maxMp;
        mpSlider.value = playerMP.currentMp;
    }
}
