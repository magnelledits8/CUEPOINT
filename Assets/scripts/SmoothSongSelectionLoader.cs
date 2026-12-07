
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SmoothSongSelectionLoader : MonoBehaviour
{
    [Header("Scene Settings")]
    public string sceneName = "SongSelection";

    private bool isLoading = false;

    public void OpenSongSelection()
    {
        if (isLoading)
            return;

        StartCoroutine(LoadSmoothly());
    }

    private IEnumerator LoadSmoothly()
    {
        isLoading = true;

        // Load the next scene asynchronously.
        // Keep the existing intro video playing.
        AsyncOperation load =
            SceneManager.LoadSceneAsync(
                sceneName,
                LoadSceneMode.Single
            );

        if (load == null)
        {
            Debug.LogError(
                "Could not load scene: " + sceneName
            );

            isLoading = false;
            yield break;
        }

        // Wait while Unity loads the scene.
        // Do not stop or restart any audio.
        while (!load.isDone)
        {
            yield return null;
        }
    }
}
