using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cloud : MonoBehaviour
{
    public float speed = 0.3f; // 구름이 스스로 이동하는 속도
    public float resetX = -25.6f; // 너무 왼쪽으로 가면 다시 보낼 기준
    public float startX = 25.6f; // 다시 시작할 x 위치

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < resetX)
        {
            transform.position = new Vector3(startX, transform.position.y, transform.position.z);
        }
    }
}
