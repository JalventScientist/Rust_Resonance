using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public enum SignalQualities
{
    Low, Medium, High
}

public class SignalAnim : MonoBehaviour
{
    SignalIndex signalIndex;

    public string SignalID;

    SpriteRenderer spriteRenderer;
    [SerializeField] SpriteRenderer LocationIndicator; //makes it easier to find the signal in space if its not scanned
    public int Strength = 1;

    public Vector2 AzElData;
    [Header("Result Components")]

    public bool HitScanner = false; //Indicates if the signal was scanned by the scanner

    [SerializeField] Transform ResultMain;
    [SerializeField] TMP_Text QualityText;
    [SerializeField] TMP_Text InterferenceText;

    Image SelectionImage;
    [SerializeField] TMP_Text SelectionText;

    WaitForSeconds FrameTime = new WaitForSeconds(0.75f);

    public bool LockedIn;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(animate());
        signalIndex = Resources.Load<SignalIndex>("SignalIndex");
        SelectionImage = SelectionText.transform.parent.GetComponent<Image>();
        CreateSignalID();
        transform.parent.localRotation = Quaternion.Euler(0, AzElData.x, AzElData.y / 1.2f);
        Destroy(gameObject, 120f);
    }

    public void ConsiderSelect(bool toggle) //Indicates if selected on the second Screen
    {
        SelectionImage.color = toggle ? new Color(1, 1, 1, 1f) : new Color(1, 1, 1, 0.0f);
        SelectionText.color = toggle ? new Color(0, 0, 0) : new Color(1, 1, 1);
        if (!spriteRenderer.IsUnityNull())
        {
            GetComponent<SpriteRenderer>().enabled = toggle; // Enable or disable the sprite renderer based on selection
            spriteRenderer.color = toggle ? new Color(1, 1, 1, 1f) : new Color(1, 1, 1, .25f);
        }
    }

    private void OnDestroy()
    {
        foreach (Transform child in ResultMain)
        {
            if(child.name != "LostSignalText")
            {
                child.gameObject.SetActive(false);
            } else
            {
                child.gameObject.SetActive(true);
                if (LockedIn)
                {
                    ResultMain.Find("LostSignalText").GetComponent<TMP_Text>().text = "SENT TO DOWNLOAD";
                }
            }
        }
    }

    void CreateSignalID()
    {
        int SignalType = Random.Range(0, 5);
        if (SignalType <= 2)
        {
            SignalID = signalIndex.SignalList[Random.Range(0, signalIndex.SignalList.Count)].id;
        }
        else
        {
            SignalID = signalIndex.EventSignalList[Random.Range(0, signalIndex.EventSignalList.Count)].id;
        }
        GetSignalData();
    }

    string GetQualityText(SignalQualities level)
    {
        switch(level)
        {
            case SignalQualities.Low:
                return "LO";
            case SignalQualities.Medium:
                return "MED";
            case SignalQualities.High:
                return "HI";
            default:
                return "UNK";
        }
    }

    void GetSignalData()
    {
        var Signal = default(object);
        var EventSignal = default(object);
        string[] signalIdentifier = SignalID.Split('_');
        if (signalIdentifier[0].ToLower() == "e") // Normal Signal
        {
            EventSignal = signalIndex.EventSignalList.Find(signal => signal.id == SignalID);
        } else
        {
            Signal = signalIndex.SignalList.Find(signal => signal.id == SignalID);
        }
        if (Signal != null)
        {
            Strength = ((SignalIndex.NormalSignalData)Signal).Strength;
            QualityText.text = GetQualityText(((SignalIndex.NormalSignalData)Signal).Quality) + " QUAL";
            InterferenceText.text = GetQualityText(((SignalIndex.NormalSignalData)Signal).Interference) + " INTRF";
        }
        else if (EventSignal != null)
        {
            Strength = ((SignalIndex.EventSignal)EventSignal).Strength;
            QualityText.text = GetQualityText(((SignalIndex.EventSignal)EventSignal).Quality) + " QUAL";
            InterferenceText.text = GetQualityText(((SignalIndex.EventSignal)EventSignal).Interference) + " INTRF";
        }
    }

    public void DisplaySignal(bool toggle = true)
    {
        if (toggle)
        {
            LocationIndicator.enabled = false;
            Transform ListObject = GameObject.FindWithTag("SignalList").transform;
            ResultMain.SetParent(ListObject);
            spriteRenderer.enabled = true;
            ResultMain.localPosition = new Vector3(ResultMain.localPosition.x, ResultMain.localPosition.y, 0);
            ResultMain.localRotation = Quaternion.Euler(0, 0, 0);

        } else
        {
            LocationIndicator.enabled = true;
            ConsiderSelect(false);
            ResultMain.SetParent(transform.parent);
            spriteRenderer.enabled = false;
        }

    }


    IEnumerator animate()
    {
        while (true)
        {
            yield return FrameTime;
            float TargetScale = 0.05f + ((float)Strength / 16);
            spriteRenderer.size = new Vector2(TargetScale, TargetScale);
            yield return FrameTime;
            float TargetScale2 = 0.01f + ((float)Strength / 16);
            spriteRenderer.size = new Vector2(TargetScale2, TargetScale2);
        }
    }
}
