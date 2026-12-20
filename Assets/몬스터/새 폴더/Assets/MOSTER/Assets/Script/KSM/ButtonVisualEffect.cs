
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class ButtonVisualEffect : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private UnityEngine.UI.Image buttonImage;
    private Color originalColor;
    private Vector3 originalScale;

    public Color hoverColor = new Color(1.2f, 1.2f, 1.2f);
    public Color clickColor = new Color(0.6f, 0.6f, 0.6f);
    public float clickScale = 0.9f;

    private void Awake()
    {
        buttonImage = GetComponent<UnityEngine.UI.Image>();
        if (buttonImage != null)
            originalColor = buttonImage.color;

        originalScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonImage != null)
            buttonImage.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ResetVisual();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (buttonImage != null)
            buttonImage.color = clickColor;

        transform.localScale = originalScale * clickScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetVisual();
    }

    private void ResetVisual()
    {
        if (buttonImage != null)
            buttonImage.color = originalColor;

        transform.localScale = originalScale;
    }
}
