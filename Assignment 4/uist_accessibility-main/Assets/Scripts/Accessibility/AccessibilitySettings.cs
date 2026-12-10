using System;
using UnityEngine;

public static class AccessibilitySettings
{
    private const string VisualAssistanceKey = "VisualAssistance";

    // Notify components when the accessibility setting changes
    public static event Action<bool> VisualAssistanceChanged;

    // Retrieve the saved accessibility preference
    public static bool VisualAssistanceEnabled
    {
        get
        {
            return PlayerPrefs.GetInt(VisualAssistanceKey, 0) == 1;
        }
    }

    // Update and save the accessibility preference
    public static void SetVisualAssistance(bool enabled)
    {
        PlayerPrefs.SetInt(VisualAssistanceKey, enabled ? 1 : 0);
        PlayerPrefs.Save();

        VisualAssistanceChanged?.Invoke(enabled);
    }
}
