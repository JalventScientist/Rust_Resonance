using TMPro;
using UnityEngine;

public class HoldInteraction : Interactable
{
    public float value;
    [SerializeField] float maxValue = 100;
    [SerializeField] float minValue = 0;
    [SerializeField] bool CappedValue = false;

    [SerializeField] float increment = 1;

    [SerializeField] TMP_Text valueText;

    public override void HeldInteract()
    {
        if(Input.mouseScrollDelta.y > 0)
        {
            value += increment;
        }
        else if (Input.mouseScrollDelta.y < 0)
        {
            value -= increment;
        }
        base.HeldInteract();
    }

    private void Start()
    {
        HeldInteraction = true;
        if(gameObject.tag != "heldInteractable")
        {
            gameObject.tag = "heldInteractable";
        }
    }

    public override void Update()
    {
        if (valueText != null)
        {
            valueText.text = value.ToString();
        }
        if (CappedValue)
            value = Mathf.Clamp(value, minValue, maxValue);
        base.Update();
    }
}
