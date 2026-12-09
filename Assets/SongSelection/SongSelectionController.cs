
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SongSelectionController : MonoBehaviour
{
    [Header("Play Track Button")]
    public Button playTrackButton;
    public ButtonHoverSwap playTrackHover;

    [Header("Level Loading")]
    public CuepointLevelLoader levelLoader;

    [Header("Music Player")]
    public SongMusicPlayer musicPlayer;

    private SongItemUI selectedSong;
    private SongItemUI[] songs;

    private void Awake()
    {
        // Find all songs inside SongSelectionMenu.
        songs = GetComponentsInChildren<SongItemUI>(true);

        foreach (SongItemUI song in songs)
        {
            song.SetSelected(false);
        }

        if (musicPlayer != null)
        {
            musicPlayer.songSelectionController = this;
        }

        if (playTrackButton != null)
        {
            playTrackButton.onClick.AddListener(
                PlaySelectedSong
            );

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

        if (levelLoader != null && levelLoader.IsLoading)
            return;

        // Deselect the previously selected song.
        if (selectedSong != null)
            selectedSong.SetSelected(false);

        // Select the new song.
        selectedSong = song;
        selectedSong.SetSelected(true);

        if (playTrackHover != null)
            playTrackHover.SelectSong();

        if (playTrackButton != null)
            playTrackButton.interactable = true;

        // Stop music from the intro and main menu.
        IntroVideoCarryover.StopIntroAudio();
        MenuMusicController.StopMenuMusic();

        // Play the selected song using its displayed title.
        if (musicPlayer != null)
        {
            musicPlayer.PlaySong(
                song.gameplayMusicClip,
                ReadSongName(song)
            );
        }
    }

    private string ReadSongName(SongItemUI song)
    {
        Transform[] children =
            song.GetComponentsInChildren<Transform>(true);

        foreach (Transform child in children)
        {
            string objectName =
                child.name.Replace(" ", "");

            if (!string.Equals(
                objectName,
                "SongName",
                StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            // Support TextMeshPro.
            TMP_Text tmp = child.GetComponent<TMP_Text>();

            if (tmp != null)
                return tmp.text;

            // Support standard Unity Text.
            Text text = child.GetComponent<Text>();

            if (text != null)
                return text.text;

            // Also support nested text components.
            tmp = child.GetComponentInChildren<TMP_Text>(true);

            if (tmp != null)
                return tmp.text;

            text = child.GetComponentInChildren<Text>(true);

            if (text != null)
                return text.text;
        }

        Debug.LogWarning(
            "Song Name text not found on " + song.name,
            song
        );

        return "";
    }

    public void StepSong(int direction)
    {
        if (selectedSong == null)
            return;

        if (levelLoader != null && levelLoader.IsLoading)
            return;

        // Refresh the list in case new songs were added.
        songs = GetComponentsInChildren<SongItemUI>(true);

        int currentIndex =
            Array.IndexOf(songs, selectedSong);

        if (currentIndex < 0)
            return;

        // Find the next available song.
        for (int i = 1; i <= songs.Length; i++)
        {
            int newIndex =
                (currentIndex +
                direction * i +
                songs.Length * 2) % songs.Length;

            SongItemUI candidate = songs[newIndex];

            if (!candidate.gameObject.activeInHierarchy)
                continue;

            if (candidate.gameplayMusicClip == null)
                continue;

            Button songButton =
                candidate.GetComponent<Button>();

            if (songButton != null &&
                songButton.isActiveAndEnabled &&
                songButton.interactable)
            {
                // Use the existing song button so the cover
                // preview and selection update together.
                songButton.onClick.Invoke();

                return;
            }
        }
    }

    public void PlaySelectedSong()
    {
        if (selectedSong == null)
            return;

        if (levelLoader == null)
            return;

        if (levelLoader.IsLoading)
            return;

        string sceneName = selectedSong.sceneName;

        if (string.IsNullOrWhiteSpace(sceneName) ||
            !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "Scene missing from Build Profiles: " +
                sceneName
            );

            return;
        }

        // Stop the music player before entering gameplay.
        if (musicPlayer != null)
            musicPlayer.StopMusic();

        levelLoader.LoadLevel(sceneName);
    }
}
