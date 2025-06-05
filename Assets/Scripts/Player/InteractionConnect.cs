using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class InteractionConnect : MonoBehaviour
{
    [SerializeField] float Range;
    PlrMovement Movement;

    public bool HoldSelection = false;


    #region ugly code lmao
    //HoldInteraction holdInteraction; //Inherited Class
    //SingleInteraction singleInteraction; //Inherited Class
    Interactable interactable; //Base class
    #endregion

    void Start()
    {
        Movement = FindFirstObjectByType<PlrMovement>();
    }

    void GetInteraction()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, Range))
        {
            // clear old one first if suddenly selecting a new one without interruption
            if (interactable && interactable.gameObject != hit.collider.gameObject)
            {
                if (!interactable.isInteracting)
                {
                    interactable.Selected = false;
                    interactable = null;
                }
            }

            if (hit.collider.tag == "heldInteractable" || hit.collider.tag == "Interactable")
            {
                if (hit.collider.GetComponent<Interactable>() != null)
                {
                    interactable = hit.collider.GetComponent<Interactable>();
                }
            }
            else
            {
                if (interactable && !interactable.isInteracting)
                {
                    interactable.Selected = false;
                    interactable = null;
                    //holdInteraction = null;
                }
            }
        }
        else
        {
            if (interactable)
            {
                interactable.Selected = false;
            }
            interactable = null;
           // holdInteraction = null;
        }
    }

    void Update()
    {

      if (interactable)
        {
            interactable.Selected = true;
            float Distance = Vector3.Distance(transform.position, interactable.transform.position);
            if(Distance > 1.4f)
            {
                interactable.ForcestopInteraction();
                interactable.isInteracting = false;
                interactable.Selected = false;
            }
        }
    }

    private void FixedUpdate()
    {
        if (!interactable) //Interaction can be held and will continue even if the player looks away
        {
            GetInteraction();
        } else if (interactable && !interactable.isInteracting)
        {
            GetInteraction();
        }
    }
}
