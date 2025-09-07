using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using TMPro;

public class InsanityJitter : MonoBehaviour
{
    [SerializeField] bool JitterSize;
    [SerializeField] bool JitterPos;
    [SerializeField] bool JitterRotation;
    [SerializeField] bool JitterText;
    [SerializeField] bool ClickBack; //If true, the text will return to the original text in like a flash

    bool Active;

    [SerializeField] Vector3 SizeJitterAmount;
    [SerializeField] Vector3 PositionJitterAmount;
    [SerializeField] Vector3 RotationJitterAmount;

    [Tooltip("First element should always be the original text")]
    [SerializeField] List<string> Texts = new List<string>();

    RectTransform transform;
    TMP_Text txt;

    Vector3 OriginPosition;
    Vector3 OriginalSize;

    List<char> Acceptable = new List<char>();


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
            yield return new WaitForSecondsRealtime(Random.Range(0.05f, 0.5f));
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
            yield return new WaitForSecondsRealtime(Random.Range(0.05f, 0.5f));
        }
    }

    IEnumerator ChangeText()
    {
        while (Active && JitterText)
        {
            if (ClickBack)
            {
                txt.text = ChangeRandom(Texts[0]);
                yield return new WaitForSecondsRealtime(Random.Range(0.01f, 0.1f));
                txt.text = Texts[0];
                yield return new WaitForSecondsRealtime(Random.Range(0.01f, 1f));
            }
            else
            {
                if (Texts.Count > 0)
                {
                    txt.text = Texts[Random.Range(0, Texts.Count)];
                }
                yield return new WaitForSecondsRealtime(Random.Range(0.5f, 2f));
            }
        }
    }

    string ChangeRandom(string input)
    {
        char[] chars = input.ToCharArray();
        int CharsToChange = Random.Range(0, chars.Length / 2);
        for (int i = 0; i < CharsToChange; i++)
        {
            int Index = Random.Range(0, chars.Length);
            chars[Index] = Acceptable[Random.Range(0, Acceptable.Count)]; //Printable ASCII characters
        }
        return new string(chars);
    }

    void InitGlitchChars()
    {
        for(int i = 33; i < 47; i++)
        {
            Acceptable.Add((char)i);
        }
        for (int i = 58; i < 64; i++)
        {
            Acceptable.Add((char)i);
        }
        for (int i = 91; i < 126; i++)
        {
            Acceptable.Add((char)i);
        }
    }

    private void Start()
    {
        InitGlitchChars();
        txt = GetComponent<TMP_Text>();
        if(txt == null) //Allows this function to be added to a button or other parent
        {
            txt = GetComponentInChildren<TMP_Text>();
        }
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
        if(JitterText)
        {
            StartCoroutine(ChangeText());
        }
    }
}
