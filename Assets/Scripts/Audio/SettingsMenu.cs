using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public Toggle musicToggle;
    public Toggle sfxToggle;

    void Start()
    {
        // При старте выставляем галочки как в менеджере
        if (AudioManager.Instance != null)
        {
            musicToggle.isOn = AudioManager.Instance.isMusicOn;
            sfxToggle.isOn = AudioManager.Instance.isSfxOn;
        }

        // Подписываемся на изменения
        musicToggle.onValueChanged.AddListener(OnMusicChanged);
        sfxToggle.onValueChanged.AddListener(OnSFXChanged);
    }

    public void OnMusicChanged(bool isOn)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleMusic(isOn);
        }
    }

    public void OnSFXChanged(bool isOn)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleSFX(isOn);
        }
    }
}