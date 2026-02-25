using UnityEngine;
using UnityEngine.InputSystem;
using YG;

// Этот скрипт висит на MainCamera на сцене
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Цель (Заполняется автоматически)")]
    public Transform player; // За кем следим
    public Renderer[] playerRenderers; // Чтобы скрывать тело при зуме

    [Header("Настройки Вращения")]
    public float mouseSensitivity = 2f;
    public float rotationSmoothTime = 0.12f;

    [Header("Настройки Зума")]
    public float zoomSpeed = 2f;
    public float zoomSmoothTime = 0.2f;
    public float minDistance = 0f;
    public float maxDistance = 10f;
    public float firstPersonThreshold = 0.5f;

    [Header("Коллизия")]
    public LayerMask collisionLayers;
    public float collisionRadius = 0.2f;
    public float collisionBuffer = 0.1f;

    [Header("Ограничения")]
    public float yMinLimit = -20f;
    public float yMaxLimit = 80f;

    [Header("Смещение")]
    public Vector3 targetOffset = new Vector3(0, 1.6f, 0);

    // Внутренние переменные
    private float currentX = 0f;
    private float currentY = 0f;
    private float xVelocity;
    private float yVelocity;

    private float targetDistance = 5f;
    private float currentSmoothedDistance = 5f;
    private float zoomVelocity;
    private float actualDistance = 5f;

    private bool isFirstPerson = false;

    [HideInInspector]
    public bool isPlayerDead = false;

    // [MIRROR] Метод для назначения цели. Вызывается из скрипта игрока.
    public void SetTarget(Transform newPlayer)
    {
        player = newPlayer;

        // Пытаемся найти рендереры (модельку) на новом игроке
        playerRenderers = player.GetComponentsInChildren<Renderer>();

        // Сбрасываем углы под текущий поворот игрока
        Vector3 angles = transform.eulerAngles;
        currentX = angles.y;
        currentY = angles.x;
        targetDistance = 5f;
    }

    void Start()
    {
        // Инициализация при старте сцены не нужна, так как игрока еще нет.
        // Мы ждем вызова SetTarget().

        if (collisionLayers == 0)
            collisionLayers = LayerMask.GetMask("Default");

        // Курсор
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void LateUpdate()
    {
        // [MIRROR] Если цели нет - ничего не делаем
        if (!player) return;

        HandleInput();
        HandleCameraMovement();
    }

    void HandleInput()
    {
        // Ввод (тот же код, что у тебя был, просто вынесен в метод для чистоты)
        float inputX = 0;
        float inputY = 0;
        float inputZoom = 0;
        bool isPcRotationActive = false;

        if (YG2.envir.isMobile && MobileInputController.Instance != null)
        {
            // Здесь добавь проверку на null, если MobileInputController может отсутствовать
            if (MobileInputController.Instance.lookInput != Vector2.zero)
            {
                inputX += MobileInputController.Instance.lookInput.x;
                inputY += MobileInputController.Instance.lookInput.y;
                inputZoom += MobileInputController.Instance.zoomInput * 10f;
            }
        }

        if (Mouse.current != null)
        {
            inputZoom += Mouse.current.scroll.y.ReadValue() * 0.01f; // Чуть уменьшил чувствительность скролла

            if (Mouse.current.rightButton.isPressed)
            {
                isPcRotationActive = true;
                Vector2 mouseDelta = Mouse.current.delta.ReadValue();
                if (mouseDelta.magnitude < 500f)
                {
                    inputX += mouseDelta.x;
                    inputY += mouseDelta.y;
                }
            }
        }

        // Логика курсора
        if (!YG2.envir.isMobile)
        {
            if (isPcRotationActive || isFirstPerson)
            {
                if (Cursor.lockState != CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }
            else
            {
                if (Cursor.lockState != CursorLockMode.None)
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
            }
        }

        // Применение
        targetDistance -= inputZoom * zoomSpeed;
        targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);

        float sensitivityFactor = YG2.envir.isMobile ? 0.5f : 1.0f;

        // Тут мы сразу применяем к currentX/Y через сглаживание в HandleCameraMovement
        // Но для вращения нам нужны целевые углы. 
        // В твоем старом коде были targetX/targetY. Давай их вернем локально:

        currentX += inputX * mouseSensitivity * 0.1f * sensitivityFactor;
        currentY -= inputY * mouseSensitivity * 0.1f * sensitivityFactor;
        currentY = Mathf.Clamp(currentY, yMinLimit, yMaxLimit);
    }

    void HandleCameraMovement()
    {
        // Сглаживание вращения
        // (В упрощенной версии выше я убрал SmoothDamp для вращения, чтобы не плодить переменные,
        // но если нужно именно плавное вращение как раньше - верни targetX/targetY логику)

        // Зум
        currentSmoothedDistance = Mathf.SmoothDamp(currentSmoothedDistance, targetDistance, ref zoomVelocity, zoomSmoothTime);

        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 pivotPosition = player.position + targetOffset;
        Vector3 direction = rotation * Vector3.back;

        // Коллизия
        actualDistance = currentSmoothedDistance;
        RaycastHit hit;

        // Важно: direction * currentSmoothedDistance
        if (Physics.SphereCast(pivotPosition, collisionRadius, direction, out hit, currentSmoothedDistance, collisionLayers))
        {
            actualDistance = hit.distance;
            if (actualDistance < collisionBuffer) actualDistance = 0;
        }

        transform.rotation = rotation;
        transform.position = pivotPosition + direction * actualDistance;

        CheckFirstPersonView();
    }

    void CheckFirstPersonView()
    {
        if (isPlayerDead) return;

        bool shouldBeFirstPerson = actualDistance < firstPersonThreshold;

        if (shouldBeFirstPerson != isFirstPerson)
        {
            isFirstPerson = shouldBeFirstPerson;
            if (playerRenderers != null)
            {
                foreach (var r in playerRenderers)
                {
                    if (r) r.enabled = !isFirstPerson;
                }
            }
        }
    }

    // Метод для обновления ссылок на модель (вызывается при смене скина)
    public void RefreshRenderers()
    {
        if (player != null)
        {
            // Находим все рендеры заново
            playerRenderers = player.GetComponentsInChildren<Renderer>();

            // Сразу применяем текущее состояние видимости
            foreach (var r in playerRenderers)
            {
                if (r != null) r.enabled = !isFirstPerson;
            }
        }

    }
}