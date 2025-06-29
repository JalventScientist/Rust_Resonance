using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class SignalPlayerManager : MonoBehaviour
{
    [SerializeField] AudioSource source;

    [SerializeField] SpectroGram spectrogram;
    [SerializeField] WaveTexture WaveTex;

    [SerializeField] TMP_Text SignalNameText;

    bool TriggerEvent;
    float ticksRequired = 50;
    bool TriggerDebounce = false;

    GameObject SpawnedTrigger; //Assigned on an event Signal.

    public void AssignAudio(SignalIndex.NormalSignalData Data)
    {
        SetAudioTitle(Data.id);
        ToggleAudioPlay(true); // Stop any currently playing audio
        source.clip = Data.SignalAudio;
        spectrogram.AssignNewAudio();
        WaveTex.RenderNew();
    }
    public void AssignAudio(SignalIndex.EventSignal Data)
    {
        SetAudioTitle(Data.id); // Set the title based on the signal data
        ToggleAudioPlay(true); // Stop any currently playing audio
        source.clip = Data.SignalAudio;
        TriggerEvent = true;
        SpawnedTrigger = Data.EventTrigger;
        TriggerDebounce = false; // Reset debounce for new event
        ticksRequired = Random.Range(50, 100);
        spectrogram.AssignNewAudio();
        WaveTex.RenderNew();
    }

    void SetAudioTitle(string DataName)
    {
        print("Dataname: " + DataName);
        List<string> Split = new List<string>();
        foreach(char c in DataName)
        {
            Split.Add(c.ToString());
        }
        string FinalText = string.Empty;
        for (int i = 2; i < Split.Count; i++)
        {
            FinalText += Split[i];
        }
        print("Result: " + FinalText);
        SignalNameText.text = FinalText.ToUpper(); // Set the signal name text
    }

    public void ToggleAudioPlay(bool ForcedStop = false)
    {
        if (source.isPlaying || ForcedStop)
        {
            WaveTex.RenderingAudio = false; // Stop rendering when audio stops
            spectrogram.Drawing = false; // Start drawing the spectrogram
            source.Stop();
        }
        else
        {
            WaveTex.RenderNew(); // Reset the texture before playing new audio
            WaveTex.RenderingAudio = true; // Start rendering when audio plays
            spectrogram.Drawing = true; // Start drawing the spectrogram
            source.Play();
        }
    }

    public void FixedUpdate()
    {
        if(source.isPlaying && TriggerEvent && !TriggerDebounce)
        {
            ticksRequired--;
            if (ticksRequired <= 0)
            {
                TriggerDebounce = true;
                TriggerEvent = false;
                if (SpawnedTrigger != null)
                {
                    Instantiate(SpawnedTrigger);
                    SpawnedTrigger = null; // Reset the trigger after instantiation
                }
            }
        }
    }
}
