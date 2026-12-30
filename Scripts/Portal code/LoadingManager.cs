using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    public static string nextSceneName;

    public Slider loadingSlider;

    private void Start()
    {
        StartCoroutine(LoadSceneRoutine());
    }

    private IEnumerator LoadSceneRoutine()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(nextSceneName);

        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
        {
            loadingSlider.value = operation.progress / 0.9f;

            yield return null;
        }

        loadingSlider.value = 1f;

        yield return new WaitForSecondsRealtime(0.5f);

        operation.allowSceneActivation = true;
    }

    public static void LoadScene(string sceneName)
    {
        nextSceneName = sceneName;

        SceneManager.LoadScene("LoadingScene");
    }
}
// 씬이동 하려면 Build Setting 에서 설정해야함
