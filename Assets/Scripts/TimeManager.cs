using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    public int currentDay = 1;
    [SerializeField] private UIDocument uiDocument;
    private Label timeText;

    // the day runs from startHour to endHour
    [SerializeField] float startHour = 20f;               // 8pm
    [SerializeField] float endHour = 24f;                 // midnight
    [SerializeField] float dayDurationInSeconds = 120f;   // real-time length of a day
    [SerializeField] float fadeOutTime = 1f;
    [SerializeField] float blackHoldTime = 0.5f;

    public bool paused;
    public bool IsTransitioning { get; private set; }

    public static event Action OnDayEnding;   // fires as the screen starts to fade (stop spawning, etc.)
    public static event Action OnNewDay;      // fires while the screen is black (reset things here)

    void Awake() => Instance = this;

    void Start()
    {
        LightingManager.Instance.TimeOfDay = startHour;
        timeText = uiDocument.rootVisualElement.Q<Label>("TimeLabel");
        UpdateTimeUI();
    }

    void Update()
    {
        if (paused || IsTransitioning) return;

        float hoursPerSecond = (endHour - startHour) / dayDurationInSeconds;
        AddTime(Time.deltaTime * hoursPerSecond);
    }

    public void AddTime(float hoursToAdd)
    {
        if (IsTransitioning) return;

        var lighting = LightingManager.Instance;
        lighting.TimeOfDay = Mathf.Min(lighting.TimeOfDay + hoursToAdd, endHour);
        UpdateTimeUI();

        if (lighting.TimeOfDay >= endHour)
            StartCoroutine(EndDayRoutine());
    }

    IEnumerator EndDayRoutine()
    {
        IsTransitioning = true;
        OnDayEnding?.Invoke();

        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeThrough(StartNewDay, fadeOutTime, blackHoldTime);
        else
            StartNewDay();

        // FadeThrough fades back in with the same duration as the fade out; for a slower fade-in,
        // use FadeToBlack / FadeFromBlack separately (see note below)
        IsTransitioning = false;
    }

    // runs while the screen is fully black
    void StartNewDay()
    {
        currentDay++;
        LightingManager.Instance.TimeOfDay = startHour;
        Debug.Log("New Day: " + currentDay);
        OnNewDay?.Invoke();
        UpdateTimeUI();
    }

    public void UpdateTimeUI()
    {
        if (timeText == null) return;

        float t = LightingManager.Instance.TimeOfDay;
        int hour = Mathf.FloorToInt(t) % 24;
        int minute = Mathf.FloorToInt((t - Mathf.Floor(t)) * 60f);
        timeText.text = $"Day {currentDay} - {hour:00}:{minute:00}";
    }
}