using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Музыка")]
    public AudioSource musicSource;
    public AudioClip[] musicTracks; // Сюда перетащить 2 трека
    public float delayBetweenTracks = 2f; // Пауза между треками

    [Header("Настройки (Состояние)")]
    public bool isMusicOn = true;
    public bool isSfxOn = true;

    [Header("Звуковые эффекты (UI/Items)")]
    public AudioSource uiSource; // Источник для "дзынь", "клик" и т.д.


    // Список всех звуков эффектов в игре (чтобы выключать их разом)
    // Мы будем добавлять сюда звук волны автоматически
    public List<AudioSource> sfxSources = new List<AudioSource>();

    private int currentTrackIndex;

    void Awake()
    {
        // Делаем Синглтон (чтобы можно было обращаться отовсюду: AudioManager.Instance)
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Чтобы музыка не прерывалась при перезагрузке
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // Запускаем плейлист
        if (musicTracks.Length > 0)
        {
            // Выбираем первый трек рандомно
            currentTrackIndex = Random.Range(0, musicTracks.Length);
            StartCoroutine(MusicPlaylistRoutine());
        }
    }

    IEnumerator MusicPlaylistRoutine()
    {
        while (true) // Бесконечный цикл
        {
            // 1. Если музыка включена - играем
            if (isMusicOn)
            {
                musicSource.clip = musicTracks[currentTrackIndex];
                musicSource.Play();

                // Ждем пока трек закончится
                yield return new WaitForSeconds(musicSource.clip.length);
            }
            else
            {
                yield return null; // Если выключена, просто ждем следующий кадр
            }

            // 2. Пауза между треками
            yield return new WaitForSeconds(delayBetweenTracks);

            // 3. Переключаем на следующий трек
            currentTrackIndex++;
            if (currentTrackIndex >= musicTracks.Length)
            {
                currentTrackIndex = 0; // Зацикливаем список
            }
        }
    }
    public void PlaySFX(AudioClip clip)
    {
        // Проверяем, включены ли звуки и есть ли клип
        if (isSfxOn && clip != null && uiSource != null)
        {
            // PlayOneShot позволяет накладывать звуки друг на друга 
            // (например, быстрый сбор монет не будет прерываться)
            uiSource.PlayOneShot(clip);
        }
    }

    // --- МЕТОДЫ ДЛЯ UI ---

    public void ToggleMusic(bool isOn)
    {
        isMusicOn = isOn;
        musicSource.mute = !isOn;
    }

    public void ToggleSFX(bool isOn)
    {
        isSfxOn = isOn;

        // Проходим по всем зарегистрированным источникам звука (волны и т.д.)
        // и выключаем/включаем их
        foreach (var source in sfxSources)
        {
            if (source != null) source.mute = !isOn;
        }
    }

    // Метод для регистрации постоянных звуков (как волна)
    public void RegisterSFX(AudioSource source)
    {
        if (!sfxSources.Contains(source))
        {
            sfxSources.Add(source);
            source.mute = !isSfxOn; // Сразу применяем текущую настройку
        }
    }
}