using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [SerializeField] UIDocument uiDocument;     // any UIDocument with a high Sort Order
    [SerializeField] float defaultDuration = 1f;
    [SerializeField] bool startBlack = false;   // tick for scenes that should fade in on load

    VisualElement overlay;
    Coroutine running;

    void Awake() => Instance = this;

    void OnEnable()
    {
        overlay = new VisualElement { name = "FadeOverlay" };
        overlay.style.position = Position.Absolute;
        overlay.style.left = 0; overlay.style.right = 0;
        overlay.style.top = 0; overlay.style.bottom = 0;
        overlay.style.backgroundColor = Color.black;
        overlay.style.opacity = startBlack ? 1f : 0f;
        overlay.pickingMode = startBlack ? PickingMode.Position : PickingMode.Ignore;
        uiDocument.rootVisualElement.Add(overlay);
    }

    void Start()
    {
        if (startBlack) FadeFromBlack();
    }

    public Coroutine FadeToBlack(float duration = -1f) => Run(1f, duration);
    public Coroutine FadeFromBlack(float duration = -1f) => Run(0f, duration);

    // fade out, run something while the screen is black, fade back in
    public Coroutine FadeThrough(Action whileBlack, float duration = -1f, float holdTime = 0.3f)
        => StartCoroutine(ThroughRoutine(whileBlack, duration, holdTime));

    Coroutine Run(float target, float duration)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(FadeRoutine(target, duration < 0f ? defaultDuration : duration));
        return running;
    }

    IEnumerator FadeRoutine(float target, float duration)
    {
        overlay.pickingMode = PickingMode.Position;      // block clicks while fading
        float start = overlay.resolvedStyle.opacity;

        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            overlay.style.opacity = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }

        overlay.style.opacity = target;
        if (target == 0f) overlay.pickingMode = PickingMode.Ignore;   // fully clear: let clicks through
        running = null;
    }

    IEnumerator ThroughRoutine(Action whileBlack, float duration, float hold)
    {
        yield return FadeToBlack(duration);
        whileBlack?.Invoke();
        yield return new WaitForSecondsRealtime(hold);
        yield return FadeFromBlack(duration);
    }
}