using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DownloadSteak : MonoBehaviour
{
    //The signal itself
    SignalIndex.NormalSignalData Default;
    SignalIndex.EventSignal EventSignal;
    //Relevant Signal Data

    SignalQualities Quality; //Quality of the signal, affects download speed
    SignalQualities Interference; //Interference of the signal, affects margins and download speed

    TriggerHow TriggerType; //How the signal is triggered, affects when its event plays
    float Target = 1; //Target value for the signal, used for event signals

    //Polarity and Frequency Values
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

    [SerializeField] bool IsDownloading = false;

    public float DownloadSpeed;
    float DownloadProgress = 0f;
    [SerializeField] float DownloadIncrement = 0f; //How much the download progresses per second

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

    void GenerateSpaceView(SignalIndex.NormalSignalData Data) //only normal cause that has the relevant contents
    {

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

    void CheckFrequency()
    {
        if (Mathf.Abs(F_Current - F_Target) <= F_Margin)
        {
            F_Accuracy = 100 - (Mathf.Abs(F_Current - F_Target) / P_Margin * 100);
        }
        else
        {
           F_Accuracy = 0;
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
        if (FrequencyEnabled)
        {
            
            F_Current += F_Increment * Time.deltaTime;
            F_Current = Mathf.Clamp(F_Current, 0, 1000);
        }

        PolarityText.text = P_Current.ToString("F2");
        PolarityBar.fillAmount = P_Accuracy / 100f;

        FrequencyText.text = F_Current.ToString("F2");
        FrequencyBar.fillAmount = F_Accuracy / 100f;
        CheckPolarity();
        CheckFrequency();
        if (IsDownloading)
        {
            if(P_Accuracy > 60 && F_Accuracy > 60) //minimum accuracy requirements
            {
                float QualityMultiplier = 1f;
                switch (Quality)
                {
                    case SignalQualities.Low:
                        QualityMultiplier = 0.5f;
                        break;
                    case SignalQualities.Medium:
                        QualityMultiplier = 1f;
                        break;
                    case SignalQualities.High:
                        QualityMultiplier = 1.5f;
                        break;
                }

                float InterferenceMultiplier = 1f;
                switch (Interference)
                {
                    case SignalQualities.Low:
                        InterferenceMultiplier = .5f;
                        break;
                    case SignalQualities.Medium:
                        InterferenceMultiplier = 1f;
                        break;
                    case SignalQualities.High:
                        InterferenceMultiplier = 1.5f;
                        break;
                }

                float avgAccuracy = ((P_Accuracy + F_Accuracy) / 2f) / 100f;
                float accuracyMultiplier = Mathf.Pow(avgAccuracy, 5);
                DownloadIncrement = (accuracyMultiplier * QualityMultiplier * Time.deltaTime) / InterferenceMultiplier;
                
            } else
            {
                DownloadIncrement = 0f;
            }
                DownloadProgress += DownloadIncrement / 100;
            DownloadProgress = Mathf.Clamp(DownloadProgress, 0f, 1f); // Ensure progress is between 0 and 1
            DownloadBar.fillAmount = DownloadProgress;
        }
    }

}
