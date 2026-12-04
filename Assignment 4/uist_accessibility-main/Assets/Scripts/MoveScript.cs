using UnityEngine;

public class MoveScript : MonoBehaviour
{
    private bool movingActive = true;
    private bool movingRight;

    public float movementSpeed = 200f;
   
    
    public void SetMoving(bool m)
    {
        movingActive = m;
    }

    void Update()
    {
        if (movingActive)
        {
            if (movingRight)
            {
                transform.Translate(new Vector3(movementSpeed * Time.deltaTime, 0,0));
                if(transform.localPosition.x >= 300)
                {
                    movingRight = false;
                }
            }
            else
            {
                transform.Translate(new Vector3(-movementSpeed * Time.deltaTime, 0, 0));
                if (transform.localPosition.x <= -300)
                {
                    movingRight = true;
                }
            }
            //transform.Translate(new Vector3((Random.value * 3) - 1.5f, (Random.value * 3) - 1.5f, 0));
        }
    }
}
