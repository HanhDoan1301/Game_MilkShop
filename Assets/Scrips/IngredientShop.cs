using UnityEngine;
using TMPro;

public class IngredientShop : MonoBehaviour
{
    public TMP_InputField milkInput;
    public TMP_InputField blackInput;
    public TMP_InputField whiteInput;
    public TMP_InputField nhaDamInput;

    public TMP_Text totalText;

    public int milkPrice = 25;
    public int blackPrice = 30;
    public int whitePrice = 30;
    public int nhaDamPrice = 25;

    public GameObject notEnoughMoneyText;


    void Update()
    {
        UpdateTotal();
    }

    void UpdateTotal()
    {
        int milk =
            ParseInput(milkInput);

        int black =
            ParseInput(blackInput);

        int white =
            ParseInput(whiteInput);

        int nhaDam =
            ParseInput(nhaDamInput);

        int total =
            milk * milkPrice +
            black * blackPrice +
            white * whitePrice +
            nhaDam * nhaDamPrice;

        totalText.text =
            "Tổng: $ " + total;
    }

    int ParseInput(
        TMP_InputField field
    )
    {
        if (field.text == "")
            return 0;

        return int.Parse(field.text);
    }

    public void Buy()
    {
        int milk = ParseInput(milkInput);
        int black = ParseInput(blackInput);
        int white = ParseInput(whiteInput);
        int nhaDam = ParseInput(nhaDamInput);

        int total =
            milk * milkPrice +
            black * blackPrice +
            white * whitePrice +
            nhaDam * nhaDamPrice;

        if (MoneyManager.Instance.GetMoney() < total)
        {
            notEnoughMoneyText.SetActive(true);
            Invoke(nameof(HideNotEnoughText),2f);
            return;
        }
        notEnoughMoneyText.SetActive(false);

        SoundManager.Instance.PlayBuySound();
        MoneyManager.Instance.AddMoney(-total);
        StatisticsManager.Instance.expense += total;

        IngredientManager.Instance.suaTuoi += milk;
        IngredientManager.Instance.tranChauDen += black;
        IngredientManager.Instance.tranChauTrang += white;
        IngredientManager.Instance.nhaDam += nhaDam;
        ClearInput();
    }

    public void ClearInput()
    {
        milkInput.text = "";
        blackInput.text = "";
        whiteInput.text = "";
        nhaDamInput.text = "";
    }
    void HideNotEnoughText()
    {
        notEnoughMoneyText
            .SetActive(false);
    }
}