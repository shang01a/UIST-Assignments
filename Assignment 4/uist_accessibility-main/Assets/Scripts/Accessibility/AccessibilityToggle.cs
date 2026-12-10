using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Toggle))]
public class AccessibilityToggle : MonoBehaviour
{
    private Toggle visualAssistanceToggle;

    private void Awake()
    {
        // Get the Toggle component automatically
        visualAssistanceToggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        // Load the saved accessibility preference
        visualAssistanceToggle.SetIsOnWithoutNotify(
            AccessibilitySettings.VisualAssistanceEnabled
        );

        visualAssistanceToggle.onValueChanged.AddListener(
            OnToggleChanged
        );

        // Automatically focus the toggle
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);

            EventSystem.current.SetSelectedGameObject(
                visualAssistanceToggle.gameObject
            );
        }
    }

    private void OnDisable()
    {
        visualAssistanceToggle.onValueChanged.RemoveListener(
            OnToggleChanged
        );

        // Clear keyboard focus when closing the settings
        if (EventSystem.current != null &&
            EventSystem.current.currentSelectedGameObject ==
            visualAssistanceToggle.gameObject)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private void OnToggleChanged(bool enabled)
    {
        // Save the updated accessibility preference
        AccessibilitySettings.SetVisualAssistance(enabled);
    }
}
