using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CuepointBackgroundPreloader : MonoBehaviour
{
    public static CuepointBackgroundPreloader Instance
    {
        get;
        private set;
    }

    public CuepointPreloadAssets sharedAssets;

    public string firstLevelScene = "Level1";

    public bool preloadFirstLevel = true;
    public bool preloadAudio = false;
    public bool warmUpShaders = false;

    public bool SharedAssetsReady { get; private set; }

    public bool IsLoadingScene { get; private set; }

    public float LoadingProgress { get; private set; }

    public string PreparedScene { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        Application.backgroundLoadingPriority =
            ThreadPriority.Low;
    }

    private IEnumerator Start()
    {
        yield return null;

        yield return PrepareSharedAssets();

        SharedAssetsReady = true;

        if (preloadFirstLevel &&
            !string.IsNullOrEmpty(firstLevelScene))
        {
            yield return PrepareLevel(firstLevelScene);
        }
    }

    private IEnumerator PrepareSharedAssets()
    {
        if (sharedAssets == null)
            yield break;

        // Direct references keep shared resources available.
        yield return null;

        if (warmUpShaders &&
            sharedAssets.shaderVariants != null)
        {
            sharedAssets.shaderVariants.WarmUp();
        }

        yield return null;

        // Audio preparation has lower priority.
        if (preloadAudio &&
            sharedAssets.audioClips != null)
        {
            foreach (AudioClip clip in sharedAssets.audioClips)
            {
                if (clip == null)
                    continue;

                if (clip.loadState ==
                    AudioDataLoadState.Unloaded)
                {
                    clip.LoadAudioData();
                }

                yield return null;
            }
        }
    }

    public IEnumerator PrepareLevel(string sceneName)
    {
        while (IsLoadingScene)
            yield return null;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "Scene is missing from Build Profiles: " +
                sceneName);

            yield break;
        }

        Scene existingScene =
            SceneManager.GetSceneByName(sceneName);

        if (existingScene.IsValid() &&
            existingScene.isLoaded)
        {
            PreparedScene = sceneName;
            LoadingProgress = 1f;

            yield break;
        }

        IsLoadingScene = true;
        LoadingProgress = 0f;

        // Remove an unused preloaded level.
        if (!string.IsNullOrEmpty(PreparedScene) &&
            PreparedScene != sceneName)
        {
            Scene previous =
                SceneManager.GetSceneByName(PreparedScene);

            if (previous.IsValid() && previous.isLoaded &&
                previous != SceneManager.GetActiveScene())
            {
                yield return SceneManager.UnloadSceneAsync(
                    previous);
            }
        }

        PreparedScene = null;

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(
                sceneName,
                LoadSceneMode.Additive);

        if (operation == null)
        {
            IsLoadingScene = false;
            yield break;
        }

        while (!operation.isDone)
        {
            LoadingProgress = Mathf.Clamp01(
                operation.progress / 0.9f);

            yield return null;
        }

        PreparedScene = sceneName;
        LoadingProgress = 1f;
        IsLoadingScene = false;

        Debug.Log("Level prepared: " + sceneName);
    }
}