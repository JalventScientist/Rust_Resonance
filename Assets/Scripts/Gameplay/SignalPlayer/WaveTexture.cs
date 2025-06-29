using UnityEngine;
using UnityEngine.UI;

public class WaveTexture : MonoBehaviour
{
    [Header("References")]
    public AudioSource audioSource;            
    public Gradient colorMap;                

    [Header("Visual")]
    [Range(32, 2048)] public int textureSize = 930;   
    public bool stopWhenFull = true;                  
    [Tooltip("Extra multiplier after normalisation (1 = unchanged).")]
    public float gain = 1f;


    RawImage img;
    Texture2D tex;
    float[] samples;                     
    int channels;
    int totalFrames;                     
    int totalPixels;
    int lastDrawn = -1;
    float maxAmplitude = 1f;

    public bool RenderingAudio = false;

    private void Awake()
    {
        img = GetComponent<RawImage>();
    }

    void Start()
    {
        
        if ((audioSource == null || audioSource.clip == null) && RenderingAudio)
        {
            Debug.LogError($"{nameof(WaveTexture)}: assign an AudioSource with a clip.");
            return;
        }
        if (audioSource.clip)
        {
            SetAudioData();
        }
        totalPixels = textureSize * textureSize;
        tex = new Texture2D(textureSize, textureSize, TextureFormat.RGB24, false);
        tex.filterMode = FilterMode.Point;
        Color[] fill = new Color[totalPixels];
        for (int i = 0; i < totalPixels; ++i) fill[i] = Color.black;
        tex.SetPixels(fill);
        tex.Apply(false);
        img.texture = tex;
    }

    void SetAudioData()
    {

        var clip = audioSource.clip;
        channels = clip.channels;
        totalFrames = clip.samples;
        
        samples = new float[totalFrames * channels];
        clip.GetData(samples, 0);
        maxAmplitude = 0f;
        for (int i = 0; i < samples.Length; ++i)
        {
            float abs = Mathf.Abs(samples[i]);
            if (abs > maxAmplitude) maxAmplitude = abs;
        }
    }

    void Update()
    {
        if (RenderingAudio)
        {
            if (!audioSource.isPlaying) return;
            float progress = Mathf.Clamp01((float)audioSource.timeSamples / totalFrames);
            int targetPixel = Mathf.FloorToInt(progress * totalPixels);

            for (int i = lastDrawn + 1; i <= targetPixel && i < totalPixels; ++i)
                DrawPixel(i);

            if (lastDrawn != targetPixel)
            {
                tex.Apply(false);
                lastDrawn = targetPixel;
            }
        }

        if (stopWhenFull && lastDrawn >= totalPixels - 1)
            RenderingAudio = false;
    }

    public void RenderNew()
    {
        ClearTexture(Color.black);
        lastDrawn = -1;  // Reset the last drawn pixel index
        if (audioSource != null && audioSource.clip != null)
        {
            Start();  // Reinitialize the texture with the current audio clip
        }
        else
        {
            Debug.LogError($"{nameof(WaveTexture)}: No audio source or clip assigned.");
        }
    }

    void ClearTexture(Color color)
    {
        Color[] pixels = new Color[930 * 930];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = color;
        }
        tex.SetPixels(pixels);
        tex.Apply();
    }

    void DrawPixel(int pixelIndex)
    {
  
        float audioPosF = ((float)pixelIndex / (totalPixels - 1)) * (totalFrames - 1);
        int frameIndex = Mathf.FloorToInt(audioPosF);

        // Average absolute amplitude across channels
        float amp = 0f;
        for (int c = 0; c < channels; ++c)
            amp += Mathf.Abs(samples[frameIndex * channels + c]);
        amp /= channels;

        // Normalise & apply optional gain
        float norm = Mathf.Clamp01((amp / maxAmplitude) * gain);

        Color col = colorMap != null
                    ? colorMap.Evaluate(norm)
                    : new Color(norm, norm, norm, 1f);

        // Convert linear index to (x, y), with y flipped so first row is top
        int x = pixelIndex / textureSize;             
        int y = textureSize - 1 - (pixelIndex % textureSize); 

        tex.SetPixel(x, y, col);
    }
}
