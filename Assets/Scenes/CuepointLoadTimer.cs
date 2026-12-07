
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CuepointLoadTimer : MonoBehaviour
{
    [Header("Song Selection")]
    public Button playTrackButton;

    [Header("Display")]
    public bool showOnScreen = true;

    [Header("Level")]
    public string levelSceneName = "Level1";

    private double startTime;
    private bool measuring;
    private bool levelLoaded;
    private bool audioReady;
    private bool countdownScheduled;
    private bool countdownStarted;
    private bool introStarted;
    private bool musicStarted;
    private bool gameplayStarted;

    private MatchStartSequence sequence;
    private DelayedMusicStart music;
    private TargetCueManager targetManager;
    private PlayerRunController player;

    private readonly List<string> results = new List<string>();

    private string displayText = "";
    private GUIStyle textStyle;

    private void Awake()
    {
        if (playTrackButton != null)
        {
            playTrackButton.onClick.AddListener(StartMeasurement);
        }
        else
        {
            Debug.LogError(
                "CuepointLoadTimer: Assign the PlayTrack button."
            );
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (playTrackButton != null)
        {
            playTrackButton.onClick.RemoveListener(StartMeasurement);
        }
    }

    private void StartMeasurement()
    {
        if (measuring)
            return;

        startTime = Time.realtimeSinceStartupAsDouble;
        measuring = true;

        results.Clear();

        Record("PlayTrack clicked");

        // Keep this object alive when Level1 loads.
        DontDestroyOnLoad(gameObject);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!measuring || levelLoaded)
            return;

        if (scene.name != levelSceneName)
            return;

        levelLoaded = true;

        Record("Level scene loaded: " + scene.name);

        sequence = FindFirstObjectByType<MatchStartSequence>();
        music = FindFirstObjectByType<DelayedMusicStart>();
        targetManager = FindFirstObjectByType<TargetCueManager>();
        player = FindFirstObjectByType<PlayerRunController>();
    }

    private void Update()
    {
        if (!measuring || !levelLoaded)
            return;

        // Detect when both audio clips are loaded.
        if (!audioReady && sequence != null && music != null)
        {
            AudioClip gameplayClip = null;
            AudioClip countdownClip = null;

            if (music.MusicSource != null)
                gameplayClip = music.MusicSource.clip;

            if (sequence.countdownAudio != null)
                countdownClip = sequence.countdownAudio.clip;

            if (gameplayClip != null &&
                gameplayClip.loadState == AudioDataLoadState.Loaded &&
                (countdownClip == null ||
                 countdownClip.loadState == AudioDataLoadState.Loaded))
            {
                audioReady = true;
                Record("Gameplay and countdown audio ready");
            }
        }

        // Detect when the countdown is scheduled.
        if (!countdownScheduled &&
            sequence != null &&
            sequence.IsCountdownScheduled)
        {
            countdownScheduled = true;
            Record("Countdown scheduled");
        }

        // Detect when the countdown starts.
        if (!countdownStarted &&
            countdownScheduled &&
            sequence != null &&
            AudioSettings.dspTime >= sequence.CountdownDspStartTime)
        {
            countdownStarted = true;
            Record("Countdown started");
        }

        // Detect when the player intro animation begins.
        if (!introStarted &&
            player != null &&
            player.isInStartSequence)
        {
            introStarted = true;
            Record("Player intro animation started");
        }

        // Detect when the music and target timeline begins.
        if (!musicStarted &&
            targetManager != null &&
            targetManager.TimelineRunning &&
            AudioSettings.dspTime >= targetManager.MusicStartDspTime)
        {
            musicStarted = true;
            Record("Music and target timeline started");
        }

        // Detect when normal gameplay movement begins.
        if (!gameplayStarted &&
            player != null &&
            player.hasStartedRunning)
        {
            gameplayStarted = true;
            Record("Player gameplay movement started");
        }
    }

    private void Record(string message)
    {
        double elapsed =
            Time.realtimeSinceStartupAsDouble - startTime;

        string result =
            elapsed.ToString("F2") + "s - " + message;

        results.Add(result);

        Debug.Log("[CUEPOINT LOAD TIMER] " + result);

        StringBuilder builder = new StringBuilder();

        builder.AppendLine("CUEPOINT - LOAD TIMER");
        builder.AppendLine();

        foreach (string line in results)
        {
            builder.AppendLine(line);
        }

        displayText = builder.ToString();
    }

    private void OnGUI()
    {
        if (!measuring || !showOnScreen)
            return;

        if (textStyle == null)
        {
            textStyle = new GUIStyle(GUI.skin.label);
            textStyle.fontSize = 15;
            textStyle.normal.textColor = Color.white;
            textStyle.wordWrap = true;
        }

        float width = Mathf.Min(620f, Screen.width - 24f);
        float height = 60f + results.Count * 24f;

        Rect background = new Rect(
            12f,
            12f,
            width,
            height
        );

        int previousDepth = GUI.depth;
        Color previousColor = GUI.color;

        GUI.depth = -1000;

        GUI.color = new Color(0f, 0f, 0f, 0.85f);
        GUI.DrawTexture(background, Texture2D.whiteTexture);

        GUI.color = Color.white;

        GUI.Label(
            new Rect(
                background.x + 12f,
                background.y + 8f,
                background.width - 24f,
                background.height - 16f
            ),
            displayText,
            textStyle
        );

        GUI.color = previousColor;
        GUI.depth = previousDepth;
    }
}
