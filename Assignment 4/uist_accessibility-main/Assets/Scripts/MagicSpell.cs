using UnityEngine;

public class MagicSpell : MonoBehaviour
{
    public LayerMask mask;


    void Update()
    {
        // Ignore gameplay input while paused
        if (Time.timeScale == 0f)
            return;

        // Process spell only when assigned key is pressed
        if (!Input.GetKeyDown(Settings.instance.GetMagicKey()))
            return;

        GhostController controller = GhostController.instance;

        // Explain missed spell without changing score
        if (!GhostIsInView())
        {
            controller.ReportAction(
                "No ghost targeted. Aim at the ghost.", 0);
            return;
        }

        // Magic is correct action for ghosts with horns
        // ReportAction updates both score and visible feedback
        if (!controller.GhostShouldBePhotographed())
        {
            controller.ReportAction("Ghost banished! +1", 1);
        }
        else
        {
            controller.ReportAction(
                "Wrong action. Photograph ghosts without horns. -1", -1);
        }

        // Hit resolves current encounter (even if action was incorrect)
        controller.DeactivateGhost();

        // Play action sound if AudioSource is available
        AudioSource sound = GetComponent<AudioSource>();

        if (sound != null)
            sound.Play();
    }

    public bool GhostIsInView()
    {
        if (Physics.Raycast(transform.position, transform.forward, out var hit, Mathf.Infinity, mask))
        {
            GameObject obj = hit.collider.gameObject;

            if (GhostController.instance.getCurrentGhost() != null & obj == GhostController.instance.getCurrentGhost())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }
}
