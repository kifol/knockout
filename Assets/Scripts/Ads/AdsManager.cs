using UnityEngine;
using TMPro;
using System.Collections;
using YG; // Подключаем плагин

public class AdsManager : MonoBehaviour
{
    // --- ДОБАВЛЯЕМ СИНГЛТОН ---
    public static AdsManager Instance;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    [Header("Настройки")]
    public float adInterval = 40f;    // Интервал показа рекламы (секунды)
    public float warningDuration = 2f; // Длительность предупреждения

    public bool isAdBlocked = false; // Если true — таймер стоит


    [Header("UI Ссылки")]
    public GameObject warningPanel;   // Панель предупреждения
    public TextMeshProUGUI timerText; // Текст с цифрами

    private float currentTimer;
    private bool isAdSequenceActive = false; // Чтобы таймер не тикал во время показа

    // Подписываемся на события
    private void OnEnable()
    {
        // Изменено название события
        YG2.onCloseInterAdv += OnAdClosed;
        YG2.onErrorInterAdv += OnAdClosed;

        // ---2.REWARDED РЕКЛАМА(Скины, Деньги)-- -
        // Подписываемся на открытие и закрытие
        YG2.onOpenRewardedAdv += PauseGame;  // Открылась -> Пауза
        YG2.onCloseRewardedAdv += ResumeGame; // Закрылась -> Играем
        YG2.onErrorRewardedAdv += ResumeGame; // Ошибка -> Играем

    }

    private void OnDisable()
    {
        // Не забываем отписаться
        YG2.onCloseInterAdv -= OnAdClosed;
        YG2.onErrorInterAdv -= OnAdClosed;

        YG2.onOpenRewardedAdv -= PauseGame;
        YG2.onCloseRewardedAdv -= ResumeGame;
        YG2.onErrorRewardedAdv -= ResumeGame;

    }


    void Start()
    {
        currentTimer = adInterval;
        if (warningPanel != null) warningPanel.SetActive(false);
    }

    void Update()
    {
        // Если идет процесс рекламы или игра уже на паузе по другой причине - не считаем
        if (isAdSequenceActive) return;

        // Если реклама заблокирована зоной - стоп
        if (isAdBlocked && currentTimer < 10) return;

        currentTimer -= Time.deltaTime;

        if (currentTimer <= 0)
        {
            StartCoroutine(ShowWarningAndAd());
        }
    }
    // --- ОБЩИЕ МЕТОДЫ ПАУЗЫ ---

    // Вызывается, когда открывается ЛЮБАЯ Rewarded реклама (скин, деньги)
    void PauseGame()
    {
        Time.timeScale = 0f;
        AudioListener.pause = true; // Глушим звук
        Debug.Log("Игра на паузе (Реклама)");
    }

    // Вызывается, когда Rewarded реклама закрывается
    void ResumeGame()
    {
        // Небольшая задержка, чтобы UI успел обновиться
        StartCoroutine(ResumeRoutine());
    }

    IEnumerator ResumeRoutine()
    {
        yield return null; // Ждем 1 кадр

        Time.timeScale = 1f;
        AudioListener.pause = false;

        //// ВАЖНО: Сбрасываем джойстик, чтобы персонаж не залип
        //if (MobileInputController.Instance != null)
        //{
        //    MobileInputController.Instance.ResetInput();
        //}

        Debug.Log("Игра продолжена");
    }

    IEnumerator ShowWarningAndAd()
    {
        isAdSequenceActive = true;

        // 1. Ставим игру на ПАУЗУ
        Time.timeScale = 0f;
        AudioListener.pause = true; // Глушим звук игры

        // 2. Включаем панель предупреждения
        if (warningPanel != null)
        {
            warningPanel.SetActive(true);

            // Обратный отсчет (используем Realtime, так как timeScale = 0)
            float timeLeft = warningDuration;
            while (timeLeft > 0)
            {
                if (timerText != null)
                {
                    if (YG2.lang == "ru") timerText.text = $"Реклама через: {Mathf.Ceil(timeLeft)}"; // Округляем вверх (2.. 1..)
                    else timerText.text = $"Advertising through: {Mathf.Ceil(timeLeft)}"; // Округляем вверх (2.. 1..)
                }
                    

                yield return new WaitForSecondsRealtime(1f); // Ждем 1 секунду реального времени
                timeLeft -= 1f;
            }
        }

        // 3. Скрываем панель предупреждения (чтобы не перекрывала рекламу)
        if (warningPanel != null) warningPanel.SetActive(false);

        // 4. Показываем рекламу
        YG2.InterstitialAdvShow();

        // Дальше ждем события OnAdClosed
    }

    // Этот метод вызовется сам, когда реклама закроется или произойдет ошибка
    void OnAdClosed()
    {
        // Если мы не в процессе показа рекламы, игнорируем (защита от лишних вызовов)
        //if (!isAdSequenceActive) return;

        // 1. Снимаем паузу
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // 2. Скрываем панель (на всякий случай)
        if (warningPanel != null) warningPanel.SetActive(false);

        // 3. Сбрасываем таймер
        currentTimer = adInterval;
        isAdSequenceActive = false;

        Debug.Log("Реклама закрыта, игра продолжена.");
    }
}