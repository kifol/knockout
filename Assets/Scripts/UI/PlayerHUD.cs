using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    public Slider powerSlider;
    public TextMeshProUGUI statusText; // <--- ДОБАВИЛИ ЭТО
    public GameObject visualRoot;

    public void UpdatePower(float value)
    {
        if (powerSlider) powerSlider.value = value;
    }

    // Новый метод для обновления текста
    public void UpdateStatusText(string text)
    {
        if (statusText) statusText.text = text;
    }

    public void SetVisible(bool isVisible)
    {
        if (visualRoot) visualRoot.SetActive(isVisible);
        else gameObject.SetActive(isVisible);
    }
}