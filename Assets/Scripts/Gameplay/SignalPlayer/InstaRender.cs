using UnityEngine;
using UnityEngine.UI;

public class InstaRender : MonoBehaviour
{
    public AudioClip audioClip;
    public int textureSize = 930;

    void Start()
    {
        RenderAudioToImage();
    }

    void RenderAudioToImage()
    {
        if (!audioClip)
        {
            Debug.LogError("AudioClip is not assigned.");
            return;
        }

        int pixelCount = textureSize * textureSize;
        int totalSamples = audioClip.samples * audioClip.channels;
        float[] samples = new float[totalSamples];
        audioClip.GetData(samples, 0);

        Texture2D tex = new Texture2D(textureSize, textureSize, TextureFormat.R8, false);
        tex.filterMode = FilterMode.Point;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                int pixelIndex = y * textureSize + x;
                float t = pixelIndex / (float)pixelCount;
                int sampleIndex = Mathf.FloorToInt(t * totalSamples);

                float sample = samples[sampleIndex];
                float normalized = Mathf.Clamp01((sample + 1f) * 0.5f); // [-1,1] -> [0,1]

                byte value = (byte)(normalized * 255f);
                tex.SetPixel(x, textureSize - 1 - y, new Color32(value, value, value, 255));
            }
        }

        tex.Apply();
        GetComponent<RawImage>().texture = tex;
    }
}
