using UnityEngine;

public class TrashBin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Cup"))
            return;

        CupPickup cup = other.GetComponent<CupPickup>();
        // Chỉ vứt khi player đang cầm
        if (cup == null || !cup.isHeld)
            return;

        Destroy(other.gameObject);
        CupTray.currentCup = null;
    }
}