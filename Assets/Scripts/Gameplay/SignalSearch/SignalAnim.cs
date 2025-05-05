using System.Collections;
using TMPro;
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
    public int Strength = 1;

    public Vector2 AzElData;
    [Header("Result Components")]
    [SerializeField] Transform IndicationData;
    [SerializeField] TMP_Text QualityText;

    Image SelectionImage;
    [SerializeField] TMP_Text SelectionText;

    public void ConsiderSelect(bool toggle) //Indicates if selected on the second Screen
    {
        SelectionImage.color = toggle ? new Color(1, 1, 1, 1f) : new Color(1, 1, 1, 0.0f);
        SelectionText.color = toggle ? new Color(0, 0, 0) : new Color(1,1,1);
    }

    void CreateSignalID()
    {

    }

    void GetSignalData()
    {

    }

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(animate());
        signalIndex = Resources.Load<SignalIndex>("SignalIndex");
        SelectionImage = SelectionText.transform.parent.GetComponent<Image>();
    }
    IEnumerator animate()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.75f);
            float TargetScale = 0.05f + ((float)Strength / 16);
            spriteRenderer.size = new Vector2(TargetScale, TargetScale);
            yield return new WaitForSeconds(0.75f);
            float TargetScale2 = 0.01f + ((float)Strength / 16);
            spriteRenderer.size = new Vector2(TargetScale2, TargetScale2);
        }
    }
}
