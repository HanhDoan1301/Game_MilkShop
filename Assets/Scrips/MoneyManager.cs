using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance;

    public TMP_Text moneyText;

    public int money = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        money += amount;

        UpdateUI();
    }
    public int GetMoney()
    {
        return money;
    }


    public void UpdateUI()
    {
        moneyText.text = "$ " + money;
    }
}