using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class Swing : MonoBehaviour
{
    public Animator animator;
    public AudioSource SwingSound;
    public AudioSource HitSound;

    public float SwingTime; //Interval per swing
    public float SwingTimer = 0;


    private bool IsSwinging = false;
    readonly private int LayersToIgnore = Convert.ToInt32("01101111111111111111111111111111", 2); //Layer 1 = end

    private void Update()
    {
        if (SwingTimer > 0)
            SwingTimer -= Time.deltaTime;
        if (SwingTimer <= 0 && IsSwinging)
        {
            
            SwingTimer = SwingTime;
            ActuallySwingIt();
        }
        if (Input.GetMouseButtonUp(0))
            IsSwinging = false;
    }

    public void SwingWeapon()
    {
        IsSwinging = true;


    }

    private void ActuallySwingIt()
    {
        RaycastHit HitObject;
        if(Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out HitObject, 2f, LayersToIgnore))
        {
            Rigidbody HitRB;
            if(HitObject.collider.gameObject.GetComponent<Rigidbody>() != null)
            {
                HitRB = HitObject.collider.gameObject.GetComponent<Rigidbody>();
                if(HitRB.gameObject.tag == "Interactible")
                {
                    try
                    {
                        HitRB.GetComponent<disableRigidbody>().EnableRigid();
                    } catch(Exception e)
                    {
                        Debug.LogWarning(e);
                    }
                }
                HitRB.AddForceAtPosition(Camera.main.transform.forward * 10f, HitObject.point, ForceMode.Impulse);
            }
            HitSound.Play();
            animator.Play("Swing Hit");
        } else
        {
            animator.Play("Swing");
        }
        
        SwingSound.Play();
    }
}
