using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SpectroGram : MonoBehaviour
{
    [SerializeField] AudioSource Player;
    [SerializeField] Gradient colormap;

    [SerializeField] int fftSize = 1024; // Size of the FFT, must be a power of 2
    [SerializeField] int columnsPS = 30; //Vertical Slices/second
    [SerializeField] bool scroll = true; //Scroll the spectrogram

    public bool Drawing = false; //Set to true to start drawing the spectrogram


    RawImage img;
    Texture2D tex;
    float[] Spectrum;
    int writeX; //active column
    int height; //fftSize/2
    int width; //mode-reliant

    float ColumnTimer;
    float timePerColumn;

    private void Awake()
    {
        if (img.IsUnityNull())
        {
            img = GetComponent<RawImage>();
        }
        height = fftSize / 2;
        if (!scroll)
        {
            width = Mathf.CeilToInt(columnsPS * (Player.clip.length * columnsPS));
        }
        else
        {
            width = 512;
        }
        Spectrum = new float[fftSize];
        timePerColumn = 1f / columnsPS; // Time per column in seconds

        tex = new Texture2D(width, height, TextureFormat.RGB24, false);
        tex.filterMode = FilterMode.Point;
        ClearTexture(Color.black);
        img.texture = tex;
    }

    public void AssignNewAudio()
    {
        Awake(); //Reinitialize
    }

    void Update()
    {
        if (Drawing)
        {
            ColumnTimer += Time.deltaTime;
            while (ColumnTimer >= timePerColumn)
            {
                ColumnTimer -= timePerColumn;
                DrawColumn();
            }
        }
        if (!Player.isPlaying) //Stop drawing when the audio stops
        {
            Drawing = false;
        }
    }

    void DrawColumn()
    {
        Player.GetSpectrumData(Spectrum, 0, FFTWindow.BlackmanHarris);

        Color[] columnPixels = new Color[tex.height];

        for (int y = 0; y < tex.height; y++)
        {
            // Map UI pixel y (0 to tex.height-1) to frequency bin index (0 to fftSize/2 - 1)
            float binIndex = ((float)y / tex.height) * (fftSize / 2f - 1);
            int i0 = Mathf.FloorToInt(binIndex);
            int i1 = Mathf.Min(i0 + 1, fftSize / 2 - 1);
            float t = binIndex - i0;

            // Linear interpolate between bins for smoother visuals
            float mag = Mathf.Lerp(Spectrum[i0], Spectrum[i1], t);

            // Convert to dB
            float db = 20f * Mathf.Log10(mag + 1e-7f);
            float norm = Mathf.InverseLerp(-80f, 0f, db);
            columnPixels[y] = colormap.Evaluate(norm);
        }

        tex.SetPixels(writeX, 0, 1, tex.height, columnPixels);
        writeX = (writeX + 1) % tex.width;
        tex.Apply(false);
    }

    void ClearTexture(Color color)
    {
        Color[] pixels = new Color[width * height];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = color;
        }
        tex.SetPixels(pixels);
        tex.Apply();
    }
}
