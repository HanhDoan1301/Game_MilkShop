using TMPro;
using UnityEngine;

public class EndDayUI : MonoBehaviour
{
    public GameObject panel;
    public GameObject statisticsPanel;
    public TMP_Text dayText;

    public void Show()
    {
        panel.SetActive(true);

        dayText.text =
            "KẾT THÚC NGÀY " +
            StatisticsManager.Instance.currentDay;
    }

    public void NextDay()
    {
        panel.SetActive(false);

        DayManager.Instance.StartNextDay();
    }

    public void OpenStatistics()
    {
        statisticsPanel.SetActive(true);
        FindFirstObjectByType<StatisticsUI>().Show();
    }
}