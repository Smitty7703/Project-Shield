using System.Collections;
using UnityEngine;

public class CorePulse : MonoBehaviour
{
    [SerializeField] private AudioAnalyzer audioAnalyzer;

    [Header("Pulse Settings")]
    [SerializeField] private float pulseScaleMultiplier = 1.2f; // how big the jolt is
    [SerializeField] private float pulseDuration = 0.15f; // total time for jolt out + return
    [SerializeField] private AnimationCurve pulseCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Vector3 baseScale;
    private Coroutine activePulse;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        if (audioAnalyzer != null)
            audioAnalyzer.OnBeatDetected += HandleBeat;
    }

    private void OnDisable()
    {
        if (audioAnalyzer != null)
            audioAnalyzer.OnBeatDetected -= HandleBeat;
    }

    private void HandleBeat(float intensity)
    {
        // Restart the pulse if one's already playing so rapid beats don't queue up
        if (activePulse != null)
            StopCoroutine(activePulse);

        activePulse = StartCoroutine(PulseRoutine());
    }

    private IEnumerator PulseRoutine()
    {
        float halfDuration = pulseDuration / 2f;
        Vector3 targetScale = baseScale * pulseScaleMultiplier;

        //Jolt out
        float t = 0f;
        while (t < halfDuration)
        {
            t += Time.deltaTime;
            float eval = pulseCurve.Evaluate(t / halfDuration);
            transform.localScale = Vector3.Lerp(baseScale, targetScale, eval);
            yield return null;
        }

        // return to base
        t = 0f;
        while (t < halfDuration)
        {
            t += Time.deltaTime;
            float eval = pulseCurve.Evaluate(t / halfDuration);
            transform.localScale = Vector3.Lerp(targetScale, baseScale, eval);
            yield return null;
        }

        transform.localScale = baseScale;
        activePulse = null;
    }
}
