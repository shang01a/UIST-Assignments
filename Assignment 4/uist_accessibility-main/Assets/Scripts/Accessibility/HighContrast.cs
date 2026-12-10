using UnityEngine;
using UnityEngine.UI;

public class HighContrastUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Graphic background;
    [SerializeField] private Graphic[] textElements;
    [SerializeField] private Selectable[] interactiveElements;
    [SerializeField] private Image[] imageElements;

    [Header("High Contrast Colors")]
    [SerializeField]
    private Color backgroundColor =
        new Color32(18, 18, 18, 255);

    [SerializeField]
    private Color textColor =
        Color.white;

    [SerializeField]
    private Color controlColor =
        new Color32(48, 48, 48, 255);

    [SerializeField]
    private Color inputFieldColor =
        new Color32(36, 36, 36, 255);

    private Color originalBackgroundColor;
    private Color[] originalTextColors;
    private ColorBlock[] originalControlColors;
    private Color[] originalImageColors;

    private void Awake()
    {
        // Store the original background color
        if (background != null)
            originalBackgroundColor = background.color;

        // Store the original text colors
        originalTextColors = new Color[textElements.Length];

        for (int i = 0; i < textElements.Length; i++)
        {
            if (textElements[i] != null)
                originalTextColors[i] = textElements[i].color;
        }

        // Store the original interactive element colors
        originalControlColors =
            new ColorBlock[interactiveElements.Length];

        for (int i = 0; i < interactiveElements.Length; i++)
        {
            if (interactiveElements[i] != null)
            {
                originalControlColors[i] =
                    interactiveElements[i].colors;
            }
        }

        // Store the original image colors
        originalImageColors = new Color[imageElements.Length];

        for (int i = 0; i < imageElements.Length; i++)
        {
            if (imageElements[i] != null)
                originalImageColors[i] = imageElements[i].color;
        }
    }

    private void OnEnable()
    {
        // Listen for changes to the accessibility setting
        AccessibilitySettings.VisualAssistanceChanged +=
            ApplySettings;

        // Apply the saved accessibility preference
        ApplySettings(
            AccessibilitySettings.VisualAssistanceEnabled
        );
    }

    private void OnDisable()
    {
        AccessibilitySettings.VisualAssistanceChanged -=
            ApplySettings;
    }

    private void ApplySettings(bool enabled)
    {
        // Update the background
        if (background != null)
        {
            background.color = enabled
                ? backgroundColor
                : originalBackgroundColor;
        }

        // Update text colors
        for (int i = 0; i < textElements.Length; i++)
        {
            if (textElements[i] != null)
            {
                textElements[i].color = enabled
                    ? textColor
                    : originalTextColors[i];
            }
        }

        // Update buttons and input fields
        for (int i = 0; i < interactiveElements.Length; i++)
        {
            Selectable element = interactiveElements[i];

            if (element == null)
                continue;

            if (enabled)
            {
                ColorBlock colors = originalControlColors[i];

                colors.normalColor =
                    element is InputField
                    ? inputFieldColor
                    : controlColor;

                colors.highlightedColor =
                    new Color32(65, 65, 65, 255);

                colors.selectedColor =
                    new Color32(85, 85, 85, 255);

                colors.pressedColor =
                    new Color32(28, 28, 28, 255);

                colors.disabledColor =
                    new Color32(45, 45, 45, 255);

                colors.colorMultiplier = 1f;

                element.colors = colors;
            }
            else
            {
                element.colors = originalControlColors[i];
            }
        }

        // Update additional UI backgrounds
        for (int i = 0; i < imageElements.Length; i++)
        {
            if (imageElements[i] != null)
            {
                imageElements[i].color = enabled
                    ? controlColor
                    : originalImageColors[i];
            }
        }
    }
}
