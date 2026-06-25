using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    private Vector3 originalScale;

    public float hoverScale = 1.15f;
    public float speed = 15f;

    private Vector3 targetScale;

    void Start()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = originalScale * hoverScale;
        GetComponent<UnityEngine.UI.Image>().color = new Color(0.85f, 0.75f, 0.6f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
        GetComponent<UnityEngine.UI.Image>().color = Color.white;
    }
}