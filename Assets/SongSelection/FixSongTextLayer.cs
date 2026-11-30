
using UnityEngine;
using UnityEngine.UI;

public class FixSongTextLayer : MonoBehaviour
{
    [Header("Song Backgrounds")]
    public Image boxL1;
    public Image boxL2;

    [Header("Album Cover")]
    public Image imageSong;

    [Header("Legacy Sorting Settings (Unused)")]
    public int boxSortingOrder = 4900;
    public int coverSortingOrder = 4950;
    public int textSortingOrder = 5000;

    private void Awake()
    {
        // Configure the song images.
        ConfigureImage(boxL1);
        ConfigureImage(boxL2);
        ConfigureImage(imageSong);

        // Make UI images and text respect the Viewport mask.
        MaskableGraphic[] graphics =
            GetComponentsInChildren<MaskableGraphic>(true);

        foreach (MaskableGraphic graphic in graphics)
        {
            if (graphic == null)
                continue;

            graphic.maskable = true;

            // Keep the main Song01 Image clickable.
            // Decorative elements must not block clicks.
            if (graphic.gameObject != gameObject)
                graphic.raycastTarget = false;
        }
    }

    private void ConfigureImage(Image image)
    {
        if (image == null)
            return;

        image.maskable = true;
        image.raycastTarget = false;
    }
}
