using System.Collections.Generic;
using UnityEngine;

public class StatisticsManager : MonoBehaviour
{
    public static StatisticsManager Instance;

    [Header("Ngày")]
    public int currentDay = 1;

    [Header("Khách")]
    public int customerArrived;
    public int customerServed;
    public int customerLeft;

    [Header("Đơn")]
    public int correctOrders;
    public int wrongOrders;

    [Header("Tiền")]
    public int revenue;
    public int expense;

    // Lịch sử các ngày
    public List<DayStatistics> history = new List<DayStatistics>();

    private void Awake()
    {
        Instance = this;
    }

    public int Profit()
    {
        return revenue - expense;
    }

    // Lưu thống kê của ngày hiện tại
    public void SaveCurrentDay()
    {
        DayStatistics data = new DayStatistics();

        data.day = currentDay;

        data.customerArrived = customerArrived;
        data.customerServed = customerServed;
        data.customerLeft = customerLeft;

        data.correctOrders = correctOrders;
        data.wrongOrders = wrongOrders;

        data.revenue = revenue;
        data.expense = expense;

        history.Add(data);
        FindFirstObjectByType<SaveSystem>().SaveGame();
    }

    public void ResetDay()
    {
        customerArrived = 0;
        customerServed = 0;
        customerLeft = 0;

        correctOrders = 0;
        wrongOrders = 0;

        revenue = 0;
        expense = 0;
    }
}