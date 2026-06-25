using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class DayManager : MonoBehaviour
{
    public static DayManager Instance;

    public float dayDuration = 1440f; // 24 phút

    public float timer;
    public Animator dayAnimator;
    public GameObject dayStartPanel;
    public TMP_Text dayStartText;

    public TMP_Text timeText;
    public TMP_Text dayText;

    public bool stopSpawn = false;
    private bool dayEnded = false;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        //timer = dayDuration;
        if (timer <= 0)
            timer = dayDuration;

        if (PlayerPrefs.GetInt("IsNewGame", 0) == 1)
        {
            StartCoroutine(ShowDayText());
            PlayerPrefs.SetInt("IsNewGame", 0);
        }
    }

    void Update()
    {
        if (timer <= 120f)
        {
            stopSpawn = true;
        }

        if (dayEnded)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            timer = 0;
            dayEnded = true;
            EndDay();
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        dayText.text = "Ngày " + StatisticsManager.Instance.currentDay;
    }

    void EndDay()
    {
        StatisticsManager.Instance.SaveCurrentDay();
        Time.timeScale = 0f;
        FindFirstObjectByType<EndDayUI>().Show();
        AudioListener.pause = true;
    }

    public void StartNextDay()
    {
        StatisticsManager.Instance.currentDay++;
        StatisticsManager.Instance.ResetDay();
        timer = dayDuration;
        stopSpawn = false;
        dayEnded = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        StartCoroutine(ShowDayText());
    }
    IEnumerator ShowDayText()
    {
        dayStartPanel.SetActive(true);
        dayStartText.text = "=== BẮT ĐẦU NGÀY " + StatisticsManager.Instance.currentDay + " ===";
        //dayAnimator.Play("DayStart");
        yield return new WaitForSecondsRealtime(3f);
        dayStartPanel.SetActive(false);
    }
}