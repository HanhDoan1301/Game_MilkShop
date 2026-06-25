using UnityEngine;
using TMPro;

public class ToppingHover : MonoBehaviour
{
    public TMP_Text noteTopping;
    public string toppingName;

    void Start()
    {
        noteTopping.gameObject.SetActive(false);
    }

    void Update()
    {
        // Game đang pause → tắt note luôn
        if (Time.timeScale == 0f)
        {
            noteTopping.gameObject.SetActive(false);
            return;
        }

        if (noteTopping.gameObject.activeSelf)
        {
            noteTopping.transform.position = Input.mousePosition;
        }
    }


    void OnMouseEnter()
    {
        // đang pause → không hiện
        if (Time.timeScale == 0f)
            return;

        int amount = IngredientManager.Instance.GetAmount(toppingName);

        noteTopping.text = toppingName + " (" + amount + ")";
        noteTopping.gameObject.SetActive(true);
    }

    void OnMouseExit()
    {
        noteTopping.gameObject.SetActive(false);
    }
}