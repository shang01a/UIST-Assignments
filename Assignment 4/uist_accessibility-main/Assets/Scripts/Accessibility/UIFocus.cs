using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIFocus : MonoBehaviour
{
    [Header("Focus Appearance")]
    [SerializeField]
    private Color outlineColor =
        new Color32(255, 224, 94, 255);

    [SerializeField]
    private Vector2 outlineDistance =
        new Vector2(4f, 4f);

    private Selectable selectable;
    private GameObject focusBorder;
    private bool assistanceEnabled;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();

        // Check whether a target graphic is available
        if (selectable == null || selectable.targetGraphic == null)
        {
            Debug.LogWarning("Missing selectable or target graphic.");
            enabled = false;
            return;
        }

        // Create an independent focus border
        CreateFocusBorder();
    }

    private void OnEnable()
    {
        // Load the saved accessibility preference
        assistanceEnabled =
            AccessibilitySettings.VisualAssistanceEnabled;

        AccessibilitySettings.VisualAssistanceChanged +=
            ApplySettings;
    }

    private void OnDisable()
    {
        AccessibilitySettings.VisualAssistanceChanged -=
            ApplySettings;

        if (focusBorder != null)
            focusBorder.SetActive(false);
    }

    private void Update()
    {
        if (focusBorder == null)
            return;

        // Check whether this element is currently selected
        bool isSelected =
            EventSystem.current != null &&
            EventSystem.current.currentSelectedGameObject == gameObject;

        // Highlight the currently selected interactive element
        bool showBorder =
            assistanceEnabled &&
            isSelected &&
            selectable.IsInteractable();

        if (focusBorder.activeSelf != showBorder)
            focusBorder.SetActive(showBorder);
    }

    private void ApplySettings(bool enabled)
    {
        assistanceEnabled = enabled;

        if (!enabled && focusBorder != null)
            focusBorder.SetActive(false);
    }

    private void CreateFocusBorder()
    {
        // Create a separate object to avoid the button color tint
        focusBorder = new GameObject(
            "FocusBorder",
            typeof(RectTransform)
        );

        RectTransform borderRect =
            focusBorder.GetComponent<RectTransform>();

        borderRect.SetParent(
            selectable.targetGraphic.rectTransform, false
        );

        // Match the size of the target graphic
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.offsetMin = Vector2.zero;
        borderRect.offsetMax = Vector2.zero;

        float x = Mathf.Max(0f, outlineDistance.x);
        float y = Mathf.Max(0f, outlineDistance.y);

        // Create the four edges of the focus border
        CreateEdge(
            "Top",
            new Vector2(0, 1),
            new Vector2(1, 1),
            new Vector2(-x, 0),
            new Vector2(x, y)
        );

        CreateEdge(
            "Bottom",
            new Vector2(0, 0),
            new Vector2(1, 0),
            new Vector2(-x, -y),
            new Vector2(x, 0)
        );

        CreateEdge(
            "Left",
            new Vector2(0, 0),
            new Vector2(0, 1),
            new Vector2(-x, 0),
            Vector2.zero
        );

        CreateEdge(
            "Right",
            new Vector2(1, 0),
            new Vector2(1, 1),
            Vector2.zero,
            new Vector2(x, 0)
        );

        focusBorder.SetActive(false);
    }

    private void CreateEdge(
        string edgeName,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 offsetMin,
        Vector2 offsetMax)
    {
        GameObject edge = new GameObject(
            edgeName,
            typeof(RectTransform),
            typeof(Image)
        );

        RectTransform rect =
            edge.GetComponent<RectTransform>();

        rect.SetParent(focusBorder.transform, false);

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;

        Image image = edge.GetComponent<Image>();

        // Use the original outline color without color tint
        image.color = outlineColor;

        // Prevent the border from blocking UI interactions
        image.raycastTarget = false;
    }
}
