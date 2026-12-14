using System;
using UnityEngine;
using UnityEngine.UIElements;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    public int currentDay = 1;
    private float lastTimeOfDay;
    private string currentTimeUI;
    [SerializeField] private UIDocument uiDocument;
    private Label timeText;

    // loop the day between 8pm-24pm
    [SerializeField] float startHour = 20f;   // 8pm
    [SerializeField] float endHour = 24f;     // 0am
    [SerializeField] float dayDurationInSeconds = 120f; // irl duration of a day
    public bool paused;
    public static event Action OnNewDay;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        LightingManager.Instance.TimeOfDay = startHour;
        lastTimeOfDay = startHour;
        timeText = uiDocument.rootVisualElement.Q<Label>("TimeLabel");
        UpdateTimeUI();
    }
    void Update()
    {
        if (paused) return;

        float gameHoursPerRealSecond = (endHour - startHour) / dayDurationInSeconds;
        AddTime(Time.deltaTime * gameHoursPerRealSecond);
    }
    public void AddTime(float hoursToAdd)
    {
        float length = endHour - startHour;
        float raw = LightingManager.Instance.TimeOfDay - startHour + hoursToAdd;

        int wraps = Mathf.FloorToInt(raw / length);                  // how many times passed 0am
        LightingManager.Instance.TimeOfDay = startHour + Mathf.Repeat(raw, length);
        lastTimeOfDay = LightingManager.Instance.TimeOfDay;

        if (wraps > 0)
            for (int i = 0; i < wraps; i++) NewDay();                // 1 normally, more if a big chunk of time was added
        else
            UpdateTimeUI();
    }
    public void ChangeToNewDayCheck()
    {
        float time = LightingManager.Instance.TimeOfDay;
        if (time < lastTimeOfDay)
        {
            NewDay();
        }
        else
        {
            UpdateTimeUI();
        }
        lastTimeOfDay = time;
    }
    private void NewDay()
    {
        currentDay++;
        //ScreenFader.Instance.FadeFromBlack();
        Debug.Log("New Day: " + currentDay);
        OnNewDay?.Invoke();
        UpdateTimeUI();
    }
    public void UpdateTimeUI()
    {
        int hour = Mathf.FloorToInt(LightingManager.Instance.TimeOfDay);
        int minute = Mathf.FloorToInt((LightingManager.Instance.TimeOfDay - hour) * 60f);
        currentTimeUI = $"{hour:00}:{minute:00}";
        // format Day 1 - 20:00
        timeText.text = $"Day {currentDay} - {currentTimeUI}";
    }
}
