using UnityEngine;
using TMPro;

public class CupHover : MonoBehaviour
{
    private static TextMeshProUGUI noteText;
    private CupData cupData;
    private CupPickup cupPickup;
    private Camera mainCamera;

    void Start()
    {
        cupData = GetComponent<CupData>();
        cupPickup = GetComponent<CupPickup>();
        mainCamera = Camera.main;

        // Chỉ tìm 1 lần duy nhất
        if (noteText == null)
        {
            noteText = GameObject.Find("NoteText").GetComponent<TextMeshProUGUI>();
        }
        noteText.gameObject.SetActive(false);
    }

    private void OnMouseEnter()
    {
        // Đang kéo thì không hiện
        if (cupPickup != null && cupPickup.isHeld)
            return;

        noteText.gameObject.SetActive(true);
        noteText.text = cupData.GetNote();

        Vector3 worldPos = transform.position + new Vector3(0, 0.5f, 0);
        Vector3 screenPos = mainCamera.WorldToScreenPoint(worldPos);
        noteText.transform.position = screenPos;
    }

    private void OnMouseExit()
    {
        HideNote();
    }

    public void HideNote()
    {
        if (noteText != null)
        {
            noteText.gameObject.SetActive(false);
        }
    }
}