using TMPro;
using UnityEngine;

public class HoldInteraction : Interactable
{
    public float value;
    public float maxValue = 100;
    public float minValue = 0;
    public bool CappedValue = false;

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

    public override void Start()
    {
        HeldInteraction = true;
        base.Start();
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
