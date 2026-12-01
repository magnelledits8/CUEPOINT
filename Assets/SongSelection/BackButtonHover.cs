
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

[RequireComponent(typeof(Button))]
public class BackButtonHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Normal State")]
    public Image box1;
    public Image play1;

    [Header("Hover State")]
    public Image box2;
    public Image play2;

    [Header("Button Text")]
    public TMP_Text buttonText;

    [Header("Animation")]
    [Range(0.05f, 2f)]
    public float fadeDuration = 0.25f;

    private bool isHovering = false;

    private void Awake()
    {
        Button button = GetComponent<Button>();

        // BackButton is always active.
        button.interactable = true;
        button.transition = Selectable.Transition.None;

        // Normal background stays visible.
        SetAlpha(box1, 1f);
        SetAlpha(box2, 0f);

        // Normal icon visible immediately.
        SetAlpha(play1, 1f);
        SetAlpha(play2, 0f);

        // Text is always visible.
        if (buttonText != null)
        {
            Color color = buttonText.color;
            color.a = 1f;
            buttonText.color = color;
            buttonText.raycastTarget = false;
        }

        DisableRaycast(box1);
        DisableRaycast(box2);
        DisableRaycast(play1);
        DisableRaycast(play2);
    }

    private void Update()
    {
        float speed = Time.unscaledDeltaTime /
                      Mathf.Max(0.01f, fadeDuration);

        // Box1 always remains visible.
        Fade(box1, 1f, speed);

        // Box2 fades over Box1.
        Fade(box2, isHovering ? 1f : 0f, speed);

        // Smooth transition between arrow icons.
        Fade(play1, isHovering ? 0f : 1f, speed);
        Fade(play2, isHovering ? 1f : 0f, speed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
    }

    private void Fade(Image image, float target, float speed)
    {
        if (image == null)
            return;

        Color color = image.color;

        color.a = Mathf.MoveTowards(
            color.a,
            target,
            speed
        );

        image.color = color;
    }

    private void SetAlpha(Image image, float alpha)
    {
        if (image == null)
            return;

        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    private void DisableRaycast(Image image)
    {
        if (image != null)
            image.raycastTarget = false;
    }
}
