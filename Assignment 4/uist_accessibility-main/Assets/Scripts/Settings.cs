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
        rotationLeftText.text = GetRotationRightKey().ToString();
        rotationRightText.text = GetRotationLeftKey().ToString();
        pictureText.text = GetPictureKey().ToString();
        magicText.text = GetMagicKey().ToString();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            settingsCanvas.SetActive(true);
        }
    }
}
