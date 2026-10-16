using System;
using System.Collections;
using UnityEngine;

public static class AnimationUtils
{
    public static void BounceAnimateUI(MonoBehaviour host, RectTransform obj, Vector2 end)
    {
        host.StartCoroutine(BounceAnimateUIRoutine(host, obj, end));
    }

    private static IEnumerator BounceAnimateUIRoutine(
        MonoBehaviour host,
        RectTransform obj,
        Vector2 end,
        float pullbackDistance = 75f,
        float overshootDistance = 25f,
        float pullbackTime = .15f,
        float moveTime = .25f,
        float settleTime = .12f)
    {
        Vector2 start = obj.anchoredPosition;
        Vector2 dir = (end - start).normalized;
        Vector2 pullbackPoint = start - dir * pullbackDistance;
        Vector2 overshootPoint = end + dir * overshootDistance;

        //Phase 1: decelerate to a stop at the pullback point (ease out)
        yield return host.StartCoroutine(TweenUI(obj, start, pullbackPoint, pullbackTime, t => 1f - (1f - t) * (1f - t)));

        //Phase 2: accelerate from rest toward (and past) the target (ease in)
        yield return host.StartCoroutine(TweenUI(obj, pullbackPoint, overshootPoint, moveTime, t => t * t));

        //Phase 3: settle back onto the target (ease out)
        yield return host.StartCoroutine(TweenUI(obj, overshootPoint, end, settleTime, t => 1f - (1f - t) * (1f - t)));
    }

    private static IEnumerator TweenUI(
        RectTransform obj,
        Vector2 from,
        Vector2 to,
        float duration,
        Func<float, float> ease)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            obj.anchoredPosition = Vector2.LerpUnclamped(from, to, ease(t));
            yield return null;
        }
        obj.anchoredPosition = to;
    }

}
