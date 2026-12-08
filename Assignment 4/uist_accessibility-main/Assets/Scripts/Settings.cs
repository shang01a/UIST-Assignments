using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    public static Settings instance;

    public GameObject settingsCanvas;

    public Text rotationRightText;
    public Text rotationLeftText;
    public Text pictureText;
    public Text magicText;

    private KeyCode rotateLeft = KeyCode.Q;
    private KeyCode rotateRight = KeyCode.E;
    private KeyCode takePicture = KeyCode.P;
    private KeyCode useMagic = KeyCode.M;
    
    public void Start()
    {
        instance = this;
    }

    public KeyCode GetRotationLeftKey()
    {
        return rotateLeft;
    }

    public KeyCode GetRotationRightKey()
    {
        return rotateRight;
    }

    public KeyCode GetPictureKey()
    {
        return takePicture;
    }

    public KeyCode GetMagicKey()
    {
        return useMagic;
    }

    void OnEnable()
    {
        rotationLeftText.text = GetRotationLeftKey().ToString();
        rotationRightText.text = GetRotationRightKey().ToString();
        pictureText.text = GetPictureKey().ToString();
        magicText.text = GetMagicKey().ToString();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            // Toggle settings and pause or resume game
            bool open = !settingsCanvas.activeSelf;
            settingsCanvas.SetActive(open);
            Time.timeScale = open ? 0f : 1f;
        }
    }

    public void CloseSettings()
    {
        // Close settings and resume game
        settingsCanvas.SetActive(false);
        Time.timeScale = 1f;
    }
}
