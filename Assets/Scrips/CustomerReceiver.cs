using UnityEngine;

public class CustomerReceiver : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Không phải cốc
        if (!other.CompareTag("Cup"))
            return;

        // Lấy khách đang chạm receiver
        CustomerMovement customer = GetComponentInParent<CustomerMovement>();

        if (customer == null)
            return;

        // Chỉ Q0 được nhận
        if (!QueueManager.Instance.IsFirst(customer))
            return;

        // Đã nhận rồi
        if (customer.receivedDrink)
            return;

        // Ẩn note cốc
        other.GetComponent<CupHover>()?.HideNote();

        // Bỏ trạng thái cầm
        other.GetComponent<CupPickup>()?.DropCup();

        // Khách nhận nước
        //customer.ReceiveDrink();
        CupData cup = other.GetComponent<CupData>();

        CustomerOrder order = customer.GetComponent<CustomerOrder>();

        if (cup.MatchOrder(order.orderToppings))
        {
            customer.ReceiveDrink();
        }
        else
        {
            customer.LeaveWrongOrder();
        }

        // Xóa cốc NGAY
        Destroy(other.gameObject);

        CupTray.currentCup = null;
    }
}