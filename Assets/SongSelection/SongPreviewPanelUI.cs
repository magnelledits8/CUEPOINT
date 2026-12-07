using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Only controls the cover preview on the right of SongSelection.
// Does not modify SongItemUI, SongSelectionController, or the music system.
[DisallowMultipleComponent]
public class SongPreviewPanelUI : MonoBehaviour
{
    [Header("Existing PreviewPanel UI")]
    public Image previewMaskImage;
    public Image selectedCoverImage;
    public Image previewBorderImage;

    [Header("Shape (top-left and bottom-right cut corners)")]
    [Range(0.01f, 0.20f)] public float cornerCut = 0.065f;
    [Range(0f, 16f)] public float insetPixels = 5f;

    private CanvasGroup panelGroup;
    private Sprite runtimeMaskSprite;
    private Texture2D runtimeMaskTexture;
    private readonly List<Button> wiredButtons = new List<Button>();
    private readonly List<UnityAction> wiredActions = new List<UnityAction>();

    private void Awake()
    {
        panelGroup = GetComponent<CanvasGroup>();
        if (panelGroup == null)
            panelGroup = gameObject.AddComponent<CanvasGroup>();

        // The entire preview (including its border) stays hidden until a click.
        panelGroup.alpha = 0f;
        panelGroup.interactable = false;
        panelGroup.blocksRaycasts = false;

        ConfigureMask();

        if (selectedCoverImage != null)
        {
            selectedCoverImage.sprite = null;
            selectedCoverImage.raycastTarget = false;
            selectedCoverImage.maskable = true;
            selectedCoverImage.preserveAspect = false;
            selectedCoverImage.enabled = false;
        }

        if (previewBorderImage != null)
            previewBorderImage.raycastTarget = false;
    }

    private void Start()
    {
        // Use the ALREADY EXISTING Song01/Song02/etc. Buttons.
        // Nothing needs to be added to individual song cards.
        SongSelectionController controller = GetComponentInParent<SongSelectionController>();
        if (controller == null)
        {
            Debug.LogWarning("SongPreviewPanelUI: SongSelectionController was not found on a parent.", this);
            return;
        }

        foreach (SongItemUI song in controller.GetComponentsInChildren<SongItemUI>(true))
        {
            Button songButton = song.GetComponent<Button>();
            Transform imageTransform = song.transform.Find("ImageSong");
            Image thumbnail = imageTransform != null ? imageTransform.GetComponent<Image>() : null;
            if (songButton == null || thumbnail == null)
                continue;

            Image capturedThumbnail = thumbnail;
            UnityAction action = () => ShowSong(capturedThumbnail.sprite);
            songButton.onClick.AddListener(action);
            wiredButtons.Add(songButton);
            wiredActions.Add(action);
        }
    }

    public void ShowSong(Sprite sprite)
    {
        if (sprite == null || selectedCoverImage == null)
            return;

        selectedCoverImage.sprite = sprite;
        selectedCoverImage.color = Color.white;
        selectedCoverImage.enabled = true;
        CropCoverToFill(sprite);
        panelGroup.alpha = 1f;
    }

    private void CropCoverToFill(Sprite sprite)
    {
        if (previewMaskImage == null) return;
        RectTransform maskRect = previewMaskImage.rectTransform;
        RectTransform coverRect = selectedCoverImage.rectTransform;
        Rect area = maskRect.rect;
        if (area.width <= 0f || area.height <= 0f) return;

        float imageRatio = sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
        float areaRatio = area.width / area.height;
        float width, height;

        if (imageRatio > areaRatio)
        {
            height = area.height;
            width = height * imageRatio;
        }
        else
        {
            width = area.width;
            height = width / imageRatio;
        }

        coverRect.anchorMin = coverRect.anchorMax = new Vector2(0.5f, 0.5f);
        coverRect.pivot = new Vector2(0.5f, 0.5f);
        coverRect.anchoredPosition = Vector2.zero;
        coverRect.localScale = Vector3.one;
        coverRect.sizeDelta = new Vector2(width, height);
    }

    private void ConfigureMask()
    {
        if (previewMaskImage == null) return;

        // SpriteMask applies to SpriteRenderers, not to Unity UI Images.
        SpriteMask oldSpriteMask = previewMaskImage.GetComponent<SpriteMask>();
        if (oldSpriteMask != null)
            oldSpriteMask.enabled = false;

        runtimeMaskTexture = MakeCornerMask(512);
        runtimeMaskSprite = Sprite.Create(
            runtimeMaskTexture,
            new Rect(0, 0, runtimeMaskTexture.width, runtimeMaskTexture.height),
            new Vector2(0.5f, 0.5f), 100f);

        previewMaskImage.sprite = runtimeMaskSprite;
        previewMaskImage.color = Color.white;
        previewMaskImage.type = Image.Type.Simple;
        previewMaskImage.preserveAspect = false;
        previewMaskImage.raycastTarget = false;
        previewMaskImage.maskable = true;

        Mask mask = previewMaskImage.GetComponent<Mask>();
        if (mask == null)
            mask = previewMaskImage.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = false;
    }

    private Texture2D MakeCornerMask(int resolution)
    {
        Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        tex.name = "CUEPOINT_Preview_Clipped_Corners_Runtime";
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color32[] pixels = new Color32[resolution * resolution];

        float w = previewMaskImage.rectTransform.rect.width;
        float h = previewMaskImage.rectTransform.rect.height;
        float xMargin = Mathf.Clamp01(insetPixels / Mathf.Max(1f, w));
        float yMargin = Mathf.Clamp01(insetPixels / Mathf.Max(1f, h));
        float cutX = cornerCut;
        float cutY = cornerCut;

        for (int y = 0; y < resolution; ++y)
        {
            float v = (y + 0.5f) / resolution;
            for (int x = 0; x < resolution; ++x)
            {
                float u = (x + 0.5f) / resolution;
                bool inside = u >= xMargin && u <= 1f - xMargin &&
                              v >= yMargin && v <= 1f - yMargin;

                // Upper-left bevel.
                if (inside && u < xMargin + cutX && v > 1f - yMargin - cutY)
                {
                    float edge = 1f - yMargin - cutY +
                                 (u - xMargin) * cutY / Mathf.Max(0.001f, cutX);
                    if (v > edge) inside = false;
                }
                // Lower-right bevel.
                if (inside && u > 1f - xMargin - cutX && v < yMargin + cutY)
                {
                    float edge = yMargin +
                                 (u - (1f - xMargin - cutX)) * cutY / Mathf.Max(0.001f, cutX);
                    if (v < edge) inside = false;
                }
                pixels[y * resolution + x] = inside
                    ? new Color32(255, 255, 255, 255)
                    : new Color32(0, 0, 0, 0);
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply(false, false);
        return tex;
    }

    private void OnDestroy()
    {
        for (int i = 0; i < wiredButtons.Count; ++i)
            if (wiredButtons[i] != null)
                wiredButtons[i].onClick.RemoveListener(wiredActions[i]);

        if (runtimeMaskSprite != null) Destroy(runtimeMaskSprite);
        if (runtimeMaskTexture != null) Destroy(runtimeMaskTexture);
    }
}
