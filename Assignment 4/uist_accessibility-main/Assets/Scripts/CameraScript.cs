using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public LayerMask mask;


    void Update()
    {
        // Ignore gameplay input while paused
        if (Time.timeScale == 0f)
            return;

        // Process photograph only when assigned key is pressed
        if (!Input.GetKeyDown(Settings.instance.GetPictureKey()))
            return;

        GhostController controller = GhostController.instance;

        // Explain missed shot without changing score
        if (!GhostIsInView())
        {
            controller.ReportAction(
                "No ghost targeted. Aim at the ghost.", 0);
            return;
        }

        // Photographing ghost without horns is correct action
        // ReportAction updates both score and visible feedback
        if (controller.GhostShouldBePhotographed())
        {
            controller.ReportAction("Ghost photographed! +1", 1);
        }
        else
        {
            controller.ReportAction(
                "Wrong action. Use magic for horned ghosts. -1", -1);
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

            if(GhostController.instance.getCurrentGhost() != null & obj == GhostController.instance.getCurrentGhost())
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
