using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneKeeper : MonoBehaviour //(PlayerPersistnet 스크립트 삭제하고 대신 사용)
{
    private static SceneKeeper instance; // 현재 살아있는 SceneKeeper를 저장하는 변수

    private void Awake() // 당연히 이 플레이어A가 씬1에서 씬2로 넘어가면 다시 void Awake는 실행 안함
    {
        // instance에 이미 오브젝트가 저장되어 있고, 그 오브젝트가 현재 나 자신이 아니라면 현재 오브젝트를 삭제
        if (instance != null && instance != this) // 중복 플레이어 방지 목적 (예를 들어 마을에도 플레이어가 있고 던전에도 플레이어가 있으면)
        {
            Destroy(gameObject);
            return;
        }

        instance = this; // 플레이어가 처음 생성되면 이것이 됨. 그래서 instance가 현재 Player 를 가리키게 됨.

        DontDestroyOnLoad(gameObject); // 씬이 변경되어도 플레이어를 삭제하지 않음
    }
}
