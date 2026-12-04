using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public LayerMask mask;


    void Update()
    {
        if(Input.GetKeyDown(Settings.instance.GetPictureKey()))
        {
            if (GhostController.instance.GhostShouldBePhotographed())
            {
                if (GhostIsInView())
                {
                    GhostController.instance.points++;
                    GhostController.instance.DeactivateGhost();
                }
            }
            else
            {
                if (GhostIsInView())
                {
                    GhostController.instance.points--;
                    GhostController.instance.DeactivateGhost();
                }
            }
            GetComponent<AudioSource>().Play();
        }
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
