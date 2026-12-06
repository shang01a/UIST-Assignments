using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class Flashing : MonoBehaviour
{
    public bool flashingOn;
    public Timer timerScript;
    public MoveScript moveScript;

    void Awake()
    {
        // Disable rapid flashing for accessibility
        flashingOn = false;

        if (timerScript != null)
        {
            timerScript.flashingOn = false;

            // Hide the flashing object.
            if (timerScript.redBlob != null)
                timerScript.redBlob.SetActive(false);
        }

        // Reduce distracting movement
        // movement shall be separately fixed 
        if (moveScript != null)
            moveScript.movementSpeed = 0f;
    }
}
