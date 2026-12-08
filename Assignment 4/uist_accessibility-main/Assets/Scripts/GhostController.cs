using UnityEngine;
using UnityEngine.UI;
using System.Collections;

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

    [Header("Interaction feedback")]
    public Text scoreText;
    public Text feedbackText;

    // Keep reference so new message can replace previous one
    private Coroutine feedbackRoutine;

    public void ReportAction(string message, int scoreChange)
    {
        // Update score for this action
        // Missed shot adds zero points
        points += scoreChange;
        UpdateScoreText();

        // Cancel previous message timer so it cannot clear newer message
        if (feedbackRoutine != null)
            StopCoroutine(feedbackRoutine);

        feedbackRoutine = StartCoroutine(ShowFeedback(message));
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + points.ToString("0");
    }

    private IEnumerator ShowFeedback(string message)
    {
        // Avoid error if UI text has not been assigned in Inspector
        if (feedbackText == null)
            yield break;

        // Describe result in text so players do not have to rely on sound
        feedbackText.text = message;

        // Leave enough time to read message before clearing it
        yield return new WaitForSeconds(4f);

        feedbackText.text = "";
        feedbackRoutine = null;
    }

    public void Start()
    {
        instance = this;

        // Display initial score and remove any placeholder feedback
        UpdateScoreText();

        if (feedbackText != null)
            feedbackText.text = "";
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
            if (ghostTimer <= 0)
            {
                // Preserve original scoring rules and explain result
                if (lastGhost == Ghost.ghostWithHorns)
                {
                    ReportAction("Horned ghost avoided. +1", 1);
                }
                else
                {
                    ReportAction(
                        "Ghost disappeared before a photo was taken. -1", -1);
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
