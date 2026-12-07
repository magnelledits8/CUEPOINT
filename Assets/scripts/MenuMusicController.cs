
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class MenuMusicController : MonoBehaviour
{
    public static MenuMusicController Instance { get; private set; }

    [Header("Intro 1 - Video Audio")]
    public VideoPlayer introVideo;

    [Header("Menu - Normal Music")]
    public AudioSource menuAudio;

    private void Awake()
    {
        // Only one menu music controller may exist.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Keep this object alive between scenes.
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;

        // The Intro 1 video already starts itself.
        // Never start separate music over the video.
        if (introVideo != null)
            return;

        // Normal Menu: start its existing music.
        if (menuAudio != null)
        {
            menuAudio.playOnAwake = false;
            menuAudio.loop = true;

            if (!menuAudio.isPlaying)
                menuAudio.Play();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string sceneName = scene.name.Replace(" ", "").ToLowerInvariant();

        bool isMenuScene =
            sceneName.StartsWith("intro1") ||
            sceneName == "menu" ||
            sceneName.StartsWith("songselection");

        // Stop menu audio when entering gameplay.
        if (!isMenuScene)
            StopMenuMusic();
    }

    public static void StopMenuMusic()
    {
        if (Instance == null)
            return;

        MenuMusicController current = Instance;
        Instance = null;

        if (current.introVideo != null)
            current.introVideo.Stop();

        if (current.menuAudio != null)
            current.menuAudio.Stop();

        Destroy(current.gameObject);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (Instance == this)
            Instance = null;
    }
}
