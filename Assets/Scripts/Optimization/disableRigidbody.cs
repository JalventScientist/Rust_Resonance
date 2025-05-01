using UnityEngine;

public class disableRigidbody : MonoBehaviour
{
    Rigidbody rb;

    float Countdown = 0.5f;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.None;
    }

    private void FixedUpdate()
    {
        if(Countdown <= 0.0f)
        {
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }

    private void Update()
    {
        Countdown = Mathf.Clamp(Countdown, 0.0f, 0.5f);
        if (rb.linearVelocity.magnitude < 0.1f && rb.angularVelocity.magnitude < 0.1f)
        {
            Countdown -= Time.deltaTime;
        }
        else if (rb.linearVelocity.magnitude > 0.1f || rb.angularVelocity.magnitude > 0.1f)
        { Countdown = 0.5f; }
    }

    public void EnableRigid()
    {
        Countdown = 0.5f;
        rb.constraints = RigidbodyConstraints.None;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Countdown = 0.5f;
        rb.constraints = RigidbodyConstraints.None;
    }
}
