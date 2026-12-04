using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flashing : MonoBehaviour
{
    public bool flashingOn;
    public Timer timerScript;
    public MoveScript moveScript;

    void Start()
    {
        if (!flashingOn)
        {
            timerScript.flashingOn = false;
            moveScript.movementSpeed = 50f;
        }
    }


}
