using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum Orientation
{
    Unlocked,
    Locked,
    Confined,
}
public class CursorLocker : MonoBehaviour
{


    public Orientation orientation;

    private void FixedUpdate()
    {
        if (orientation == Orientation.Locked)
            Cursor.lockState = CursorLockMode.Locked;
        else if (orientation == Orientation.Confined)
            Cursor.lockState = CursorLockMode.Confined;
        else
            Cursor.lockState = CursorLockMode.None;
    }

    public void SetOrientation(Orientation newOrientation)
    {
        orientation = newOrientation;
    }
}
