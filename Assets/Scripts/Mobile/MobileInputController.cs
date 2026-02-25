using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using YG;

// Добавляем интерфейсы для обработки нажатий на UI
public class MobileInputController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public static MobileInputController Instance;

    [Header("UI Ссылки")]
    public GameObject mobileCanvas;

    // JoystickArea - это прозрачная панель на пол-экрана, на которой висит этот скрипт
    public RectTransform joystickArea;

    // Сам джойстик (Круг-основа), который будет прыгать под палец
    public RectTransform joystickBackground;
    public RectTransform joystickHandle;

    // CanvasGroup нужен, чтобы плавно или мгновенно прятать джойстик (меняя Alpha)
    public CanvasGroup joystickCanvasGroup;

    [Header("Кнопки")]
    public GameObject interactButton;

    [Header("Настройки")]
    public float joystickRange = 100f; // Радиус движения ручки
    public float lookSensitivity = 0.5f;
    public float zoomSensitivity = 0.01f;

    // --- Данные для других скриптов ---
    [HideInInspector] public Vector2 moveInput;
    [HideInInspector] public Vector2 lookInput;
    [HideInInspector] public float zoomInput;
    [HideInInspector] public bool isJumpPressed;
    [HideInInspector] public bool isInteractPressed;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        EnhancedTouchSupport.Enable();
        CheckDevice();

        // Сразу прячем джойстик при старте
        if (joystickCanvasGroup != null)
        {
            joystickCanvasGroup.alpha = 0; // Делаем невидимым
            joystickCanvasGroup.blocksRaycasts = false; // Чтобы не перекрывал клики (хотя он под пальцем)
        }
    }

    void CheckDevice()
    {
        bool isMobile = YG2.envir.isMobile;
        // bool isMobile = true; // Раскомментируйте для тестов в Unity

        if (mobileCanvas != null) mobileCanvas.SetActive(isMobile);

        if (isMobile)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void Update()
    {
        if (mobileCanvas != null && !mobileCanvas.activeSelf) return;
        HandleCameraAndZoom();
    }

    // --- ЛОГИКА ДИНАМИЧЕСКОГО ДЖОЙСТИКА ---

    // 1. Когда палец коснулся зоны (JoystickArea)
    public void OnPointerDown(PointerEventData eventData)
    {
        // Перемещаем Background в точку касания внутри JoystickArea
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(joystickArea, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            joystickBackground.anchoredPosition = localPoint;
        }

        // Показываем джойстик
        if (joystickCanvasGroup != null)
        {
            joystickCanvasGroup.alpha = 1;
        }

        // Сразу вызываем Drag, чтобы не было задержки при первом кадре
        OnDrag(eventData);
    }

    // 2. Когда палец двигается
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position;
        // Вычисляем позицию пальца относительно ЦЕНТРА JoystickBackground (который мы только что передвинули)
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(joystickBackground, eventData.position, eventData.pressEventCamera, out position))
        {
            // Ограничиваем движение ручки радиусом
            position = Vector2.ClampMagnitude(position, joystickRange);
            joystickHandle.anchoredPosition = position;

            // Передаем данные движения (x, y от -1 до 1)
            moveInput = position / joystickRange;
        }
    }

    // 3. Когда палец отпустили
    public void OnPointerUp(PointerEventData eventData)
    {
        // Прячем джойстик
        if (joystickCanvasGroup != null)
        {
            joystickCanvasGroup.alpha = 0;
        }

        // Сбрасываем ручку в центр
        joystickHandle.anchoredPosition = Vector2.zero;
        moveInput = Vector2.zero;
    }

    // --- КАМЕРА И ЗУМ (Как и было) ---
    void HandleCameraAndZoom()
    {
        lookInput = Vector2.zero;
        zoomInput = 0f;

        var touches = Touch.activeTouches;
        bool isZooming = false; // Флаг: происходит ли сейчас зум?

        // --- 1. ПОПЫТКА ЗУМА (Только если 2 пальца и ОБА справа) ---
        if (touches.Count >= 2)
        {
            Touch t1 = touches[0];
            Touch t2 = touches[1];

            // Проверяем валидность пальцев (они должны быть справа и не на кнопках)
            // Screen.width / 2 — это середина экрана. Если X больше, значит палец справа.
            bool t1Valid = t1.screenPosition.x > Screen.width / 2 && !IsPointerOverUI(t1);
            bool t2Valid = t2.screenPosition.x > Screen.width / 2 && !IsPointerOverUI(t2);

            // ЗУМИМ ТОЛЬКО ЕСЛИ ОБА ПАЛЬЦА "СВОБОДНЫ"
            if (t1Valid && t2Valid)
            {
                Vector2 t1Prev = t1.screenPosition - t1.delta;
                Vector2 t2Prev = t2.screenPosition - t2.delta;

                float prevMag = (t1Prev - t2Prev).magnitude;
                float currentMag = (t1.screenPosition - t2.screenPosition).magnitude;

                zoomInput = (currentMag - prevMag) * zoomSensitivity;
                isZooming = true; // Мы зумим, значит вращать не надо
            }
        }

        // --- 2. ВРАЩЕНИЕ (Если мы НЕ зумим) ---
        if (!isZooming)
        {
            foreach (var touch in touches)
            {
                // Ищем "правильный" палец для камеры

                // Если палец слева (на джойстике) — пропускаем его, пусть ходит
                if (touch.screenPosition.x < Screen.width / 2) continue;

                // Если палец на кнопке UI — пропускаем
                if (IsPointerOverUI(touch)) continue;

                // Если палец двигается — вращаем камеру
                if (touch.phase == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    lookInput = touch.delta * lookSensitivity;

                    // Мы нашли палец, который крутит камеру. 
                    // Прерываем цикл, чтобы другие пальцы не сбивали прицел.
                    break;
                }
            }
        }
    }



    private bool IsPointerOverUI(Touch touch)
    {
        // Простая защита: если палец в правом нижнем углу (где кнопки), не вращаем камеру
        // Можно настроить точнее под ваши размеры кнопок
        if (touch.screenPosition.x > Screen.width * 0.7f && touch.screenPosition.y < Screen.height * 0.4f)
            return true;

        return false;
    }

    // Методы для кнопок (EventTrigger)
    public void SetJump(bool state) { isJumpPressed = state; }
    public void SetInteract(bool state) { isInteractPressed = state; }
    public void ShowInteractButton(bool show) { if (interactButton) interactButton.SetActive(show); }
}