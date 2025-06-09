using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class ImageToWaveformConverter
{
    const string MENU = "Assets/Audio/Convert Texture → Waveform (Column-Major)";
    const int SR = 44100;

    [MenuItem(MENU, true)]
    static bool Validate() => Selection.activeObject is Texture2D;

    [MenuItem(MENU)]
    static void Convert()
    {
        var tex = (Texture2D)Selection.activeObject;
        if (tex.width != tex.height)
        {
            EditorUtility.DisplayDialog("Converter", "Texture must be square.", "OK");
            return;
        }
        var imp = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(tex));
        if (!imp.isReadable) { imp.isReadable = true; imp.SaveAndReimport(); }

        int size = tex.width;
        int total = size * size;
        float[] pcm = new float[total];
        float max = 0f;


        int idx = 0;
        for (int x = 0; x < size; ++x)
        {
            for (int y = size - 1; y >= 0; --y)
            {
                float g = tex.GetPixel(x, y).grayscale;
                pcm[idx++] = g;
                if (g > max) max = g;
            }
        }
        if (max < 1e-5f) max = 1f;
        for (int i = 0; i < pcm.Length; ++i) pcm[i] /= max;

        string wavPath = Path.ChangeExtension(AssetDatabase.GetAssetPath(tex), ".wav");
        WriteWav16(wavPath, pcm);
        AssetDatabase.ImportAsset(wavPath, ImportAssetOptions.ForceUpdate);

        EditorUtility.DisplayDialog("Converter", "WAV written:\n" + wavPath, "OK");
    }
    //a
    static void WriteWav16(string path, float[] data)
    {
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        using var bw = new BinaryWriter(fs);

        int bytes = data.Length * 2;
        bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        bw.Write(36 + bytes);
        bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
        bw.Write(16);               // Sub-chunk size
        bw.Write((short)1);         // PCM
        bw.Write((short)1);         // Mono
        bw.Write(SR);               // Sample rate
        bw.Write(SR * 2);           // Byte rate
        bw.Write((short)2);         // Block align
        bw.Write((short)16);        // Bits per sample
        bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        bw.Write(bytes);

        foreach (float f in data)
        {
            short s = (short)(Mathf.Clamp01(f) * short.MaxValue);
            bw.Write(s);
        }
    }
}