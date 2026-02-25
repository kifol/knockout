using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MobileInteractButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Визуал")]
    public Image progressRing; // Сюда перетащить зеленую картинку (Filled)
    public float fillDuration = 1.0f; // Время заполнения (должно совпадать с временем в HoldInteraction)

    private bool isHeld = false;
    private float currentTimer = 0f;

    void Start()
    {
        // Сбрасываем кольцо на старте
        if (progressRing != null) progressRing.fillAmount = 0;
    }

    void Update()
    {
        // Если кнопку держат
        if (isHeld)
        {
            currentTimer += Time.deltaTime;

            // Обновляем картинку
            if (progressRing != null)
            {
                progressRing.fillAmount = currentTimer / fillDuration;
            }
        }
        else
        {
            // Если отпустили - плавно или быстро сбрасываем
            if (currentTimer > 0)
            {
                currentTimer -= Time.deltaTime * 3f; // Сбрасываем в 3 раза быстрее
                if (progressRing != null)
                {
                    progressRing.fillAmount = currentTimer / fillDuration;
                }
            }
        }
    }

    // Когда палец коснулся кнопки
    public void OnPointerDown(PointerEventData eventData)
    {
        isHeld = true;

        // Сообщаем главному контроллеру, что кнопка нажата (как будто нажали E)
        if (MobileInputController.Instance != null)
        {
            MobileInputController.Instance.SetInteract(true);
        }
    }

    // Когда палец убрали
    public void OnPointerUp(PointerEventData eventData)
    {
        isHeld = false;
        currentTimer = 0f;
        if (progressRing != null) progressRing.fillAmount = 0;

        // Сообщаем главному контроллеру, что кнопка отпущена
        if (MobileInputController.Instance != null)
        {
            MobileInputController.Instance.SetInteract(false);
        }
    }

    // Этот метод нужен, чтобы при скрытии кнопки (когда отошли от предмета) таймер сбрасывался
    void OnDisable()
    {
        isHeld = false;
        currentTimer = 0f;
        if (progressRing != null) progressRing.fillAmount = 0;

        if (MobileInputController.Instance != null)
        {
            MobileInputController.Instance.SetInteract(false);
        }
    }
}