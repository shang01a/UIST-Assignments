using UnityEngine;

public class GhostVisual : MonoBehaviour
{
    [Header("Visual Indicators")]
    [SerializeField] private GameObject[] assistiveVisuals;
    [SerializeField] private GameObject[] outlineVisuals;

    [Header("Focus Detection")]
    [Range(0.01f, 0.5f)]
    [SerializeField] private float focusThreshold = 0.08f;

    private Camera mainCamera;
    private Collider ghostCollider;
    private bool assistanceEnabled;

    private void Awake()
    {
        ghostCollider = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        // Listen for changes to the accessibility setting
        AccessibilitySettings.VisualAssistanceChanged += ApplySettings;

        // Apply the saved accessibility preference
        ApplySettings(AccessibilitySettings.VisualAssistanceEnabled);
    }

    private void OnDisable()
    {
        AccessibilitySettings.VisualAssistanceChanged -= ApplySettings;
    }

    private void LateUpdate()
    {
        if (!assistanceEnabled)
            return;

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null)
        {
            SetVisuals(outlineVisuals, false);
            return;
        }

        // Get the center of the ghost
        Vector3 ghostCenter = ghostCollider != null
            ? ghostCollider.bounds.center
            : transform.position;

        // Convert the ghost position to viewport coordinates
        Vector3 viewportPosition =
            mainCamera.WorldToViewportPoint(ghostCenter);

        // Check whether the ghost is inside the camera view
        bool isVisible =
            viewportPosition.z > 0 &&
            viewportPosition.x >= 0 &&
            viewportPosition.x <= 1 &&
            viewportPosition.y >= 0 &&
            viewportPosition.y <= 1;

        // Check whether the ghost is horizontally centered
        bool isFocused =
            Mathf.Abs(viewportPosition.x - 0.5f)
            <= focusThreshold;

        // Highlight the ghost when it is in focus
        SetVisuals(outlineVisuals, isVisible && isFocused);
    }

    private void ApplySettings(bool enabled)
    {
        assistanceEnabled = enabled;

        // Show or hide the contextual action indicators
        SetVisuals(assistiveVisuals, enabled);

        // Reset outlines until the ghost is focused
        SetVisuals(outlineVisuals, false);
    }

    private void SetVisuals(GameObject[] visuals, bool enabled)
    {
        foreach (GameObject visual in visuals)
        {
            if (visual != null && visual.activeSelf != enabled)
            {
                visual.SetActive(enabled);
            }
        }
    }
}
