using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class NumberChecker : MonoBehaviour
{

    public InputField input;
    public Image surrounding;

    public void CheckInput()
    {
        if(input.text == "455716")
        {
            SceneManager.LoadScene("3dScene");
        }
        else
        {
            surrounding.color = Color.red;
        }
    }
}
