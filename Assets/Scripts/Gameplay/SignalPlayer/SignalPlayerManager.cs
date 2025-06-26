using UnityEngine;
using static Unity.VisualScripting.Member;

public class SignalPlayerManager : MonoBehaviour
{
    AudioSource source;

    [SerializeField] SpectroGram spectrogram;
    [SerializeField] WaveTexture WaveTex;

    bool TriggerEvent;
    float ticksRequired = 10f;

    GameObject SpawnedTrigger; //Assigned on an event Signal.

    public void AssignAudio(SignalIndex.NormalSignalData Data)
    {
        source.clip = Data.SignalAudio;
        spectrogram.AssignNewAudio();
        WaveTex.RenderNew();
    }
    public void AssignAudio(SignalIndex.EventSignal Data)
    {
        source.clip = Data.SignalAudio;
        TriggerEvent = true;
        spectrogram.AssignNewAudio();
        WaveTex.RenderNew();
    }

    public void ToggleAudioPlay(bool ForcedStop = false)
    {
        if (source.isPlaying || ForcedStop)
        {
            source.Stop();
        }
        else
        {
            source.Play();
        }
    }

    public void FixedUpdate()
    {
        if(source.isPlaying && TriggerEvent)
        {

        }
    }
}
