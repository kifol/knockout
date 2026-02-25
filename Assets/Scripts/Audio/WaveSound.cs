using UnityEngine;

public class WaveSound : MonoBehaviour
{
    private AudioSource source;

    void Start()
    {
        source = GetComponent<AudioSource>();

        // Регистрируем этот звук в менеджере, чтобы кнопка "Выкл Звук" на него влияла
        if (AudioManager.Instance != null && source != null)
        {
            AudioManager.Instance.RegisterSFX(source);
        }
    }
}