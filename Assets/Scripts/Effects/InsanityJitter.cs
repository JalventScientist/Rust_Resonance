using System.Collections;
using UnityEngine;

public class InsanityJitter : MonoBehaviour
{
    [SerializeField] bool JitterSize;
    [SerializeField] bool JitterPos;
    [SerializeField] bool JitterRotation;

    bool Active;

    [SerializeField] Vector3 SizeJitterAmount;
    [SerializeField] Vector3 PositionJitterAmount;
    [SerializeField] Vector3 RotationJitterAmount;

    RectTransform transform;

    Vector3 OriginPosition;

    float CumulativeX;
    float CumulativeY;

    float OffsetX;
    float JitterX;

    float OffsetY;
    float JitterY;

    Vector3 OriginalSize;


    IEnumerator ChangeSize(int Vector)
    {
        while (Active && JitterSize) {
            switch (Vector)
            {
                case 0: //X
                    transform.localScale = new Vector3(
                        OriginalSize.x + Random.Range(-SizeJitterAmount.x, SizeJitterAmount.x),
                        transform.localScale.y,
                        transform.localScale.z);
                    break;
                case 1: //Y
                    transform.localScale = new Vector3(
                        transform.localScale.x,
                        OriginalSize.y + Random.Range(-SizeJitterAmount.y, SizeJitterAmount.y),
                        transform.localScale.z);
                    float OffsetY = Random.Range(-SizeJitterAmount.y / 5, SizeJitterAmount.y / 5);
                    transform.pivot = new Vector2(transform.pivot.x, 0.5f + OffsetY);
                    break;
                case 2: //X
                    transform.localScale = new Vector3(
                        OriginalSize.z + Random.Range(-SizeJitterAmount.x, SizeJitterAmount.x),
                        transform.localScale.y,
                        transform.localScale.z);
                    break;
            }
            yield return new WaitForSeconds(Random.Range(0.05f, 0.5f));
        }
    }

    IEnumerator ChangePos(int Vector)
    {
        while (Active && JitterPos)
        {
            Vector3 newPosition = transform.localPosition;
            switch (Vector)
            {
                case 0: // X
                    newPosition.x = OriginPosition.x + Random.Range(-PositionJitterAmount.x, PositionJitterAmount.x);
                    break;
                case 1: // Y
                    newPosition.y = OriginPosition.y + Random.Range(-PositionJitterAmount.y, PositionJitterAmount.y);
                    break;
                case 2: // Z
                    newPosition.z = OriginPosition.z + Random.Range(-PositionJitterAmount.z, PositionJitterAmount.z);
                    break;
            }
            transform.localPosition = newPosition;
            yield return new WaitForSeconds(Random.Range(0.05f, 0.5f));
        }
    }

    private void Start()
    {
        transform = GetComponent<RectTransform>();
        OriginalSize = transform.localScale;
        OriginPosition = transform.localPosition;
        Active = true;
        Init();
    }

    public void Init()
    {
        if (JitterSize)
        {
            StartCoroutine(ChangeSize(0));
            StartCoroutine(ChangeSize(1));
        }
        if (JitterPos)
        {
            StartCoroutine(ChangePos(0));
            StartCoroutine(ChangePos(1));
        }
    }
}
