using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class InteractionConnection : MonoBehaviour
{
    public Keybinds _Keybinds;


    public UnityEvent OnLeftClick;
    public UnityEvent OnRightClick;
    void Start()
    {
        _Keybinds = GameObject.FindWithTag("GlobalConfig").GetComponent<Keybinds>();
    }

    // Update is called once per frame
    public void LeftInteraction()
    {
        OnLeftClick.Invoke();
    }

    public void RightInteraction()
    {
        OnRightClick.Invoke();
    }
}
