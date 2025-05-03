using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PlrMovement : MonoBehaviour
{
    Keybinds keybinds;

    [Space(20)]
    private Rigidbody rb;
    public float walkSpeed = 5f;
    float trueSpeed;
    Vector3 playerInput;
    Vector3 Velocity;
    Vector3 VelocityChange;
    [Header("Jumping")]
    public bool enableJump = true;
    public float jumpPower = 5f;
    
    bool isJumping;
    bool isGrounded;

    float SpeedModifier;
    float sprintModifier;
    float crouchModifier;
    float origin = 1;

    [Header("Sprinting")]
    public bool enableSprint = true;
    
    [Range(0,1)]public float sprintMultiplier = 1f;
    private float originalWalkSpeed;
    private bool isSprinting = false;

    [Header("Crouching")]
    [SerializeField] bool enableCrouch = true;
    [SerializeField] bool HoldToCrouch = true;
    
    [SerializeField] float CrouchHeight = .75f;
    [SerializeField]
    [Range(0, 1)] float crouchSpeed = .5f;
    CapsuleCollider capsuleColl;
    public Transform cameraPivot;
    private bool isCrouched = false;
    Vector3 originalCapsuleCenter;

    //Keybinds because im a rebel
    KeyCode sprintKey;
    KeyCode jumpKey;
    KeyCode crouchKey;

    public bool Locked = false;
    bool CompensateDebounce = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalWalkSpeed = walkSpeed;
        capsuleColl = GetComponent<CapsuleCollider>();
        originalCapsuleCenter = capsuleColl.center;
        keybinds = FindFirstObjectByType<Keybinds>();
        crouchKey = keybinds.CrouchKey;
        sprintKey = keybinds.SprintKey;
        jumpKey = keybinds.JumpKey;
    }

    private void Update()
    {
        SpeedModifier = origin - crouchModifier + sprintModifier;

        trueSpeed = walkSpeed * SpeedModifier;

        sprintModifier = Mathf.Clamp(sprintModifier, 0, sprintMultiplier);
        crouchModifier = Mathf.Clamp(crouchModifier, 0, crouchSpeed);

        if (isSprinting && sprintModifier < sprintMultiplier)
        {
            sprintModifier += (1 * 2f) * Time.deltaTime;
            
        }
        else if (!isSprinting && sprintModifier > 0) 
        { 
            sprintModifier -= (1 * 10f) * Time.deltaTime; 
        }

        if (enableJump && Input.GetButtonDown("Jump") && isGrounded) {
            Jump();
        }
        if (enableSprint)
        {
            if(Input.GetKeyDown(sprintKey))
            {
                isSprinting = true;
            } else if (Input.GetKeyUp(sprintKey))
            {
                isSprinting = false;
            }
        }
        if (enableCrouch)
        {
            if(Input.GetKeyDown(crouchKey) && !HoldToCrouch)
            {
                isCrouched = !isCrouched;
            }
            if (Input.GetKeyDown(crouchKey) && HoldToCrouch)
            {
                isCrouched = true;
            } else if(Input.GetKeyUp(crouchKey) && HoldToCrouch) {
                isCrouched = false;
            }
            Crouch();
        }
        CheckGround();
    }
    private void FixedUpdate()
    {
        playerInput = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        playerInput = transform.TransformDirection(playerInput) * trueSpeed;
        Velocity = rb.linearVelocity;
        VelocityChange = (playerInput - Velocity);

        VelocityChange.y = 0;

        if (!Locked)
        {
            rb.AddForce(VelocityChange, ForceMode.VelocityChange);
        }
    }

    private void CheckGround()
    {
        Vector3 origin = new(transform.position.x, transform.position.y - (transform.localScale.y * .5f), transform.position.z);
        Vector3 direction = transform.TransformDirection(Vector3.down);
        float distance = .75f;

        if(Physics.Raycast(origin,direction, distance))
        {
            //Debug.DrawRay(origin,direction * distance, Color.red);
            isGrounded = true;
            isJumping = false;
        } else
        {
            isGrounded= false;
            isJumping = true;
        }
    }

    private void Jump()
    {
        if(isGrounded)
        {
            rb.AddForce(0f, jumpPower, 0f, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void Crouch()
    {
        if(!isCrouched)
        {
            if(Physics.SphereCast(transform.position, capsuleColl.radius, Vector3.up, out RaycastHit hit, 1f))
            {
                if (hit.transform.gameObject.isStatic || hit.transform.GetComponent<Rigidbody>() == null)
                {
                    return;
                }
            }
            
            DOTween.To(() => capsuleColl.center, x => capsuleColl.center = x, originalCapsuleCenter, 0.2f);
            DOTween.To(() => capsuleColl.height, x => capsuleColl.height = x, 2f, 0.2f);

            DOTween.To(() => cameraPivot.transform.localPosition, x => cameraPivot.transform.localPosition = x, new Vector3(0, 0.9100001f, 0), 0.2f);
            DOTween.To(() => crouchModifier, x => crouchModifier = x, 0, 0.2f);
            if (isGrounded)
            {
                CompensateDebounce = false;
            }

        } else
        {
            DOTween.To(() => capsuleColl.center, x => capsuleColl.center = x, new Vector3(0,-0.5f,0), 0.1f);
            DOTween.To(() => capsuleColl.height, x => capsuleColl.height = x, 1f, 0.4f);
            StartCoroutine(CompensateCrouch(true));
            //DOTween.To(() => cameraPivot.transform.localPosition, x => cameraPivot.transform.localPosition = x, new Vector3(0, 0, 0), 0.4f);
            DOTween.To(() => crouchModifier, x => crouchModifier = x, .5f, 0.4f);
        }
    }

    IEnumerator CompensateCrouch(bool Toggle)
    {
        if (Toggle && !CompensateDebounce && !isGrounded)
        {
            CompensateDebounce = true;
            Vector3 CurrentPos = transform.position;
            Vector3 TargetPos = CurrentPos + Vector3.up * 1;
            DOTween.To(() => CurrentPos, x => rb.MovePosition(x), TargetPos, .4f);
        }
        yield return null;
    }
}
