using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [HideInInspector]
    public Keybinds keybinds;

    public bool HeldInteraction = false;
    [SerializeField] bool requiresAltInteraction = false;
    public UnityEvent OnInteract;

    //[HideInInspector]
    public bool isInteracting = false;
    //[HideInInspector]
    public bool Selected = false;
    public bool LockMovement = false;
    [HideInInspector]
    public bool ForcedStop = false;

    [HideInInspector]
    public bool Debounce = false; //Only required by single Interaction

    public string tooltip = "Interactable"; //What the game should read it as

    public bool RemoveBlobOnHeld = false; //If true, the blob will be removed when the interaction is held

    public virtual void Start()
    {
        keybinds = GameObject.FindWithTag("GlobalConfig").GetComponent<Keybinds>();

        if (gameObject.tag != "Interactable")
        {
            gameObject.tag = "Interactable";
        }
    }
    public virtual void Update()
    {
        if (Selected)
        {
            if (HeldInteraction)//HELD INTERACTION
            {
                if (!isInteracting)
                {
                    if (Input.GetKeyDown(keybinds.InteractionKey) || (requiresAltInteraction && Input.GetKeyDown(keybinds.AltInteraction)))
                    {
                        isInteracting = true;
                    }
                }
                else if ((isInteracting && Input.GetKeyUp(keybinds.InteractionKey) || (requiresAltInteraction && Input.GetKeyUp(keybinds.AltInteraction) && Input.GetKeyUp(keybinds.InteractionKey))) || ForcedStop)
                {
                    isInteracting = false;
                    ForcedStop = false;
                }
                else if (isInteracting)
                {
                    HeldInteract();
                }
            } else
            {
                if (!isInteracting)
                {
                    if (Input.GetKeyDown(keybinds.InteractionKey) || (requiresAltInteraction && Input.GetKeyDown(keybinds.AltInteraction) && Input.GetKeyDown(keybinds.InteractionKey)) && !Debounce)
                    {
                        Debounce = true;
                        isInteracting = true;
                        Interact();
                    }
                }
                else
                {
                    if (Input.GetKeyUp(keybinds.InteractionKey) || (requiresAltInteraction && Input.GetKeyUp(keybinds.AltInteraction) && Input.GetKeyUp(keybinds.InteractionKey)))
                    {
                        Debounce = false;
                        isInteracting = false;
                    }
                }
            }
            
        } else if (!Selected)
        {
            ForcedStop = false;
        }
        if (!keybinds)
        {
            keybinds = GameObject.FindWithTag("GlobalConfig").GetComponent<Keybinds>();
        }

    }

    public void ForcestopInteraction()
    {
        ForcedStop = true;
        Debounce = false;
    }

    public virtual void Interact()
    {
        OnInteract.Invoke();
    }

    public virtual void HeldInteract()
    {
    }
}
