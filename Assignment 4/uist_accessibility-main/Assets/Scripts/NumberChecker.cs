
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;

public class NumberChecker : MonoBehaviour
{
    [Header("Number Input")]
    public InputField input;
    public Image surrounding;
    public Text errorMessage;

    private Color originalColor;

    IEnumerator Start()
    {
        // Remember the original input color
        if (surrounding != null)
            originalColor = surrounding.color;

        // Hide the error message initially
        if (errorMessage != null)
            errorMessage.gameObject.SetActive(false);

        // Wait one frame before setting keyboard focus
        yield return null;

        SelectInput();
    }

    public void CheckInput()
    {
        if (input.text.Trim() == "455716")
        {
            // Load the 3D scene when the number is correct
            SceneManager.LoadScene("3dScene");
        }
        else
        {
            // Highlight incorrect input and show an error message
            if (surrounding != null)
                surrounding.color = Color.red;

            if (errorMessage != null)
            {
                errorMessage.text = "Incorrect number sequence. Please try again";
                errorMessage.gameObject.SetActive(true);
            }
        }
    }

    public void ClearError()
    {
        // Restore the original input appearance
        if (surrounding != null)
            surrounding.color = originalColor;

        if (errorMessage != null)
            errorMessage.gameObject.SetActive(false);
    }

    public void RestoreKeyboardFocus()
    {
        StartCoroutine(SelectInputNextFrame());
    }

    private IEnumerator SelectInputNextFrame()
    {
        // Wait until the Thesis panel is hidden
        yield return null;

        SelectInput();
    }

    private void SelectInput()
    {
        // Select the number input for keyboard navigation
        if (input != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(input.gameObject);
        }
    }
}
