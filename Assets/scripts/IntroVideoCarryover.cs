
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

[RequireComponent(typeof(Canvas))]
public class IntroVideoCarryover : MonoBehaviour
{
    public static IntroVideoCarryover Instance { get; private set; }

    private Canvas introCanvas;
    private GraphicRaycaster raycaster;
    private VideoPlayer introVideo;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        introCanvas = GetComponent<Canvas>();
        raycaster = GetComponent<GraphicRaycaster>();
        introVideo = GetComponentInChildren<VideoPlayer>(true);

        DontDestroyOnLoad(gameObject);

        SceneManager.activeSceneChanged += OnSceneChanged;
    }

    private void OnSceneChanged(Scene previous, Scene current)
    {
        // Keep the original video audio playing in SongSelection.
        if (current.name.StartsWith(
            "SongSelection",
            StringComparison.OrdinalIgnoreCase))
        {
            // Hide the old menu without stopping the video.
            introCanvas.enabled = false;

            if (raycaster != null)
                raycaster.enabled = false;

            return;
        }

        // Do nothing while still in the intro scene.
        if (current.name == "Intro 1")
            return;

        // Menu or gameplay: stop and remove the intro.
        StopIntroAudio();
    }

    public static void StopIntroAudio()
    {
        if (Instance == null)
            return;

        IntroVideoCarryover current = Instance;
        Instance = null;

        if (current.introVideo != null)
            current.introVideo.Stop();

        Destroy(current.gameObject);
    }

    private void OnDestroy()
    {
        SceneManager.activeSceneChanged -= OnSceneChanged;

        if (Instance == this)
            Instance = null;
    }
}
