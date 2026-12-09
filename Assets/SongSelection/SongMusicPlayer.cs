
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

[RequireComponent(typeof(AudioSource))]
[DisallowMultipleComponent]
public class SongMusicPlayer : MonoBehaviour
{
    [Header("Song Selection")]
    public SongSelectionController songSelectionController;

    [Header("Playback Settings")]
    [Range(0f, 1f)]
    public float defaultVolume = 0.75f;

    public bool loopTrack = true;

    [Header("Player Dimensions")]
    public float playerWidth = 600f;
    public float playerHeight = 120f;

    [Header("Button Settings")]
    public float buttonSize = 24f;
    public float buttonSpacing = 24f;
    public float verticalSpacing = 36f;

    [Header("Progress Bar")]
    public float progressBarHeight = 5f;
    public float handleWidth = 7f;
    public float handleHeight = 15f;

    [Header("Text Settings")]
    public float songNameFontSize = 22f;
    public float timeFontSize = 14f;
    public TMP_FontAsset font;

    [Header("Colors")]
    public Color accentColor =
        new Color32(60, 191, 207, 255);

    public Color sliderBackgroundColor =
        new Color32(65, 70, 77, 255);

    public Color iconColor = Color.white;

    [Header("UI References")]
    public Button previousButton;
    public Button playPauseButton;
    public Button nextButton;

    public Slider progressSlider;

    public TMP_Text trackNameText;
    public TMP_Text currentTimeText;
    public TMP_Text totalTimeText;

    public GameObject playIcon;
    public GameObject pauseIcon;

    private AudioSource source;
    private bool paused;
    private Coroutine pending;

    private void Awake()
    {
        source = GetComponent<AudioSource>();

        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = defaultVolume;
        source.loop = loopTrack;

        source.Stop();
        source.clip = null;

        if (previousButton != null)
            previousButton.onClick.AddListener(Previous);

        if (nextButton != null)
            nextButton.onClick.AddListener(Next);

        if (playPauseButton != null)
            playPauseButton.onClick.AddListener(TogglePlayback);

        if (progressSlider != null)
            progressSlider.onValueChanged.AddListener(Seek);

        if (trackNameText != null)
            trackNameText.text = "";

        Refresh();
    }

    private void Update()
    {
        source.volume = defaultVolume;
        source.loop = loopTrack;

        Refresh();
    }

    public void PlaySong(AudioClip clip, string title)
    {
        // Keep playing if the same track is selected.
        if (source.clip == clip && clip != null)
        {
            if (trackNameText != null)
                trackNameText.text = title;

            return;
        }

        StopMusic();

        if (clip == null)
            return;

        source.clip = clip;
        source.volume = defaultVolume;
        source.loop = loopTrack;

        if (trackNameText != null)
            trackNameText.text = title;

        pending = StartCoroutine(StartTrack(clip));
    }

    private IEnumerator StartTrack(AudioClip clip)
    {
        if (clip.loadState == AudioDataLoadState.Unloaded)
            clip.LoadAudioData();

        while (clip.loadState == AudioDataLoadState.Loading)
            yield return null;

        if (clip.loadState == AudioDataLoadState.Loaded)
        {
            source.Play();
        }
        else
        {
            Debug.LogWarning(
                "Unable to load audio: " + clip.name,
                this
            );
        }

        pending = null;
    }

    public void StopMusic()
    {
        if (pending != null)
        {
            StopCoroutine(pending);
            pending = null;
        }

        if (source != null)
        {
            source.Stop();
            source.clip = null;
        }

        paused = false;

        if (trackNameText != null)
            trackNameText.text = "";

        Refresh();
    }

    private void OnDisable()
    {
        if (source != null)
            StopMusic();
    }

    private void Previous()
    {
        if (songSelectionController != null)
            songSelectionController.StepSong(-1);
    }

    private void Next()
    {
        if (songSelectionController != null)
            songSelectionController.StepSong(1);
    }

    public void TogglePlayback()
    {
        if (source.clip == null)
            return;

        if (source.clip.loadState != AudioDataLoadState.Loaded)
            return;

        if (source.isPlaying)
        {
            source.Pause();
            paused = true;
        }
        else
        {
            if (paused)
                source.UnPause();
            else
                source.Play();

            paused = false;
        }

        Refresh();
    }

    public void Seek(float value)
    {
        if (source.clip == null)
            return;

        if (source.clip.loadState != AudioDataLoadState.Loaded)
            return;

        source.time = Mathf.Clamp(
            value * source.clip.length,
            0f,
            Mathf.Max(0f, source.clip.length - 0.01f)
        );
    }

    private void Refresh()
    {
        if (source == null)
            return;

        bool selected = source.clip != null;

        bool ready =
            selected &&
            source.clip.loadState == AudioDataLoadState.Loaded;

        if (previousButton != null)
            previousButton.interactable = selected;

        if (nextButton != null)
            nextButton.interactable = selected;

        if (playPauseButton != null)
            playPauseButton.interactable = ready;

        if (progressSlider != null)
        {
            progressSlider.interactable = ready;

            float progress =
                ready && source.clip.length > 0f
                    ? source.time / source.clip.length
                    : 0f;

            progressSlider.SetValueWithoutNotify(progress);
        }

        if (playIcon != null)
            playIcon.SetActive(!source.isPlaying);

        if (pauseIcon != null)
            pauseIcon.SetActive(source.isPlaying);

        if (currentTimeText != null)
        {
            currentTimeText.text = FormatTime(
                ready ? source.time : 0f
            );
        }

        if (totalTimeText != null)
        {
            totalTimeText.text = FormatTime(
                selected ? source.clip.length : 0f
            );
        }
    }

    private static string FormatTime(float time)
    {
        int seconds = Mathf.FloorToInt(time);

        return $"{seconds / 60}:{seconds % 60:00}";
    }

#if UNITY_EDITOR

    [ContextMenu("Generate Music Player UI")]
    public void GenerateUI()
    {
        if (Application.isPlaying)
            return;

        if (transform.Find("GeneratedMusicPlayer") != null)
        {
            Debug.LogWarning(
                "Music player UI already exists. " +
                "Edit it directly or delete GeneratedMusicPlayer " +
                "before generating a new version.",
                this
            );

            return;
        }

        Undo.RecordObject(
            this,
            "Generate Music Player UI"
        );

        // Main transparent container.
        RectTransform root = CreateRect(
            "GeneratedMusicPlayer",
            transform,
            Vector2.zero,
            new Vector2(playerWidth, playerHeight)
        );

        root.anchorMin = new Vector2(0.5f, 0f);
        root.anchorMax = new Vector2(0.5f, 0f);

        root.anchoredPosition = new Vector2(
            0f,
            playerHeight / 2f + 15f
        );

        // Centered song name above the timeline.
        trackNameText = CreateLabel(
            "SongName",
            root,
            "",
            new Vector2(0f, verticalSpacing),
            new Vector2(playerWidth, 30f),
            songNameFontSize,
            TextAlignmentOptions.Center
        );

        // Progress slider.
        RectTransform bar = CreateRect(
            "ProgressSlider",
            root,
            Vector2.zero,
            new Vector2(
                playerWidth,
                Mathf.Max(24f, handleHeight)
            )
        );

        Image hitArea = bar.gameObject.AddComponent<Image>();
        hitArea.color = Color.clear;

        RectTransform background = CreateRect(
            "Background",
            bar,
            Vector2.zero,
            new Vector2(playerWidth, progressBarHeight)
        );

        CreateImage(
            background,
            sliderBackgroundColor
        );

        RectTransform fillArea = CreateRect(
            "FillArea",
            bar,
            Vector2.zero,
            new Vector2(playerWidth, progressBarHeight)
        );

        RectTransform fill = CreateRect(
            "Fill",
            fillArea,
            Vector2.zero,
            Vector2.zero
        );

        fill.anchorMin = Vector2.zero;
        fill.anchorMax = Vector2.one;

        fill.offsetMin = Vector2.zero;
        fill.offsetMax = Vector2.zero;

        CreateImage(fill, accentColor);

        // Rectangular slider handle.
        RectTransform handleArea = CreateRect(
            "HandleArea",
            bar,
            Vector2.zero,
            new Vector2(
                playerWidth - handleWidth,
                handleHeight
            )
        );

        RectTransform handle = CreateRect(
            "Handle",
            handleArea,
            Vector2.zero,
            new Vector2(handleWidth, handleHeight)
        );

        Image handleImage = CreateImage(
            handle,
            iconColor
        );

        handleImage.raycastTarget = true;

        progressSlider =
            bar.gameObject.AddComponent<Slider>();

        progressSlider.fillRect = fill;
        progressSlider.handleRect = handle;
        progressSlider.targetGraphic = handleImage;

        progressSlider.direction =
            Slider.Direction.LeftToRight;

        progressSlider.minValue = 0f;
        progressSlider.maxValue = 1f;
        progressSlider.value = 0f;
        progressSlider.interactable = false;

        // Current playback time on the left.
        currentTimeText = CreateLabel(
            "CurrentTime",
            root,
            "0:00",
            new Vector2(
                -playerWidth / 2f + 50f,
                -20f
            ),
            new Vector2(100f, 20f),
            timeFontSize,
            TextAlignmentOptions.Left
        );

        // Total track duration on the right.
        totalTimeText = CreateLabel(
            "TotalTime",
            root,
            "0:00",
            new Vector2(
                playerWidth / 2f - 50f,
                -20f
            ),
            new Vector2(100f, 20f),
            timeFontSize,
            TextAlignmentOptions.Right
        );

        // Centered playback controls below the timeline.
        RectTransform controls = CreateRect(
            "PlaybackControls",
            root,
            new Vector2(0f, -verticalSpacing),
            new Vector2(
                buttonSize * 3f + buttonSpacing * 2f,
                buttonSize
            )
        );

        previousButton = CreateButton(
            "PreviousButton",
            controls,
            -buttonSize - buttonSpacing,
            out RectTransform previousRect
        );

        playPauseButton = CreateButton(
            "PlayPauseButton",
            controls,
            0f,
            out RectTransform playRect
        );

        nextButton = CreateButton(
            "NextButton",
            controls,
            buttonSize + buttonSpacing,
            out RectTransform nextRect
        );

        // Previous icon.
        RectTransform previousIcon = CreateRect(
            "PreviousIcon",
            previousRect,
            Vector2.zero,
            new Vector2(buttonSize, buttonSize)
        );

        CreateTriangle(previousIcon, true, -1);

        CreateBlock(
            previousIcon,
            -0.36f,
            0f,
            0.12f,
            0.72f
        );

        // Next icon.
        RectTransform nextIcon = CreateRect(
            "NextIcon",
            nextRect,
            Vector2.zero,
            new Vector2(buttonSize, buttonSize)
        );

        CreateTriangle(nextIcon, false, 1);

        CreateBlock(
            nextIcon,
            0.36f,
            0f,
            0.12f,
            0.72f
        );

        // Play icon.
        RectTransform play = CreateRect(
            "PlayIcon",
            playRect,
            Vector2.zero,
            new Vector2(buttonSize, buttonSize)
        );

        CreateTriangle(play, false, 0);

        playIcon = play.gameObject;

        // Pause icon.
        RectTransform pause = CreateRect(
            "PauseIcon",
            playRect,
            Vector2.zero,
            new Vector2(buttonSize, buttonSize)
        );

        CreateBlock(
            pause,
            -0.18f,
            0f,
            0.22f,
            0.72f
        );

        CreateBlock(
            pause,
            0.18f,
            0f,
            0.22f,
            0.72f
        );

        pauseIcon = pause.gameObject;
        pauseIcon.SetActive(false);

        // Save generated references in the scene.
        EditorUtility.SetDirty(this);

        EditorSceneManager.MarkSceneDirty(
            gameObject.scene
        );

        Debug.Log(
            "Music player UI generated successfully.",
            this
        );
    }

    private RectTransform CreateRect(
        string objectName,
        Transform parent,
        Vector2 position,
        Vector2 size)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform)
        );

        Undo.RegisterCreatedObjectUndo(
            obj,
            "Create Music Player UI"
        );

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.SetParent(parent, false);

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);

        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        return rect;
    }

    private Image CreateImage(
        RectTransform rect,
        Color color)
    {
        Image image =
            rect.gameObject.AddComponent<Image>();

        image.color = color;
        image.raycastTarget = false;

        return image;
    }

    private TMP_Text CreateLabel(
        string objectName,
        Transform parent,
        string value,
        Vector2 position,
        Vector2 size,
        float fontSize,
        TextAlignmentOptions alignment)
    {
        RectTransform rect = CreateRect(
            objectName,
            parent,
            position,
            size
        );

        TextMeshProUGUI text =
            rect.gameObject.AddComponent<TextMeshProUGUI>();

        if (font != null)
            text.font = font;

        text.text = value;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = iconColor;
        text.raycastTarget = false;

        return text;
    }

    private Button CreateButton(
        string objectName,
        Transform parent,
        float x,
        out RectTransform rect)
    {
        rect = CreateRect(
            objectName,
            parent,
            new Vector2(x, 0f),
            new Vector2(buttonSize, buttonSize)
        );

        Image image = CreateImage(
            rect,
            Color.clear
        );

        image.raycastTarget = true;

        Button button =
            rect.gameObject.AddComponent<Button>();

        button.targetGraphic = image;

        button.transition =
            Selectable.Transition.None;

        button.interactable = false;

        return button;
    }

    private void CreateBlock(
        RectTransform parent,
        float x,
        float y,
        float width,
        float height)
    {
        RectTransform block = CreateRect(
            "Shape",
            parent,
            new Vector2(x, y) * buttonSize,
            new Vector2(width, height) * buttonSize
        );

        CreateImage(block, iconColor);
    }

    private void CreateTriangle(
        RectTransform parent,
        bool pointsLeft,
        int skip)
    {
        // Generate a persistent triangle without external sprites.
        const int steps = 24;

        float width = buttonSize *
            (skip == 0 ? 0.66f : 0.55f);

        float height = buttonSize * 0.72f;

        float center = skip == 0
            ? 0f
            : -skip * buttonSize * 0.08f;

        for (int i = 0; i < steps; i++)
        {
            float t = (i + 0.5f) / steps;

            float x = center +
                (t - 0.5f) *
                width *
                (pointsLeft ? -1f : 1f);

            RectTransform strip = CreateRect(
                "TriangleStrip",
                parent,
                new Vector2(x, 0f),
                new Vector2(
                    width / steps + 0.03f,
                    height * (1f - t)
                )
            );

            CreateImage(strip, iconColor);
        }
    }

#endif
}
