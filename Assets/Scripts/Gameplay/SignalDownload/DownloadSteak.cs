using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DownloadSteak : MonoBehaviour
{
    SignalIndex.NormalSignalData Default;
    SignalIndex.EventSignal EventSignal;

    public float P_Margin = 40; // How close the polarity must be before it starts increasing as percentage
    public float F_Margin = 100;

    [SerializeField] HoldInteraction P_Reader;
    [SerializeField] HoldInteraction F_Reader;

    //Target Values
    [SerializeField] float P_Target = 0;
    [SerializeField] float P_Increment;
    [SerializeField] float P_Current = 0;
    [SerializeField] float P_Accuracy = 0f; //Percentage
    [SerializeField] bool PolarityEnabled = true;

    [SerializeField] float F_Target = 0;
    [SerializeField] float F_Increment;
    [SerializeField] float F_Current = 0;
    [SerializeField] float F_Accuracy = 0f; //Percentage
    [SerializeField] bool FrequencyEnabled = true;

    bool IsDownloading = false;

    [SerializeField] TMP_Text PolarityText;
    [SerializeField] TMP_Text FrequencyText;
    [SerializeField] Image PolarityBar;
    [SerializeField] Image FrequencyBar;
    [SerializeField] Image DownloadBar;

    public void SetSignal(SignalIndex.NormalSignalData signal)
    {
        Default = signal;
        EventSignal = null;
        InitSignal();
    }
    public void SetSignal(SignalIndex.EventSignal signal)
    {
        EventSignal = signal;
        Default = null;
        InitSignal();
    }

    void InitSignal()
    {
        bool isEvent = EventSignal != null;
        if (isEvent)
        {

        }
    }

    void CheckPolarity()
    {
        if (Mathf.Abs(P_Current - P_Target) <= P_Margin)
        {
            P_Accuracy = 100 - (Mathf.Abs(P_Current - P_Target) / P_Margin * 100);
        }
        else
        {
            P_Accuracy = 0;
        }
    }

    private void Update()
    {
        P_Increment = P_Reader.value;
        F_Increment = F_Reader.value;
        if (PolarityEnabled)
        {
            if (P_Current > 360)
            {
                P_Current -= 360;
            } else if (P_Current < 0)
            {
                P_Current += 360;
            }
            P_Current += P_Increment * Time.deltaTime;
        }
       
        PolarityText.text = P_Current.ToString("F2");
        PolarityBar.fillAmount = P_Accuracy / 100f;
        CheckPolarity();
        if (IsDownloading)
        {

        }
    }

}
