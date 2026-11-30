
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DifficultyBadgeUI : MonoBehaviour
{
    [Header("Difficulty")]
    [Range(0f, 10f)]
    public float difficulty = 3.2f;

    [Header("UI References")]
    public Image difficultyIcon;
    public TMP_Text difficultyNumber;

    [Header("Difficulty Colors")]
    public Color easyColor = new Color32(101, 232, 132, 255);
    public Color normalColor = new Color32(66, 199, 255, 255);
    public Color hardColor = new Color32(255, 172, 77, 255);
    public Color expertColor = new Color32(255, 82, 104, 255);

    [Header("Number Glow")]
    [Range(0f, 1f)]
    public float glowStrength = 0.75f;

    private Material glowMaterial;

    private void Awake()
    {
        if (difficultyNumber != null &&
            difficultyNumber.fontSharedMaterial != null)
        {
            // Each badge gets its own material instance.
            glowMaterial = new Material(
                difficultyNumber.fontSharedMaterial
            );

            glowMaterial.EnableKeyword("GLOW_ON");
            difficultyNumber.fontSharedMaterial = glowMaterial;
        }

        Refresh();
    }

    public void SetDifficulty(float value)
    {
        difficulty = Mathf.Clamp(value, 0f, 10f);
        Refresh();
    }

    public void Refresh()
    {
        Color color = GetDifficultyColor();

        if (difficultyIcon != null)
            difficultyIcon.color = color;

        if (difficultyNumber != null)
        {
            difficultyNumber.text =
                difficulty.ToString(
                    "0.0",
                    CultureInfo.InvariantCulture
                );

            // Bright number with a hint of tier color.
            difficultyNumber.color =
                Color.Lerp(Color.white, color, 0.4f);
        }

        if (glowMaterial != null &&
            glowMaterial.HasProperty("_GlowColor"))
        {
            glowMaterial.SetColor(
                "_GlowColor",
                new Color(
                    color.r,
                    color.g,
                    color.b,
                    glowStrength
                )
            );

            glowMaterial.SetFloat("_GlowOuter", 0.25f);
            glowMaterial.SetFloat("_GlowPower", 0.65f);

            difficultyNumber.UpdateMeshPadding();
            difficultyNumber.ForceMeshUpdate();
        }
    }

    private Color GetDifficultyColor()
    {
        if (difficulty < 3f) return easyColor;
        if (difficulty < 5f) return normalColor;
        if (difficulty < 8f) return hardColor;

        return expertColor;
    }

    private void OnDestroy()
    {
        if (glowMaterial != null)
            Destroy(glowMaterial);
    }
}
