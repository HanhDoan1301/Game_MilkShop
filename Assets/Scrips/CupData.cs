using System.Collections.Generic;
using UnityEngine;

public class CupData : MonoBehaviour
{
    // Danh sách topping trong cốc
    public List<string> toppings = new List<string>();

    // Hàm thêm topping
    //public void AddTopping(string toppingName)
    //{
    //    if (!toppings.Contains(toppingName))
    //    {
    //        toppings.Add(toppingName);
    //        //Debug.Log("Đã thêm topping: " + toppingName);
    //    }
    //}

    public void AddTopping(string toppingName)
    {
        if (!toppings.Contains(toppingName))
        {
            bool success =
                IngredientManager.Instance
                .UseIngredient(toppingName);

            if (success)
            {
                toppings.Add(toppingName);
                SoundManager.Instance.PlayToppingSound();
                Debug.Log( "Đã thêm: " + toppingName);
            }
            else
            {
                Debug.Log("Hết nguyên liệu: " + toppingName);
                NotificationManager.Instance.ShowMessage(toppingName + " đã hết!");
            }
        }
    }

    // Hiển thị ghi chú
    public string GetNote()
    {
        if (toppings.Count == 0)
        {
            return "Cốc có trà";
        }

        string note = "Cốc có trà:\n";
        foreach (string top in toppings)
        {
            note += "+ " + top + "\n";
        }
        return note;
    }

    public bool MatchOrder(List<string> orderToppings)
    {
        if (toppings.Count != orderToppings.Count)
            return false;

        foreach (string item in orderToppings)
        {
            if (!toppings.Contains(item))
                return false;
        }

        return true;
    }
}