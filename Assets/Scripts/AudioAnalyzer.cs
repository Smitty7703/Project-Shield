using System;
using UnityEngine;

public class AudioAnalyzer : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private int sampleSize = 512; //must be power of 2

    [Header("Bass Band")]
    [SerializeField] private int bassBandEnd = 8; // first N bins = bass, tune to taste
    [SerializeField] private float smoothing = 8f;

    [Header("Beat Detection")]
    [SerializeField] private float beatThreshold = 1.5f; // spike must exceed avg * this to count
    [SerializeField] private float historySmoothing = 2f;

    public event Action<float> OnBeatDetected; // passes raw bass instensity

    private float[] spectrumData;
    private float smoothedBass;
    private float bassHistoryAvg;

    private void Awake()
    {
        spectrumData = new float[sampleSize];
    }

    private void Update()
    {
        musicSource.GetSpectrumData(spectrumData, 0, FFTWindow.BlackmanHarris);

        float rawBass = GetBassEnergy();
        smoothedBass = Mathf.Lerp(smoothedBass, rawBass, Time.deltaTime * smoothing);

        if (rawBass > bassHistoryAvg * beatThreshold && rawBass > 0.001f)
        {
            OnBeatDetected?.Invoke(rawBass);
        }

        bassHistoryAvg = Mathf.Lerp(bassHistoryAvg, rawBass, Time.deltaTime * historySmoothing);
    }

    private float GetBassEnergy()
    {
        float sum = 0f;
        for (int i = 0; i < bassBandEnd; i++)
        {
            sum += spectrumData[i];
        }
        return sum;
    }
}
