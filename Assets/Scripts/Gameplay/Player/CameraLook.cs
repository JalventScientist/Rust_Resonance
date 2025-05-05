using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraLook : MonoBehaviour
{
    public Vector2 rotationRange = new Vector3(89, 89);
    public float rotationSpeed = 10;
    public float dampingTime = 0.2f;
    Vector3 targetAngles;
    Vector3 FollowAngles;
    Vector3 FollowVelocity;
    Quaternion originalRotation;

    public bool InfiniteX;
    public bool InfiniteY;

    [SerializeField] Transform Camera;
    [SerializeField] Transform Body;

    bool HoldingRight;
    public bool Locked = false;

    [SerializeField] GameObject Test;

    private void Start()
    {
        originalRotation = transform.localRotation;
    }

    public void SetLock(bool Toggle)
    {
        Locked = Toggle;
    }

    private void Awake()
    {
        StartCoroutine(UpdateRot());
    }

    IEnumerator UpdateRot()
    {
        YieldInstruction waitForFixedUpdate = new WaitForFixedUpdate();
        while (true)
        {
            yield return waitForFixedUpdate;

            transform.localRotation = originalRotation;
            float inputH = Input.GetAxis("Mouse X");
            float inputY = Input.GetAxis("Mouse Y");

            // Use Time.deltaTime to make rotation frame rate independent  
            if (!Locked)
            {
                targetAngles.y += inputH * rotationSpeed * Time.deltaTime;
                targetAngles.x += inputY * rotationSpeed * Time.deltaTime;
            }

            // Clamp values to allowed range  
            if (!InfiniteY)
                targetAngles.y = Mathf.Clamp(targetAngles.y, -rotationRange.y * 0.5f, rotationRange.y * 0.5f);
            if (!InfiniteX)
                targetAngles.x = Mathf.Clamp(targetAngles.x, -rotationRange.x * 0.5f, rotationRange.x * 0.5f);

            // Smoothly interpolate current values to target angles  
            FollowAngles = Vector3.SmoothDamp(FollowAngles, targetAngles, ref FollowVelocity, dampingTime);

            Camera.localRotation = originalRotation * Quaternion.Euler(-FollowAngles.x,0, 0);
            Body.localRotation = originalRotation * Quaternion.Euler(0, FollowAngles.y, 0);
            //transform.localRotation = originalRotation * Quaternion.Euler(-FollowAngles.x, FollowAngles.y, 0);
        }
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            HoldingRight = true;
        }
        else if (Input.GetMouseButtonUp(1))
        {
            HoldingRight = false;
        }
    }

}
