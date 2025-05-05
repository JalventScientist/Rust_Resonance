using DG.Tweening.Core.Easing;
using UnityEngine;
using UnityEngine.Events;

public class ToggleSearchCamera : Interactable
{
    public override void Update()
    {
        if (Selected)
        {
            print(Debounce);
            if (!isInteracting)
            {
                
                if (Input.GetKeyDown(keybinds.InteractionKey) && !Debounce)
                {
                    Debounce = true;
                    isInteracting = true;
                    Interact();
                }
            }
                if (Input.GetKeyUp(keybinds.InteractionKey))
                {
                    Debounce = false;
                    isInteracting = false;
                }

        }
        if (!keybinds)
        {
            keybinds = GameObject.FindWithTag("GlobalConfig").GetComponent<Keybinds>();
        }
    }
}