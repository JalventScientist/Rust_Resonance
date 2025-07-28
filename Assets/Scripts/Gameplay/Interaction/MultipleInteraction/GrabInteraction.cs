using System.Collections.Generic;
using TMPro;
using UnityEditor.UIElements;
using UnityEngine;
using System;

public class GrabInteraction : Interactable
{
    [SerializeField] ConfigurableJoint joint; //Used for dragging objects
    Vector2 HoldRange = new Vector2(2f, 6f); //How far you can hold the object
    [SerializeField] public float Volume; //For the inventory

    BlobTracker blobTracker; //Used to track the object in the UI
    float CurrentDistance = 1;

    bool Disconnected = false; //Check if the object is disconnected from the joint
    GameObject CamOffset;

    Rigidbody rb;
    Collider coll;

    public override void HeldInteract()
    {
        if (Disconnected)
        {
            if(rb.mass < 20)
            {
                coll.excludeLayers = Convert.ToInt32("10000000000000000000000000000000", 2);
            }
            //SetDrive(true); //Enable the joint drive when holding the object
            joint.connectedBody = rb;
            Disconnected = false;
        } else
        {

            //Distance Scrolling
            if (Input.mouseScrollDelta.y > 0)
            {
                CurrentDistance = Mathf.Clamp(CurrentDistance + 0.1f, HoldRange.x, HoldRange.y); //Clamp the distance to the hold range
            }
            else if (Input.mouseScrollDelta.y < 0)
            {
                CurrentDistance = Mathf.Clamp(CurrentDistance - 0.1f, HoldRange.x, HoldRange.y); //Clamp the distance to the hold range
            }
            joint.anchor = GetCameraPos(CurrentDistance); //Set the joint anchor to the current distance
            //Literally everything else once connected
        }
            base.HeldInteract();
    }

    Vector3 GetCameraPos(float Dist)
    {
        Vector3 Origin = Camera.main.transform.position; //Get the camera position
        Vector3 Direction = Camera.main.transform.forward; //Get the camera direction

        Vector3 worldPoint = Origin + (Direction * Dist); //Calculate the world position based on the distance
        Vector3 localPoint = joint.transform.InverseTransformPoint(worldPoint); //Convert world point to local point
        return localPoint;
    }

    public override void Start()
    {
        coll = GetComponent<Collider>();
        RemoveBlobOnHeld = true; //Remove the blob when holding this interaction
        rb = GetComponent<Rigidbody>();
        joint = GameObject.FindWithTag("Player").GetComponent<ConfigurableJoint>();
        CamOffset = GameObject.FindWithTag("Player").transform.Find("CameraHolder").gameObject; //Get the camera offset object
        HeldInteraction = true;
        base.Start();
    }

    public override void Update()
    {
        CurrentDistance = Mathf.Clamp(CurrentDistance, HoldRange.x, HoldRange.y); //Clamp the distance to the hold range
        if (!isInteracting && !Disconnected)
        {
            coll.excludeLayers = Convert.ToInt32("00000000000000000000000000000000",2);
            joint.connectedBody = null; //Disconnect the joint if not interacting
            //SetDrive(false); //Disable the joint drive when not holding the object
            //joint.anchor = Vector3.zero; //Reset the joint anchor
            Disconnected = true;
        }
        base.Update();
    }

    void SetDrive(bool toggle)
    {
        JointDrive Posdrive;

        if (toggle)
        {
            joint.xMotion = ConfigurableJointMotion.Limited;
            joint.yMotion = ConfigurableJointMotion.Limited;
            joint.zMotion = ConfigurableJointMotion.Limited;

            Posdrive = new JointDrive
            {
                positionSpring = 300f,
                positionDamper = 100f,
                maximumForce = Mathf.Infinity
            };

            JointDrive AngDrive = new JointDrive
            {
                positionSpring = 100f,
                positionDamper = 20f,
                maximumForce = Mathf.Infinity
            };

            joint.xDrive = Posdrive;
            joint.yDrive = Posdrive;
            joint.zDrive = Posdrive;

            joint.angularXDrive = AngDrive;
            joint.angularYZDrive = AngDrive;
        } else
        {
            joint.xMotion = ConfigurableJointMotion.Free;
            joint.yMotion = ConfigurableJointMotion.Free;
            joint.zMotion = ConfigurableJointMotion.Free;
            Posdrive = new JointDrive
            {
                positionSpring = 0f,
                positionDamper = 0f,
                maximumForce = Mathf.Infinity
            };

            joint.xDrive = Posdrive;
            joint.yDrive = Posdrive;
            joint.zDrive = Posdrive;
            joint.angularXDrive = Posdrive;
            joint.angularYZDrive = Posdrive;
        }
    }
}
