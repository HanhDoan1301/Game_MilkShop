using UnityEngine;
using TMPro;
using System.Collections;

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance;

    [SerializeField] private GameObject notificationPanel;
    [SerializeField] private TMP_Text notificationText;

    private Coroutine currentCoroutine;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        notificationPanel.SetActive(false);
    }

    public void ShowMessage(string message)
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(ShowMessageCoroutine(message));
    }

    IEnumerator ShowMessageCoroutine(string message)
    {
        notificationText.text = message;
        notificationPanel.SetActive(true);
        yield return new WaitForSeconds(2f);
        notificationPanel.SetActive(false);
    }
}