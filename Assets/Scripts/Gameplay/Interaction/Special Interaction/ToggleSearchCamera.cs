using DG.Tweening.Core.Easing;
using UnityEngine;
using UnityEngine.Events;

public class ToggleSearchCamera : Interactable
{
    [Header("UNIQUE INTERACTIONS")]
    public UnityEvent OnEndInteract;

    public override void Update()
    {
        if (Selected)
        {
            if (!isInteracting)
            {
                if (Input.GetKeyDown(keybinds.InteractionKey) && !Debounce)
                {
                    Debounce = true;
                    isInteracting = true;
                    Interact();
                }
            }
            else
            {
                if (Input.GetKeyUp(keybinds.InteractionKey))
                {
                    Debounce = false;
                    isInteracting = false;
                }
            }

        }
        if (!keybinds)
        {
            keybinds = GameObject.FindWithTag("GlobalConfig").GetComponent<Keybinds>();
        }
    }
}
