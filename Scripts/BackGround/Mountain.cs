using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.UIElements;

public class Mountain : MonoBehaviour
{
    public Transform cameraTransform; // 메인 카메라
    public Transform[] backgrounds; // 배경 3개 넣기
    //public float backgroundWidth = 25.6f; // 배경 1개의 가로 길이

    public float backgroundWidth;

    void Start()
    {
        SpriteRenderer sr = backgrounds[0].GetComponentInChildren<SpriteRenderer>(); // 알아서 backgroundWidth 찾아줄 때
        backgroundWidth = sr.bounds.size.x; // 알아서 backgroundWidth 찾아줄 때
    }

    // Update is called once per frame
    void Update()
    {
        // 기존 카메라가 삭제되었다면 현재 메인 카메라를 다시 찾음
        if (cameraTransform == null)
        {
            if (Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
            else
            {
                return;
            }
        }

        for (int i = 0; i < backgrounds.Length; i++)
        {
            // 카메라보다 배경이 너무 왼쪽으로 멀어졌다면
            if (cameraTransform.position.x - backgrounds[i].position.x >= backgroundWidth) //지금 보고 있는 배경이 카메라보다 너무 왼쪽으로 밀려났니 검사하는 조건
            {
                // 현재 배경들 중 가장 오른쪽에 있는 배경 찾기
                Transform rightMost = backgrounds[0]; // 일단 첫 번째 배경을 가장 오른쪽 후보라고 가정하고 시작하자. 그리고 나머지 배경들과 비교해서 진짜 가장 오른쪽을 찾아내자. (0번이 60이라는 위치로 넘어가면 0번이 가장 오른쪽)

                for (int j = 1; j < backgrounds.Length; j++)
                {
                    if (backgrounds[j].position.x > rightMost.position.x)
                    {
                        rightMost = backgrounds[j];
                    }
                }

                // 화면 밖으로 나간 배경을 맨 오른쪽 뒤로 이동
                backgrounds[i].position = new Vector3(rightMost.position.x + backgroundWidth, backgrounds[i].position.y, backgrounds[i].position.z);
            }

            // 2. 카메라보다 배경이 너무 오른쪽으로 멀어졌다면
            else if (backgrounds[i].position.x - cameraTransform.position.x >= backgroundWidth)
            {
                Transform leftMost = backgrounds[0];

                for (int j = 1; j < backgrounds.Length; j++)
                {
                    if (backgrounds[j].position.x < leftMost.position.x)
                    {
                        leftMost = backgrounds[j];
                    }
                }

                backgrounds[i].position = new Vector3(leftMost.position.x - backgroundWidth, backgrounds[i].position.y, backgrounds[i].position.z);
            }
        }
    }
}
