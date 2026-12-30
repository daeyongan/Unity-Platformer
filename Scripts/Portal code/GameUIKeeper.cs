using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameUIKeeper : MonoBehaviour
{
    private static GameUIKeeper instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);
    }
}
