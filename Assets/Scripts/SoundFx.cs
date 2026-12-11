using UnityEngine;

/// <summary>
/// 以程式合成「叮」的音效（不需要任何音檔）：
/// 面額越大音越高、越亮：銅幣 = 單音，銀幣 = 兩音，金幣 = 三音閃亮。
/// </summary>
public static class SoundFx
{
    const int SampleRate = 44100;

    static AudioClip copper, silver, gold;

    public static AudioClip Coin(int value)
    {
        if (value >= 1000) { if (gold == null) gold = Make(0.55f, 1568f, 2093f, 2637f); return gold; }
        if (value >= 100)  { if (silver == null) silver = Make(0.4f, 1175f, 1568f); return silver; }
        if (copper == null) copper = Make(0.3f, 880f);
        return copper;
    }

    /// <summary>依序播放多個音高（每 0.06 秒換一個），每個音指數衰減。</summary>
    static AudioClip Make(float duration, params float[] freqs)
    {
        int n = (int)(SampleRate * duration);
        float[] data = new float[n];
        float step = 0.06f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SampleRate;
            int idx = Mathf.Min(freqs.Length - 1, (int)(t / step));
            float f = freqs[idx];
            float env = Mathf.Exp(-t * 7f);
            float wave = Mathf.Sin(2f * Mathf.PI * f * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * f * t);
            data[i] = wave * env * 0.3f;
        }
        var clip = AudioClip.Create("CoinDing", n, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
