using UnityEngine;

public class RotateSpace : MonoBehaviour
{
    [SerializeField] Vector3 rotationAngles = new Vector3(0, 0, 0);
    public float rotationSpeed = 10f;

    private void Update()
    {
        transform.Rotate(rotationAngles * rotationSpeed * Time.deltaTime);
    }
}
