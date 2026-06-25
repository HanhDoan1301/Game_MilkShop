using UnityEngine;

public class CupPickup : MonoBehaviour
{
    public bool isHeld = false;
    private Transform holdPoint;
    private GameObject player;
    private Player playerScript;

    void OnMouseDown()
    {
        if (isHeld)
            return;

        player = GameObject.FindGameObjectWithTag("Player");
        playerScript = player.GetComponent<Player>();

        // 🔥 PHẢI gán holdPoint trước khi check
        if (playerScript.facingRight)
        {
            holdPoint = player.transform.Find("HoldPointRight");
        }
        else
        {
            holdPoint = player.transform.Find("HoldPointLeft");
        }

        if (holdPoint == null)
        {
            Debug.LogError("Không tìm thấy HoldPointRight/Left");
            return;
        }

        isHeld = true;
        GetComponentInChildren<SpriteRenderer>().sortingOrder = 10;

        CupTray.currentCup = GetComponent<CupData>();
    }

    void Update()
    {
        if (!isHeld) return;

        if (playerScript.facingRight)
        {
            holdPoint = player.transform.Find("HoldPointRight");
        }
        else
        {
            holdPoint = player.transform.Find("HoldPointLeft");
        }

        if (holdPoint != null)
        {
            transform.position = holdPoint.position;
        }
    }

    public void DropCup()
    {
        isHeld = false;
    }
}