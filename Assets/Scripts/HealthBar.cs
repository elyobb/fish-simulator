using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fill;

    public void SetSize(float value)
    {
        if (fill != null)
        {
            fill.fillAmount = Mathf.Clamp01(value);
        }
    }
}
