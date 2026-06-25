using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class CustomerOrder : MonoBehaviour
{
    public GameObject orderBubble;
    public TMP_Text orderText;

    string[] drinks =
    {
        "Trà sữa thường",
        "Trà sữa chân châu đen",
        "Trà sữa chân châu trắng",
        "Trà sữa full topping",
        "Trà nha đam"
    };

    private string currentOrder;

    // Danh sách topping khách yêu cầu
    public List<string> orderToppings = new List<string>();

    void Start()
    {
        orderBubble.SetActive(false);
        GenerateOrder();
    }

    public void GenerateOrder()
    {
        orderToppings.Clear();
        int random = Random.Range(0, drinks.Length);
        currentOrder = drinks[random];
        orderText.text = currentOrder;
        switch (currentOrder)
        {
            case "Trà sữa thường":
                orderToppings.Add("SuaTuoi");
                break;

            case "Trà sữa chân châu đen":
                orderToppings.Add("SuaTuoi");
                orderToppings.Add("TranChauDen");
                break;

            case "Trà sữa chân châu trắng":
                orderToppings.Add("SuaTuoi");
                orderToppings.Add("TranChauTrang");
                break;

            case "Trà sữa full topping":
                orderToppings.Add("SuaTuoi");
                orderToppings.Add("TranChauDen");
                orderToppings.Add("TranChauTrang");
                orderToppings.Add("NhaDam");
                break;

            case "Trà nha đam":
                orderToppings.Add("NhaDam");
                break;
        }
    }

    public void ShowOrder()
    {
        orderBubble.SetActive(true);
    }
    public void UpdateOrderText(float timeLeft)
    {
        orderText.text = currentOrder + "\nTime: " + Mathf.Ceil(timeLeft) + "s";
    }
}