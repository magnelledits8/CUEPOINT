
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CuepointLevelLoader : MonoBehaviour
{
    [Header("Loading Settings")]
    public GameObject loadingPanel;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip clickSound;

    public bool IsLoading { get; private set; }
    public float LoadingProgress { get; private set; }

    public void LoadLevel(string sceneName)
    {
        if (IsLoading)
            return;

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("No scene name assigned.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("Scene missing from Build Profiles: " + sceneName);
            return;
        }

        StartCoroutine(LoadLevelRoutine(sceneName));
    }

    private IEnumerator LoadLevelRoutine(string sceneName)
    {
        IsLoading = true;
        LoadingProgress = 0f;

        if (audioSource != null && clickSound != null)
            audioSource.PlayOneShot(clickSound);

        if (loadingPanel != null)
            loadingPanel.SetActive(true);

        yield return null;

        CuepointBackgroundPreloader preloader =
            CuepointBackgroundPreloader.Instance;

        if (preloader != null)
        {
            while (!preloader.SharedAssetsReady)
                yield return null;
        }

        Time.timeScale = 1f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(
            sceneName,
            LoadSceneMode.Single
        );

        if (operation == null)
        {
            IsLoading = false;

            if (loadingPanel != null)
                loadingPanel.SetActive(false);

            Debug.LogError("Failed to load: " + sceneName);
            yield break;
        }

        while (!operation.isDone)
        {
            LoadingProgress = Mathf.Clamp01(
                operation.progress / 0.9f
            );

            yield return null;
        }

        LoadingProgress = 1f;
        IsLoading = false;
    }
}
