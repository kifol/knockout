using UnityEngine;
using UnityEngine.InputSystem;
using YG;
using Mirror; // 1. Подключаем Mirror


[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : NetworkBehaviour  //2. Наследуемся от NetworkBehaviour

{
    [Header("Настройки Скорости")]
    public float moveSpeed = 20f;
    public float speedDivisor = 4f;

    [Header("Физика Прыжка")]
    [Tooltip("Если включено: В воздухе ты управляешь так же четко, как на земле (как в Roblox). Скорость не теряется.")]
    public bool robloxAirMode = true;

    [Tooltip("Если Roblox Mode выключен: Насколько сильно можно подруливать в полёте (2 = тяжело, 10 = легко)")]
    public float airControl = 2f;

    //[Header("Прогресс")]
    //public int rebirthCount = 0; // Текущее кол-во перерождений


    // --- Остальные переменные ---
    public bool isSlowMode = false;
    private float slowModeBaseSpeed = 20f;
    public float rotationSpeed = 15f; // Чуть увеличил для отзывчивости
    public double coins = 100;

    [Header("Гравитация (Важно для больших скоростей)")]
    public float jumpHeight = 4f;
    public float gravity = -40f; // Увеличил, чтобы прыжок был быстрым
    public float fallMultiplier = 2f;

    [Header("Проверки")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Анимация")]
    public float animationSmoothTime = 0.05f; // Сделал резче

    private CharacterController controller;
    private Animator animator;

    private Vector3 velocityY;
    private Vector3 velocityXZ;

    private bool isGrounded;
    private Transform cameraTransform;
    private float currentAnimationSpeed;
    private float animationVelocity;
    private float startDisplaySpeed;
    private CapsuleCollider wallCollider;
    private NetworkAnimator networkAnimator;



    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        cameraTransform = Camera.main.transform;
        wallCollider = GetComponent<CapsuleCollider>(); // Находим нашу новую капсулу
        networkAnimator = GetComponent<NetworkAnimator>();

        startDisplaySpeed = 20f;
    }


    public override void OnStartLocalPlayer()
    {
        if (controller == null) controller = GetComponent<CharacterController>();

        Debug.Log("Это мой персонаж - ВКЛЮЧАЮ контроллер");
        controller.enabled = true;

        // 1. Ищем камеру на сцене (по тегу MainCamera)
        Camera mainCam = Camera.main;

        if (mainCam != null)
        {
            // 2. Пробуем получить наш скрипт ThirdPersonCamera
            ThirdPersonCamera tpc = mainCam.GetComponent<ThirdPersonCamera>();

            if (tpc != null)
            {
                // 3. Говорим камере: "Я - твой хозяин, следи за мной"
                tpc.SetTarget(this.transform);

                // Сохраняем ссылку на трансформ камеры для управления движением (Forward/Right)
                cameraTransform = mainCam.transform;
            }
            else
            {
                Debug.LogError("На Main Camera нет скрипта ThirdPersonCamera!");
            }
        }
        else
        {
            Debug.LogError("На сцене нет камеры с тегом MainCamera!");
        }

        startDisplaySpeed = 20f;

        // Это гарантирует, что CharacterController включен только у ТЕБЯ
        // А у призраков (других игроков) он не будет мешать Mirror-у двигать их
        base.OnStartLocalPlayer();
        SetupColliders();


    }

    // Этот метод вызывается Mirror-ом, когда объект появляется на клиенте
    public override void OnStartClient()
    {
        base.OnStartClient();

        SetupColliders();

    }

    void SetupColliders()
    {
        // Проверка на всякий случай, если компоненты еще не нашлись
        if (controller == null) controller = GetComponent<CharacterController>();
        if (wallCollider == null) wallCollider = GetComponent<CapsuleCollider>();

        if (isLocalPlayer)
        {
            // ЭТО Я:
            // Мне нужен Контроллер, чтобы ходить.
            // Капсула мне не нужна (она может мешать контроллеру или вызывать дрожание).
            if (controller != null) controller.enabled = true;
            if (wallCollider != null) wallCollider.enabled = false;
        }
        else
        {
            // 1. Выключаем CharacterController, чтобы он не пытался "падать" или "упираться"
            // Mirror сам будет двигать трансформ сквозь стены, если надо.
            var cc = GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            // 2. Выключаем Rigidbody (если есть), делаем его Kinematic
            var rb = GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            // 3. (Важно) Включаем простой коллайдер, чтобы в игрока можно было врезаться
            // Но сам он двигаться по физике не должен!
            var cap = GetComponent<CapsuleCollider>();
            if (cap != null) cap.enabled = true;
        }
    }




    void Update()
    {
        if (!isLocalPlayer) return;

        HandleMovement();
        HandleAnimation(); // Анимацию обрабатываем отдельно

        //// 3. Проверка: "Это мой персонаж?"
        //if (!isLocalPlayer) return;

        //// 1. Проверка земли
        //if (groundCheck != null) isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        //else isGrounded = controller.isGrounded;

        //if (isGrounded && velocityY.y < 0) velocityY.y = -2f;

        //// 2. Ввод
        //float inputX = 0; float inputZ = 0;

        //if (YG2.envir.isMobile && MobileInputController.Instance != null)
        //{
        //    // Читаем данные с экранного джойстика
        //    inputX = MobileInputController.Instance.moveInput.x;
        //    inputZ = MobileInputController.Instance.moveInput.y;

        //    //// Кнопка прыжка с экрана
        //    //if (MobileInputController.Instance.isJumpPressed) isJump = true;
        //}
        //else
        //{
        //    if (Keyboard.current != null)
        //    {
        //        if (Keyboard.current.wKey.isPressed) inputZ += 1;
        //        if (Keyboard.current.sKey.isPressed) inputZ -= 1;
        //        if (Keyboard.current.aKey.isPressed) inputX -= 1;
        //        if (Keyboard.current.dKey.isPressed) inputX += 1;
        //    }
        //}

        //Vector3 forward = cameraTransform.forward; Vector3 right = cameraTransform.right;
        //forward.y = 0f; right.y = 0f;
        //forward.Normalize(); right.Normalize();
        //Vector3 inputDir = forward * inputZ + right * inputX;

        //// 3. Выбор скорости
        //float speedToUse = isSlowMode ? slowModeBaseSpeed : moveSpeed;
        //float realPhysicsSpeed = speedToUse / speedDivisor;

        //// --- ГЛАВНАЯ ЛОГИКА ДВИЖЕНИЯ ---

        //Vector3 targetMoveVector = inputDir * realPhysicsSpeed;

        //// Условие: Если мы на земле ИЛИ включен режим Роблокса
        //if (isGrounded || robloxAirMode)
        //{
        //    // Мгновенное применение скорости (без тормозов)
        //    velocityXZ = targetMoveVector;
        //}
        //else
        //{
        //    // Старый режим (с инерцией), если галочка снята
        //    velocityXZ = Vector3.Lerp(velocityXZ, targetMoveVector, airControl * Time.deltaTime);
        //}

        //// Применяем движение
        //controller.Move(velocityXZ * Time.deltaTime);

        //// Поворот модели
        //if (inputDir.magnitude >= 0.1f)
        //{
        //    Quaternion targetRotation = Quaternion.LookRotation(inputDir);
        //    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        //}

        //// 4. Анимация
        //float currentSpeedMagnitude = new Vector3(velocityXZ.x, 0, velocityXZ.z).magnitude;
        //float targetAnimValue = (currentSpeedMagnitude > 0.1f) ? 1f : 0f;

        //currentAnimationSpeed = Mathf.SmoothDamp(currentAnimationSpeed, targetAnimValue, ref animationVelocity, animationSmoothTime);

        //if (animator != null)
        //{
        //    animator.SetFloat("Speed", currentAnimationSpeed);
        //    animator.SetBool("IsGrounded", isGrounded);

        //    // --- ИСПРАВЛЕНИЕ ЗДЕСЬ ---
        //    float animSpeedMultiplier = 1f;

        //    if (isGrounded)
        //    {
        //        // НА ЗЕМЛЕ: Скорость зависит от бега (как раньше)
        //        if (currentSpeedMagnitude > 0.1f)
        //        {
        //            animSpeedMultiplier = speedToUse / startDisplaySpeed;
        //        }
        //    }
        //    else
        //    {
        //        // В ВОЗДУХЕ: Анимация прыжка должна быть быстрой и четкой!
        //        // Ставим 1.5 или 2, чтобы анимация успевала проиграться за время короткого прыжка
        //        animSpeedMultiplier = 1.5f;
        //    }

        //    animator.speed = animSpeedMultiplier;
        //    // -------------------------
        //}

        //// 5. Прыжок
        //bool jumpInput = false;

        //// А. Проверка ПК (Space)
        //if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        //{
        //    jumpInput = true;
        //}

        //// Б. Проверка Телефона (Кнопка на экране)
        //// Проверяем, есть ли контроллер и нажата ли кнопка
        //if (YG2.envir.isMobile && MobileInputController.Instance != null)
        //{
        //    if (MobileInputController.Instance.isJumpPressed)
        //    {
        //        jumpInput = true;
        //    }
        //}

        //// В. Выполнение прыжка
        //if (jumpInput && isGrounded)
        //{
        //    velocityY.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        //    if (animator != null) animator.SetTrigger("Jump");

        //    // Если вы хотите, чтобы на телефоне нельзя было "зажать" прыжок для распрыжки,
        //    // а нужно было нажимать каждый раз заново, раскомментируйте строку ниже:
        //    // if (YG2.envir.isMobile) MobileInputController.Instance.isJumpPressed = false;
        //}

        //// 6. Гравитация
        //if (velocityY.y < 0 && !isGrounded) velocityY.y += gravity * fallMultiplier * Time.deltaTime;
        //else velocityY.y += gravity * Time.deltaTime;

        //controller.Move(velocityY * Time.deltaTime);
    }

    void HandleMovement()
    {
        // 1. Проверка земли
        if (groundCheck != null) isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        else isGrounded = controller.isGrounded;

        if (isGrounded && velocityY.y < 0) velocityY.y = -2f;

        // 2. Ввод
        float inputX = 0; float inputZ = 0;

        if (YG2.envir.isMobile && MobileInputController.Instance != null)
        {
            inputX = MobileInputController.Instance.moveInput.x;
            inputZ = MobileInputController.Instance.moveInput.y;
        }
        else
        {
            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.isPressed) inputZ += 1;
                if (Keyboard.current.sKey.isPressed) inputZ -= 1;
                if (Keyboard.current.aKey.isPressed) inputX -= 1;
                if (Keyboard.current.dKey.isPressed) inputX += 1;
            }
        }

        // [MIRROR] Важно: если камера не привязалась, будет ошибка. Добавим проверку.
        if (cameraTransform == null) return;

        Vector3 forward = cameraTransform.forward; Vector3 right = cameraTransform.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();
        Vector3 inputDir = forward * inputZ + right * inputX;

        // 3. Выбор скорости
        float speedToUse = isSlowMode ? slowModeBaseSpeed : moveSpeed;
        float realPhysicsSpeed = speedToUse / speedDivisor;

        Vector3 targetMoveVector = inputDir * realPhysicsSpeed;

        if (isGrounded || robloxAirMode)
        {
            velocityXZ = targetMoveVector;
        }
        else
        {
            velocityXZ = Vector3.Lerp(velocityXZ, targetMoveVector, airControl * Time.deltaTime);
        }

        controller.Move(velocityXZ * Time.deltaTime);

        if (inputDir.magnitude >= 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(inputDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // 5. Прыжок
        bool jumpInput = false;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) jumpInput = true;

        if (YG2.envir.isMobile && MobileInputController.Instance != null)
        {
            if (MobileInputController.Instance.isJumpPressed) jumpInput = true;
        }

        if (jumpInput && isGrounded)
        {
            velocityY.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            // Если есть сетевой аниматор — используем его, чтобы увидели ВСЕ
            if (networkAnimator != null)
            {
                networkAnimator.SetTrigger("Jump");
            }
            // Если вдруг сетевого нет, используем обычный (резерв)
            else if (animator != null)
            {
                animator.SetTrigger("Jump");
            }

        }

        // 6. Гравитация
        if (velocityY.y < 0 && !isGrounded) velocityY.y += gravity * fallMultiplier * Time.deltaTime;
        else velocityY.y += gravity * Time.deltaTime;

        controller.Move(velocityY * Time.deltaTime);
    }

    void HandleAnimation()
    {
        // Вынес логику анимации в отдельный блок для чистоты
        float currentSpeedMagnitude = new Vector3(velocityXZ.x, 0, velocityXZ.z).magnitude;
        float targetAnimValue = (currentSpeedMagnitude > 0.1f) ? 1f : 0f;

        currentAnimationSpeed = Mathf.SmoothDamp(currentAnimationSpeed, targetAnimValue, ref animationVelocity, animationSmoothTime);

        if (animator != null)
        {
            animator.SetFloat("Speed", currentAnimationSpeed);
            animator.SetBool("IsGrounded", isGrounded);

            float speedToUse = isSlowMode ? slowModeBaseSpeed : moveSpeed;
            float animSpeedMultiplier = 1f;

            if (isGrounded)
            {
                if (currentSpeedMagnitude > 0.1f)
                {
                    animSpeedMultiplier = speedToUse / 20f; // Вернул хардкод 20f для простоты примера
                }
            }
            else
            {
                animSpeedMultiplier = 1.5f;
            }

            animator.speed = animSpeedMultiplier;
        }
    }

    public void AddSpeed(float amount) { moveSpeed += amount; }
    public void SetSlowMode(bool active) { isSlowMode = active; }
    public void DivideSpeedBy4() { moveSpeed = moveSpeed / 4f; if (moveSpeed < 10f) moveSpeed = 10f; }

    //// --- МЕТОДЫ ДЛЯ ПЕРЕРОЖДЕНИЯ ---

    //// 1. Получить текущий множитель дохода
    //// 0 реб = 1x, 1 реб = 1.5x, 2 реб = 2.0x
    //public float GetRebirthMultiplier()
    //{
    //    return 1.0f + (rebirthCount * 0.5f);
    //}

    //// 2. Получить стоимость следующего перерождения (в Скорости)
    //// 0->1 стоит 40. 1->2 стоит 50.
    //public float GetNextRebirthCost()
    //{
    //    return 40f + (rebirthCount * 10f);
    //}

    //// 3. Совершить перерождение
    //public void DoRebirth()
    //{
    //    float cost = GetNextRebirthCost();

    //    if (moveSpeed >= cost)
    //    {
    //        // Увеличиваем счетчик
    //        rebirthCount++;

    //        // Сбрасываем скорость до 18 (как вы просили)
    //        moveSpeed = 18f;

    //        // Обновляем доход на всех существующих предметах
    //        UpdateAllItemsIncome();

    //        // Сохраняем прогресс (через SaveManager, если есть ссылка, или автосейв сработает позже)
    //        // Но лучше вызвать сохранение сразу:
    //        SaveManager saver = FindFirstObjectByType<SaveManager>();
    //        if (saver != null) saver.SaveGame();

    //        Debug.Log($"Перерождение #{rebirthCount}! Множитель теперь: {GetRebirthMultiplier()}x");
    //    }
    //}

    //// Метод, чтобы обновить цифры на всех майнерах в игре
    //private void UpdateAllItemsIncome()
    //{
    //    MoneyItem[] items = FindObjectsByType<MoneyItem>(FindObjectsSortMode.None);
    //    foreach (var item in items)
    //    {
    //        item.RecalculateStats(); // Пересчитать доход с новым множителем
    //    }
    //}

}