
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SongSelectionController : MonoBehaviour
{
    [Header("Play Track Button")]
    public Button playTrackButton;
    public ButtonHoverSwap playTrackHover;

    private SongItemUI selectedSong;
    private SongItemUI[] songs;
    private bool isLoadingLevel;

    private void Awake()
    {
        // Find all songs inside SongSelectionMenu.
        songs = GetComponentsInChildren<SongItemUI>(true);

        foreach (SongItemUI song in songs)
        {
            song.SetSelected(false);
        }

        selectedSong = null;

        if (playTrackButton != null)
        {
            playTrackButton.onClick.AddListener(PlaySelectedSong);
            playTrackButton.interactable = false;
        }
    }

    private void Start()
    {
        if (playTrackHover != null)
            playTrackHover.ClearSelection();
    }

    private void OnDestroy()
    {
        if (playTrackButton != null)
        {
            playTrackButton.onClick.RemoveListener(
                PlaySelectedSong
            );
        }
    }

    public void SelectSong(SongItemUI song)
    {
        if (song == null)
            return;

        // Deselect the previous song.
        if (selectedSong != null)
            selectedSong.SetSelected(false);

        // Select the new song.
        selectedSong = song;
        selectedSong.SetSelected(true);

        // Show the PlayTrack icon and text.
        if (playTrackHover != null)
            playTrackHover.SelectSong();

        if (playTrackButton != null)
            playTrackButton.interactable = true;

        // Stop music from Intro 1 or Menu.
        IntroVideoCarryover.StopIntroAudio();
        MenuMusicController.StopMenuMusic();

        // Prepare the selected level's music in the background, if assigned.
        // This does NOT load or activate the gameplay scene.
        PreloadSelectedMusic(song);

        Debug.Log("Selected song: " + song.name);
    }

    private void PreloadSelectedMusic(SongItemUI song)
    {
        AudioClip clip = song.gameplayMusicClip;

        if (clip == null || clip.loadState != AudioDataLoadState.Unloaded)
            return;

        // LoadAudioData can block when Load In Background is disabled.
        // Never block the song-selection UI just to preload a clip.
        if (!clip.loadInBackground)
        {
            Debug.LogWarning(
                "SongSelectionController: Enable 'Load In Background' on " +
                clip.name + " before preloading this song."
            );
            return;
        }

        clip.LoadAudioData();
    }

    public void PlaySelectedSong()
    {
        if (selectedSong == null || isLoadingLevel)
            return;

        string sceneName = selectedSong.sceneName;

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogWarning("No scene assigned!");
            return;
        }

        StartCoroutine(LoadSelectedLevel(sceneName));
    }

    private IEnumerator LoadSelectedLevel(string sceneName)
    {
        isLoadingLevel = true;

        if (playTrackButton != null)
            playTrackButton.interactable = false;

        // Asynchronous loading reduces the chance of a frozen menu.
        // No additional loading screen or fade is introduced.
        AsyncOperation load = SceneManager.LoadSceneAsync(
            sceneName,
            LoadSceneMode.Single
        );

        if (load == null)
        {
            Debug.LogError("Could not load scene: " + sceneName);
            isLoadingLevel = false;

            if (playTrackButton != null)
                playTrackButton.interactable = true;

            yield break;
        }

        yield return load;
    }
}
