using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TrustSystem : MonoBehaviour
{
    [Header("신뢰도 UI")]
    public Slider trustSlider;
    public TextMeshProUGUI trustText;
    public Image trustFillImage;

    [Header("신뢰도 설정")]
    public float trust = 0f;

    [Header("신뢰도 색상")]
    public Color lowColor = new Color32(145, 76, 73, 255);
    public Color middleColor = new Color32(181, 160, 120, 255);
    public Color highColor = new Color32(137, 145, 107, 255);
    public Color textColor = new Color32(230, 218, 194, 255);

    private void Start()
    {
        if (trustSlider != null)
        {
            trustSlider.minValue = 0;
            trustSlider.maxValue = 100;
        }

        UpdateTrustUI();
    }

    public void AddTrust(float amount)
    {
        trust += amount;
        trust = Mathf.Clamp(trust, 0, 100);

        UpdateTrustUI();
    }

    private void UpdateTrustUI()
    {
        if (trustSlider != null)
            trustSlider.value = trust;

        if (trustText != null)
        {
            trustText.text = "신뢰도: " + trust.ToString("0") + "%";
            trustText.color = textColor;
        }

        Color trustColor;

        if (trust < 40f)
        {
            trustColor = lowColor;
        }
        else if (trust < 70f)
        {
            trustColor = middleColor;
        }
        else
        {
            trustColor = highColor;
        }

        if (trustFillImage != null)
            trustFillImage.color = trustColor;
    }
}