using TMPro;
using UnityEngine;

public class StatisticsUI : MonoBehaviour
{
    public GameObject panel;

    public TMP_Text dayText;

    public TMP_Text arrivedText;
    public TMP_Text servedText;
    public TMP_Text leftText;

    public TMP_Text correctText;
    public TMP_Text wrongText;

    public TMP_Text revenueText;
    public TMP_Text expenseText;
    public TMP_Text profitText;

    private int currentIndex = 0;

    public void Show()
    {
        panel.SetActive(true);

        if (StatisticsManager.Instance.history.Count == 0)
            return;

        currentIndex =
            StatisticsManager.Instance.history.Count - 1;

        ShowDay(currentIndex);
    }

    //public void Show()
    //{
    //    panel.SetActive(true);

    //    if (StatisticsManager.Instance.history.Count == 0)
    //    {
    //        dayText.text =
    //            "THỐNG KÊ NGÀY " +
    //            StatisticsManager.Instance.currentDay;

    //        arrivedText.text =
    //            "Khách đến: " +
    //            StatisticsManager.Instance.customerArrived;

    //        servedText.text =
    //            "Khách phục vụ: " +
    //            StatisticsManager.Instance.customerServed;

    //        leftText.text =
    //            "Khách bỏ đi: " +
    //            StatisticsManager.Instance.customerLeft;

    //        correctText.text =
    //            "Đơn đúng: " +
    //            StatisticsManager.Instance.correctOrders;

    //        wrongText.text =
    //            "Đơn sai: " +
    //            StatisticsManager.Instance.wrongOrders;

    //        revenueText.text =
    //            "Doanh thu: " +
    //            StatisticsManager.Instance.revenue + "$";

    //        expenseText.text =
    //            "Chi phí: " +
    //            StatisticsManager.Instance.expense + "$";

    //        profitText.text =
    //            "Lợi nhuận: " +
    //            StatisticsManager.Instance.Profit() + "$";

    //        return;
    //    }

    //    // Mở thống kê sẽ hiện ngày mới nhất
    //    currentIndex =  StatisticsManager.Instance.history.Count - 1;

    //    ShowDay(currentIndex);
    //}

    void ShowDay(int index)
    {
        DayStatistics data =
            StatisticsManager.Instance.history[index];

        dayText.text =
            "THỐNG KÊ NGÀY " + data.day;

        arrivedText.text =
            "Khách đến: " + data.customerArrived;

        servedText.text =
            "Khách phục vụ: " + data.customerServed;

        leftText.text =
            "Khách bỏ đi: " + data.customerLeft;

        correctText.text =
            "Đơn đúng: " + data.correctOrders;

        wrongText.text =
            "Đơn sai: " + data.wrongOrders;

        revenueText.text =
            "Doanh thu: " + data.revenue + "$";

        expenseText.text =
            "Chi phí: " + data.expense + "$";

        profitText.text =
            "Lợi nhuận: " + data.Profit() + "$";
    }

    public void NextDay()
    {
        if (currentIndex >=
            StatisticsManager.Instance.history.Count - 1)
            return;

        currentIndex++;

        ShowDay(currentIndex);
    }

    public void BackDay()
    {
        if (currentIndex <= 0)
            return;

        currentIndex--;

        ShowDay(currentIndex);
    }

    public void Close()
    {
        panel.SetActive(false);
    }
}