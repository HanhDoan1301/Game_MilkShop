using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PriceManager : MonoBehaviour
{
    public static PriceManager Instance;
    public TMP_InputField priceInput;
    public TextMeshProUGUI customerText;
    // THÊM
    public TextMeshProUGUI currentPriceText;
    public int currentPrice = 30;
    public GameObject pricePanel;

    public Button applyButton;
    public TextMeshProUGUI cooldownText;
    public float priceCooldown = 260f;
    private float nextChangeTime = 0f;

    private void Awake()
    {
        Instance = this;
    }

    // THÊM
    private void Start()
    {
        UpdateCurrentPrice();
    }

    private void Update()
    {
        if (Time.time < nextChangeTime)
        {
            float remain = Mathf.Ceil(nextChangeTime - Time.time);
            cooldownText.text = "Đổi giá sau: " + remain + "s";
            applyButton.interactable = false;
        }
        else
        {
            cooldownText.text = "Có thể đổi giá";
            applyButton.interactable = true;
        }
    }

    public void UpdatePreview()
    {
        int newPrice;

        if (int.TryParse(priceInput.text, out newPrice))
        {
            if (newPrice < 10)
            {
                customerText.text =
                    "Giá rẻ — Khách đông";
            }
            else if (newPrice <= 30)
            {
                customerText.text =
                    "Giá hợp lý";
            }
            else if (newPrice <= 35)
            {
                customerText.text =
                    "Giá hơi cao";
            }
            else if (newPrice <= 50)
            {
                customerText.text =
                    "Quá đắt — ít khách";
            }
            else
            {
                customerText.text = "Giá quá cao - không có khách";
            }
        }
    }

    //public void ApplyPrice()
    //{
    //    int newPrice;

    //    if (int.TryParse(priceInput.text, out newPrice))
    //    {
    //        currentPrice = newPrice;
    //        FindFirstObjectByType<CustomerSpawner>().UpdateSpawnRate();
    //        // THÊM
    //        UpdateCurrentPrice();
    //        ClearInput();
    //        pricePanel.SetActive(false);
    //        Debug.Log("Giá mới: " + currentPrice);
    //    }
    //}

    public void ApplyPrice()
    {
        if (Time.time < nextChangeTime)
            return;

        int newPrice;

        if (int.TryParse(priceInput.text, out newPrice))
        {
            currentPrice = newPrice;
            nextChangeTime = Time.time + priceCooldown;
            NotificationManager.Instance.ShowMessage("Giá mới: " + currentPrice + " $");
            FindFirstObjectByType<CustomerSpawner>().UpdateSpawnRate();
            UpdateCurrentPrice();
            ClearInput();
            pricePanel.SetActive(false);
            Debug.Log("Giá mới: " + currentPrice);
        }
    }

    // THÊM
    public void UpdateCurrentPrice()
    {
        currentPriceText.text = "Giá hiện tại: " + currentPrice;
    }

    public void ClearInput()
    {
        priceInput.text = "";
        customerText.text = "";
    }
}