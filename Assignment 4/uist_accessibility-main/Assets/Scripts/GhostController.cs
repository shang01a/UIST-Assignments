using UnityEngine;
using UnityEngine.UI;

public class GhostController : MonoBehaviour
{
    public static GhostController instance;

    public GameObject ghost;
    public GameObject ghostWithHorns;

    private GameObject currentGhost;

    public Transform player;

    public GameObject endMessage;
    public Text message;

    private enum Ghost { ghost, ghostWithHorns };

    private bool ghostCanSpawn;
    private bool ghostActive;
    private Ghost lastGhost;

    private float ghostTimer = 10f;

    public float timer = 60f;
    public float points = 0;
    public float ghostSpeed = 0.6f;

    public void Start()
    {
        instance = this;
    }

    public void SetSpawning(bool b)
    {
        ghostCanSpawn = b;
    }

    public GameObject getCurrentGhost()
    {
        return currentGhost;
    }

    public bool GhostShouldBePhotographed()
    {
        return lastGhost == Ghost.ghost;
    }

    public void DeactivateGhost()
    {
        currentGhost.SetActive(false);
        ghostActive = false;
        ghostCanSpawn = true;
    }

    void Update()
    {
        if (ghostCanSpawn)
        {
            ghostTimer = 10f;

            int ghostID = Random.Range(0, 2);
            if (ghostID == 0)
            {
                ghost.SetActive(true);
                currentGhost = ghost;
                lastGhost = Ghost.ghost;   
            }
            else
            {
                ghostWithHorns.SetActive(true);
                currentGhost = ghostWithHorns;
                lastGhost = Ghost.ghostWithHorns;
            }
            currentGhost.transform.position = Vector3.zero;
            currentGhost.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            currentGhost.transform.Translate(Vector3.forward * -6.0f);

            ghostActive = true;
            ghostCanSpawn = false;
        }
        else if (ghostActive)
        {
            currentGhost.transform.Translate(Vector3.forward * ghostSpeed * Time.deltaTime);

            ghostTimer -= Time.deltaTime;
            if(ghostTimer <= 0)
            {
                if(lastGhost == Ghost.ghostWithHorns)
                {
                    points += 1;
                }
                else
                {
                    points -= 1;                  
                }

                DeactivateGhost();
            }

            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                ghostCanSpawn = false;
                ghostActive = false;
                endMessage.SetActive(true);
                currentGhost.SetActive(false);
                message.text = "Congratulations! You made it to the end of the game and got " + points + " points.";
            }
        }
    }
}
