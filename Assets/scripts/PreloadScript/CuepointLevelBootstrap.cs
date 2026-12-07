using UnityEngine;

public class CuepointLevelBootstrap : MonoBehaviour
{
    public GameObject gameplayRoot;

    public bool startImmediatelyInEditor = true;

    public bool HasStarted { get; private set; }

    private void Awake()
    {
        if (gameplayRoot != null)
        {
            gameplayRoot.SetActive(false);
        }
    }

    private void Start()
    {
#if UNITY_EDITOR
        if (startImmediatelyInEditor &&
            CuepointBackgroundPreloader.Instance == null)
        {
            BeginGameplay();
        }
#endif
    }

    public void BeginGameplay()
    {
        if (HasStarted)
            return;

        if (gameplayRoot == null)
        {
            Debug.LogError("Gameplay Root is missing.");
            return;
        }

        HasStarted = true;

        gameplayRoot.SetActive(true);
    }
}