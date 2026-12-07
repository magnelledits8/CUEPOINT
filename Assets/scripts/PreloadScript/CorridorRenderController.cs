
using System.Collections.Generic;
using UnityEngine;

public class CorridorRenderController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform[] corridorRoots;

    [Header("Render Settings")]
    [Min(0f)]
    public float renderDistanceAhead = 100f;

    [Min(0f)]
    public float renderDistanceBehind = 25f;

    [Min(0.01f)]
    public float updateInterval = 0.15f;

    private readonly List<Renderer> corridorRenderers =
        new List<Renderer>();

    private readonly Dictionary<Renderer, bool> originalStates =
        new Dictionary<Renderer, bool>();

    private float nextUpdateTime;

    private void OnEnable()
    {
        RefreshRenderers();
        UpdateRendering();
    }

    private void Update()
    {
        if (player == null)
            return;

        if (Time.unscaledTime < nextUpdateTime)
            return;

        nextUpdateTime =
            Time.unscaledTime + updateInterval;

        UpdateRendering();
    }

    // Collect renderers from all assigned corridor roots.
    public void RefreshRenderers()
    {
        RestoreRendering();

        corridorRenderers.Clear();
        originalStates.Clear();

        if (corridorRoots == null)
            return;

        HashSet<Renderer> uniqueRenderers =
            new HashSet<Renderer>();

        foreach (Transform root in corridorRoots)
        {
            if (root == null)
                continue;

            Renderer[] renderers =
                root.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer corridorRenderer in renderers)
            {
                if (corridorRenderer == null)
                    continue;

                if (!uniqueRenderers.Add(corridorRenderer))
                    continue;

                corridorRenderers.Add(corridorRenderer);

                originalStates.Add(
                    corridorRenderer,
                    corridorRenderer.forceRenderingOff
                );
            }
        }

        nextUpdateTime = 0f;
    }

    // Only render corridor sections within the selected distance.
    private void UpdateRendering()
    {
        if (player == null)
            return;

        float playerZ = player.position.z;

        float minimumZ =
            playerZ - renderDistanceBehind;

        float maximumZ =
            playerZ + renderDistanceAhead;

        foreach (Renderer corridorRenderer in corridorRenderers)
        {
            if (corridorRenderer == null)
                continue;

            Bounds bounds = corridorRenderer.bounds;

            bool isWithinRange =
                bounds.max.z >= minimumZ &&
                bounds.min.z <= maximumZ;

            corridorRenderer.forceRenderingOff =
                originalStates[corridorRenderer] ||
                !isWithinRange;
        }
    }

    // Restore the original rendering states.
    private void RestoreRendering()
    {
        foreach (KeyValuePair<Renderer, bool> entry
                 in originalStates)
        {
            if (entry.Key != null)
            {
                entry.Key.forceRenderingOff = entry.Value;
            }
        }
    }

    private void OnDisable()
    {
        RestoreRendering();
    }

    private void OnDestroy()
    {
        RestoreRendering();
    }
}
