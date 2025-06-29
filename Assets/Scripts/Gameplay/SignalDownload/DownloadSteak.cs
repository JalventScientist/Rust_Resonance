using System.ComponentModel;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DownloadSteak : MonoBehaviour
{

    SignalPlayerManager audioManager;

    //The signal itself
    SignalIndex.NormalSignalData Default;
    SignalIndex.EventSignal EventSignal;
    //Relevant Signal Data

    SignalQualities Quality; //Quality of the signal, affects download speed
    SignalQualities Interference; //Interference of the signal, affects margins and download speed

    [SerializeField] Transform SpaceView;

    TriggerHow TriggerType; //How the signal is triggered, affects when its event plays
    float Target = 1; //Target value for the signal, used for event signals

    [SerializeField] TMP_Text QualityTMP;
    [SerializeField] TMP_Text InterferenceTMP;

    [Header("Polarity and Frequency")]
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
    public bool PolarityEnabled = true;

    [SerializeField] float F_Target = 0;
    [SerializeField] float F_Increment;
    [SerializeField] float F_Current = 0;
    [SerializeField] float F_Accuracy = 0f; //Percentage
    public bool FrequencyEnabled = true;

    [SerializeField] bool IsDownloading = false;
    bool SavingPossible = false;
    public bool NewDownloadAvailable = true;

    public float DownloadSpeed;
    float DownloadProgress = 0f;
    [SerializeField] float DownloadIncrement = 0f; //How much the download progresses per second

    [SerializeField] TMP_Text PolarityText;
    [SerializeField] TMP_Text FrequencyText;
    [SerializeField] Image PolarityBar;
    [SerializeField] Image FrequencyBar;
    [SerializeField] Image DownloadBar;

    [Header("Temporary")]
    [SerializeField] TMP_Text polarityActivity;
    [SerializeField] TMP_Text frequencyActivity;

    private void Start()
    {
        DownloadBar.fillAmount = 0f;
        audioManager = FindFirstObjectByType<SignalPlayerManager>();
    }

    public void TogglePolarity()
    {
        PolarityEnabled = !PolarityEnabled;
        polarityActivity.text = PolarityEnabled.ToString();
    }
    public void ToggleFrequency()
    {
        FrequencyEnabled = !FrequencyEnabled;
        frequencyActivity.text = FrequencyEnabled.ToString();
    }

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
        NewDownloadAvailable = false;
        bool isEvent = EventSignal != null;
        if (isEvent)
        {
            Target = EventSignal.AudioSize;
            Quality = EventSignal.Quality;
            Interference = EventSignal.Interference;
            TriggerType = EventSignal.TriggerType;
        } else
        {
            Target = Default.AudioSize;
            Quality = Default.Quality;
            Interference = Default.Interference;
            TriggerType = TriggerHow.OnPlayProcessed; //Defaulted to ondownload but doesnt trigger
        }
        QualityTMP.text = Quality.ToString().ToUpper();
        InterferenceTMP.text = Interference.ToString().ToUpper();
        P_Target = Random.Range(0, 360);
        F_Target = Random.Range(0, 1000);
        GenerateSpaceView(isEvent ? EventSignal : Default);
        IsDownloading = true;
    }

    void GenerateSpaceView(SignalIndex.NormalSignalData Data) //only normal cause that has the relevant contents
    {
        GameObject appearance = Data.Appearance;
        SetLayerAllChildren(appearance.transform, LayerMask.NameToLayer("SpaceRender"));
        appearance = Instantiate(appearance, SpaceView);
        appearance.transform.localPosition = Data.AppearanceOffset;
        appearance.transform.localRotation = Quaternion.Euler(Data.AppearanceRot);
        appearance.transform.localScale = Data.AppearanceScale;
        appearance.name = "appearance";

    }

    void SetLayerAllChildren(Transform root, int layer)
    {
        var children = root.GetComponentsInChildren<Transform>(includeInactive: true);
        foreach (var child in children)
        {
            //            Debug.Log(child.name);
            child.gameObject.layer = layer;
        }
    }


    void CheckPolarity()
    {
        float P_Target2 = P_Target + 360f; //to allow a clean transition when snapping from 0 to 360 degrees
        if ((Mathf.Abs(P_Current - P_Target) <= P_Margin) && IsDownloading)
        {
            P_Accuracy = 100 - (Mathf.Abs(P_Current - P_Target) / P_Margin * 100);
        } else if ((Mathf.Abs(P_Current - P_Target2) <= P_Margin) && IsDownloading)
        {
            P_Accuracy = 100 - (Mathf.Abs(P_Current - P_Target2) / P_Margin * 100);
        }
        else
        {
            P_Accuracy = 0;
        }
    }

    void CheckFrequency()
    {
        if ((Mathf.Abs(F_Current - F_Target) <= F_Margin) && IsDownloading)
        {
            F_Accuracy = 100 - (Mathf.Abs(F_Current - F_Target) / P_Margin * 100);
        }
        else
        {
           F_Accuracy = 0;
        }
    }

    public void SaveAudio()
    {
        audioManager.AssignAudio(Default != null ? Default : EventSignal);
        Wipe();
    }

    public void Wipe()
    {
        IsDownloading = false;
        DownloadProgress = 0f;
        P_Accuracy = 0f;
        F_Accuracy = 0f;
        PolarityText.text = "0.00";
        FrequencyText.text = "0.00";
        PolarityBar.fillAmount = 0f;
        FrequencyBar.fillAmount = 0f;
        Destroy(SpaceView.Find("appearance").gameObject);
        NewDownloadAvailable = true;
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

        PolarityText.text = P_Current.ToString("F2")  + "°";
        PolarityBar.fillAmount = P_Accuracy / 100f;

        FrequencyText.text = F_Current.ToString("F2") + "Hz";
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
                DownloadIncrement = ((accuracyMultiplier * QualityMultiplier * Time.deltaTime) / InterferenceMultiplier) * DownloadSpeed;
                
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
