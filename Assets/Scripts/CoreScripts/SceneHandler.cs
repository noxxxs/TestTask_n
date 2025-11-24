using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneHandler : MonoBehaviour
{
    public static SceneHandler instance;

    private int _previousSceneIndex = 1;
    private int _currentSceneIndex = 1;

    [SerializeField] private float _minLoadingScreenTime = 1;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        } else
        {
            instance = this;
        }
    }
    private void Start()
    {
        SceneManager.LoadScene("Menu", LoadSceneMode.Additive);
    }

    public void LoadNextScene(int sceneIndex)
    {
        StartCoroutine(LoadNextSceneCoroutine(sceneIndex));
    }

    IEnumerator LoadNextSceneCoroutine(int targetSceneIndex)
    {
        _previousSceneIndex = _currentSceneIndex;
        // Active and Handle Loading Sreen
        int loadingSceneIndex = 2;
        AsyncOperation loadinScreenOperation = SceneManager.LoadSceneAsync(loadingSceneIndex, LoadSceneMode.Additive); 

        while (!loadinScreenOperation.isDone)
        {
            yield return null;
        }
        _currentSceneIndex = loadingSceneIndex;

        while (LoadingScreenManager.instance == null)
        {
            yield return null;
        }

        // upload Loading Scene
        AsyncOperation uploadPreviousSceneOperation = SceneManager.UnloadSceneAsync(SceneManager.GetSceneByBuildIndex(_previousSceneIndex));
        while (!uploadPreviousSceneOperation.isDone)
        {
            yield return null;
        }

        // Load next target Scene
        AsyncOperation loadNewSceneOperation = SceneManager.LoadSceneAsync(targetSceneIndex, LoadSceneMode.Additive);
        loadNewSceneOperation.allowSceneActivation = false;
        float elapsed = 0f;
        float sliderValue = 0f;
        while (!loadNewSceneOperation.isDone)
        {
            float targetProgress = Mathf.Clamp01(loadNewSceneOperation.progress / 0.9f);
            elapsed += Time.deltaTime;

            if (elapsed < _minLoadingScreenTime)
            {
                sliderValue = Mathf.Lerp(0f, 1f, elapsed / _minLoadingScreenTime);
            }
            else
            {
                sliderValue = Mathf.Max(sliderValue, targetProgress);
            }

            LoadingScreenManager.instance.SetSliderValue(sliderValue);

            if (elapsed >= _minLoadingScreenTime && loadNewSceneOperation.progress >= 0.9f)
            {
                loadNewSceneOperation.allowSceneActivation = true;
            }

            yield return null;
        }

        _currentSceneIndex = targetSceneIndex;


        // upload Loading Scene
        AsyncOperation unploadLoagindSceneOperation = SceneManager.UnloadSceneAsync(loadingSceneIndex);
    }

}
