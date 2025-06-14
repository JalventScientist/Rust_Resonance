using UnityEngine;

public class AudioManager : MonoBehaviour
{
    AudioSource AudioSource;

    [SerializeField] SpectroGram spectrogram;
    [SerializeField] WaveTexture WaveTex;

    public void AssignAudio(AudioClip clip)
    {
        AudioSource.clip = clip;
        spectrogram.AssignNewAudio();
        WaveTex.RenderNew();
    }
}
