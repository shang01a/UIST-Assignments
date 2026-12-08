using UnityEngine;

public class PlayerControl : MonoBehaviour
{

    void Update()
    {
        // Ignore gameplay input while paused
        if (Time.timeScale == 0f)
            return;

        if (Input.GetKey(Settings.instance.GetRotationLeftKey()))
        {
            transform.RotateAround(transform.position, Vector3.up, -50f * Time.deltaTime);
        }
        else if (Input.GetKey(Settings.instance.GetRotationRightKey()))
        {
            transform.RotateAround(transform.position, Vector3.up, 50f * Time.deltaTime);
        }
    }
}
