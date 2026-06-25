using UnityEngine;

public class CupTray : MonoBehaviour
{
    public GameObject cupPrefab;

    public Transform spawnPoint;

    // Cốc hiện tại
    public static CupData currentCup;

    private bool playerNear = false;

    private void OnMouseDown()
    {
        // Player không đứng gần
        if (!playerNear)
            return;

        // Đã có cốc rồi
        if (currentCup != null)
            return;

        GameObject cup = Instantiate(
            cupPrefab,
            spawnPoint.position,
            Quaternion.identity
        );
        SoundManager.Instance.PlayPourTeaSound();
        // Lấy script CupData từ cốc
        currentCup = cup.GetComponent<CupData>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }
}