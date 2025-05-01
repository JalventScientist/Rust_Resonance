using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public Keybinds keybinds;

    public bool HeldInteraction = false;
    [SerializeField] bool requiresAltInteraction = false;
    public UnityEvent OnInteract;

    public bool isInteracting = false;
    public bool Selected = false;
    public bool LockMovement = false;
    bool ForcedStop = false;

    bool Debounce = false; //Only required by single Interaction

    private void Start()
    {
        keybinds = GameObject.FindWithTag("GlobalConfig").GetComponent<Keybinds>();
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
    }

    public virtual void Interact()
    {
        OnInteract.Invoke();
    }

    public virtual void HeldInteract()
    {
    }
}
