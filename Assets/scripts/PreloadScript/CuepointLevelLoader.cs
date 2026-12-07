using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CuepointLevelLoader : MonoBehaviour
{
    public GameObject loadingPanel;

    private bool isTransitioning;

    public void LoadLevel(string sceneName)
    {
        if (isTransitioning)
            return;

        StartCoroutine(LoadLevelRoutine(sceneName));
    }

    private IEnumerator LoadLevelRoutine(string sceneName)
    {
        isTransitioning = true;

        if (loadingPanel != null)
            loadingPanel.SetActive(true);

        CuepointBackgroundPreloader preloader =
            CuepointBackgroundPreloader.Instance;

        if (preloader == null)
        {
            Debug.LogError("Background Preloader is missing.");

            ResetLoading();
            yield break;
        }

        Scene menuScene =
            SceneManager.GetActiveScene();

        while (!preloader.SharedAssetsReady)
            yield return null;

        yield return preloader.PrepareLevel(sceneName);

        Scene levelScene =
            SceneManager.GetSceneByName(sceneName);

        if (!levelScene.IsValid() || !levelScene.isLoaded)
        {
            Debug.LogError("Level could not be loaded.");

            ResetLoading();
            yield break;
        }

        CuepointLevelBootstrap bootstrap = null;

        foreach (GameObject root in
                 levelScene.GetRootGameObjects())
        {
            bootstrap =
                root.GetComponentInChildren
                    <CuepointLevelBootstrap>(true);

            if (bootstrap != null)
                break;
        }

        if (bootstrap == null ||
            bootstrap.gameplayRoot == null)
        {
            Debug.LogError("Level Bootstrap is missing.");

            ResetLoading();
            yield break;
        }

        SceneManager.SetActiveScene(levelScene);

        // Disable the old menu before gameplay starts.
        if (menuScene != levelScene)
        {
            foreach (GameObject root in
                     menuScene.GetRootGameObjects())
            {
                root.SetActive(false);
            }
        }

        bootstrap.BeginGameplay();

        if (menuScene != levelScene)
        {
            SceneManager.UnloadSceneAsync(menuScene);
        }

        isTransitioning = false;
    }

    private void ResetLoading()
    {
        if (loadingPanel != null)
            loadingPanel.SetActive(false);

        isTransitioning = false;
    }
}