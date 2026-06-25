using UnityEngine;
using System;

public class SaveSystem : MonoBehaviour
{
    public MoneyManager moneyManager;
    public IngredientManager ingredientManager;

    void Start()
    {
        LoadGame();
    }

    public void SaveGame()
    {
        PlayerPrefs.SetInt("Money", moneyManager.money);
        PlayerPrefs.SetInt("SuaTuoi", ingredientManager.suaTuoi);
        PlayerPrefs.SetInt("TranChauDen", ingredientManager.tranChauDen);
        PlayerPrefs.SetInt("TranChauTrang", ingredientManager.tranChauTrang);
        PlayerPrefs.SetInt("NhaDam", ingredientManager.nhaDam);
        PlayerPrefs.SetInt("CurrentDay",StatisticsManager.Instance.currentDay);
        PlayerPrefs.SetFloat("DayTimer",DayManager.Instance.timer);
        PlayerPrefs.SetInt("CurrentPrice", PriceManager.Instance.currentPrice);
        PlayerPrefs.SetInt("CustomerArrived",StatisticsManager.Instance.customerArrived);
        PlayerPrefs.SetInt("CustomerServed",StatisticsManager.Instance.customerServed);
        PlayerPrefs.SetInt("CustomerLeft",StatisticsManager.Instance.customerLeft);
        PlayerPrefs.SetInt("CorrectOrders",StatisticsManager.Instance.correctOrders);
        PlayerPrefs.SetInt("WrongOrders",StatisticsManager.Instance.wrongOrders);
        PlayerPrefs.SetInt("Revenue",StatisticsManager.Instance.revenue);
        PlayerPrefs.SetInt("Expense",StatisticsManager.Instance.expense);
        SaveStatistics();
        PlayerPrefs.Save();
    }

    public void LoadGame()
    {
        moneyManager.money = PlayerPrefs.GetInt("Money", 0);
        moneyManager.UpdateUI();
        ingredientManager.suaTuoi = PlayerPrefs.GetInt("SuaTuoi", 10);
        ingredientManager.tranChauDen = PlayerPrefs.GetInt("TranChauDen", 5);
        ingredientManager.tranChauTrang = PlayerPrefs.GetInt("TranChauTrang", 5);
        ingredientManager.nhaDam = PlayerPrefs.GetInt("NhaDam", 5);
        StatisticsManager.Instance.currentDay = PlayerPrefs.GetInt("CurrentDay", 1);
        DayManager.Instance.timer = PlayerPrefs.GetFloat("DayTimer",DayManager.Instance.dayDuration);
        PriceManager.Instance.currentPrice = PlayerPrefs.GetInt("CurrentPrice", 30);
        StatisticsManager.Instance.customerArrived = PlayerPrefs.GetInt("CustomerArrived",0);
        StatisticsManager.Instance.customerServed = PlayerPrefs.GetInt("CustomerServed",0);
        StatisticsManager.Instance.customerLeft = PlayerPrefs.GetInt("CustomerLeft",0);
        StatisticsManager.Instance.correctOrders = PlayerPrefs.GetInt("CorrectOrders",0);
        StatisticsManager.Instance.wrongOrders = PlayerPrefs.GetInt("WrongOrders",0);
        StatisticsManager.Instance.revenue = PlayerPrefs.GetInt("Revenue",0);
        StatisticsManager.Instance.expense = PlayerPrefs.GetInt("Expense",0);
        PriceManager.Instance.UpdateCurrentPrice();
        FindFirstObjectByType<CustomerSpawner>().UpdateSpawnRate();
        LoadStatistics();
    }

    public void SaveStatistics()
    {
        StatisticsSaveData data = new StatisticsSaveData();
        data.history = StatisticsManager.Instance.history;
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("StatisticsHistory",json);
    }

    public void LoadStatistics()
    {
        if (!PlayerPrefs.HasKey("StatisticsHistory"))
            return;

        string json = PlayerPrefs.GetString("StatisticsHistory");
        StatisticsSaveData data = JsonUtility.FromJson<StatisticsSaveData>(json);
        StatisticsManager.Instance.history = data.history;
    }
}