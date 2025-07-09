using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HoldInteraction : Interactable
{
    public float value;
    public float maxValue = 100;
    public float minValue = 0;
    public bool CappedValue = false;
    public bool TieInteractions = false;

    [SerializeField] float increment = 1;

    [SerializeField] TMP_Text valueText;

    [SerializeField] List<HoldInteraction> tiedInteractions = new List<HoldInteraction>(); //use multiple interactions on the same value

    public override void HeldInteract()
    {
        if (Input.mouseScrollDelta.y > 0)
        {
            if (value + increment > maxValue && CappedValue)
            {
                value = maxValue;
            }
            else
            {
                value += increment;
            }
        }
        else if (Input.mouseScrollDelta.y < 0)
        {
            if (value - increment < minValue && CappedValue)
            {
                value = minValue;
            }
            else
            {
                value -= increment;
            }
        }
        if (TieInteractions)
        {
            foreach (var interaction in tiedInteractions)
            {
                if (interaction is HoldInteraction holdInteraction)
                {
                    holdInteraction.value = value;
                }
            }
        }
        if (CappedValue)
            value = Mathf.Clamp(value, minValue, maxValue);
        base.HeldInteract();
    }

    public override void Start()
    {
        HeldInteraction = true;
        RemoveBlobOnHeld = true; //Remove the blob when holding this interaction
        base.Start();
    }

    public override void Update()
    {
        if (valueText != null)
        {
            valueText.text = value.ToString();
        }

        base.Update();
    }
}
