using UnityEngine;

public class ToppingButton : MonoBehaviour
{
    public string toppingName;
    private void OnMouseDown()
    {
        // Kiểm tra có cốc chưa
        if (CupTray.currentCup != null)
        {
            CupTray.currentCup.AddTopping(toppingName);
        }
    }
}