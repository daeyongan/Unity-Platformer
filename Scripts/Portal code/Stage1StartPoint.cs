using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stage1StartPoint : MonoBehaviour
{
    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            player.transform.position = transform.position;
        }
    }
    // 왼쪽 player.transform.position은 플레이어의 현재 위치
    // 오른쪽 transform.position은 Stage1StartPoint의 위치
}
