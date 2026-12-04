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

    public bool flashingOn;


    private float time = 10.0f;
    private bool timeIsUp;

    private float timeUntilBlob = 0.1f;
    private bool blobActive = false;


    private void Start()
    {
        if (flashingOn)
        {
            StartCoroutine("Blink");
        }
    }

    private IEnumerator Blink()
    {
        yield return new WaitForSeconds(timeUntilBlob);
        if (blobActive)
        {
            redBlob.SetActive(false);
            blobActive = false;
        }
        else
        {
            redBlob.SetActive(true);
            blobActive = true;
        }
        timeUntilBlob = 0.1f;
        if (flashingOn)
        {
            StartCoroutine("Blink");
        }
    }

    public void ResetTimer()
    {
        time = 10.0f;
        timeIsUp = false;
    }

    void Update()
    {
        if (!timeIsUp)
        {
            time -= Time.deltaTime;
            timer.text = Mathf.FloorToInt(time).ToString();
            if (time <= 0)
            {
                alert.SetActive(true);
                timer.text = "0";
                numberInput.text = "";
                timeIsUp = true;
            }
        }
    }
}
