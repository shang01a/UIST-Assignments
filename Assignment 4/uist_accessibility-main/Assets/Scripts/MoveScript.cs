
using UnityEngine;

public class MoveScript : MonoBehaviour
{
    public float movementSpeed = 0f;

    private bool movingActive = false;
    private Vector3 initialPosition;

    void Start()
    {
        // Remember the original position of the UI element
        initialPosition = transform.localPosition;
        transform.localPosition = initialPosition;
    }

    public void SetMoving(bool moving)
    {
        // Keep the method for existing button connections
        movingActive = false;
        transform.localPosition = initialPosition;
    }
}
