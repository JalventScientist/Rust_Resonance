using UnityEngine;

public class SingleInteraction : Interactable
{

    private void Start()
    {
        if (gameObject.tag != "Interactable")
        {
            gameObject.tag = "Interactable";
        }
    }

    public override void Interact()
    {
        print("KANKER");
        base.Interact();
        //Add other logic if necessary
    }
}
