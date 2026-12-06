using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public Text timer;
    public GameObject alert;
    public GameObject redBlob;
    public InputField numberInput;

    public bool flashingOn = false;

    private float elapsedTime = 0f;

    void Start()
    {
        // Disable the flashing effect and hide the red object
        flashingOn = false;

        if (redBlob != null)
            redBlob.SetActive(false);

        // Hide the timeout message
        if (alert != null)
            alert.SetActive(false);

        if (timer != null)
            timer.text = "0";
    }

    void Update()
    {
        // Count the elapsed time without limiting the player
        elapsedTime += Time.deltaTime;

        if (timer != null)
            timer.text = Mathf.FloorToInt(elapsedTime).ToString();
    }

    public void ResetTimer()
    {
        // Reset the elapsed time when starting again
        elapsedTime = 0f;

        if (timer != null)
            timer.text = "0";

        if (alert != null)
            alert.SetActive(false);
    }
}

