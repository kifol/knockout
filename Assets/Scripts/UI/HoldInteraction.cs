//using UnityEngine;
//using UnityEngine.InputSystem; // Для New Input System
//using UnityEngine.UI;
//using YG;

//public class HoldInteraction : MonoBehaviour
//{
//    [Header("Настройки")]
//    public float holdDuration = 1.0f; // Сколько секунд держать кнопку
//    public float pickupDistance = 3.0f; // Дистанция, на которой появляется кнопка

//    [Header("UI Ссылки")]
//    public GameObject canvasObject; // Ссылка на InteractionCanvas
//    public Image fillImage;         // Ссылка на FillImage (зеленый круг)

//    private MoneyItem moneyItem;
//    private Transform playerTransform;
//    private float currentHoldTime = 0f;
//    private bool isPlayerClose = false;

//    void Start()
//    {
//        moneyItem = GetComponent<MoneyItem>();

//        // Находим игрока по тегу
//        GameObject player = GameObject.FindGameObjectWithTag("Player");
//        if (player != null) playerTransform = player.transform;

//        // Прячем UI на старте
//        if (canvasObject != null) canvasObject.SetActive(false);
//    }

//    void Update()
//    {
//        // Если предмет уже подобран или поставлен на базу - выключаем всё
//        if (moneyItem.isPickedUp || moneyItem.isPlaced)
//        {

//            if (canvasObject.activeSelf) canvasObject.SetActive(false);

//            return;
//        }

//        CheckDistance();

//        if (isPlayerClose)
//        {
//            ProcessInput();
//        }
//    }

//    void CheckDistance()
//    {
//        if (playerTransform == null) return;

//        float distance = Vector3.Distance(transform.position, playerTransform.position);
//        bool currentlyClose = distance <= pickupDistance;

//        // Если состояние изменилось (подошли или отошли)
//        if (currentlyClose != isPlayerClose)
//        {
//            isPlayerClose = currentlyClose;

//            // Если мобилка -> Выключаем кнопку на экране
//            if (YG2.envir.isMobile && MobileInputController.Instance != null)
//            {
//                MobileInputController.Instance.ShowInteractButton(isPlayerClose);
//                // Сбрасываем прогресс при отходе
//                if (!isPlayerClose) ResetProgress();
//            }
//            // Если ПК -> Показываем старый Canvas над головой
//            else if (canvasObject != null)
//            {
//                canvasObject.SetActive(isPlayerClose);
//                // Сбрасываем прогресс при отходе
//                if (!isPlayerClose) ResetProgress();
//            }


//        }
//    }

//    void ProcessInput()
//    {
//        bool isPressed = false;

//        if (YG2.envir.isMobile && MobileInputController.Instance != null)
//        {
//            // Читаем нажатие кнопки с экрана
//            isPressed = MobileInputController.Instance.isInteractPressed;
//        }
//        else if (Keyboard.current != null)
//        {
//            isPressed = Keyboard.current.eKey.isPressed;
//        }

//        // Проверяем нажатие E (New Input System)
//        if (isPressed)
//        {
//            // Увеличиваем таймер
//            currentHoldTime += Time.deltaTime;

//            // Обновляем кружок
//            if (fillImage != null)
//            {
//                fillImage.fillAmount = currentHoldTime / holdDuration;
//            }

//            // Если заполнили полностью
//            if (currentHoldTime >= holdDuration)
//            {
//                CompleteInteraction();
//            }
//        }
//        else
//        {
//            // Если отпустили кнопку - прогресс падает (или мгновенно сбрасывается)
//            if (currentHoldTime > 0)
//            {
//                // Вариант 1: Мгновенный сброс
//                // ResetProgress();

//                // Вариант 2: Плавное убывание (красивее)
//                currentHoldTime -= Time.deltaTime * 2;
//                if (fillImage != null) fillImage.fillAmount = currentHoldTime / holdDuration;
//            }
//        }
//    }

//    void ResetProgress()
//    {
//        currentHoldTime = 0;
//        if (fillImage != null) fillImage.fillAmount = 0;
//    }

//    void CompleteInteraction()
//    {
//        // Вызываем метод подбора из скрипта Игрока
//        // Нам нужно найти скрипт PlayerInteraction на игроке

//        var playerScript = playerTransform.GetComponent<PlayerInteraction>();
//        if (playerScript != null)
//        {
//            // Напрямую заставляем игрока взять ЭТОТ предмет
//            playerScript.ForcePickup(moneyItem);
//        }
//        // Если мобилка -> Выключаем кнопку на экране
//        if (YG2.envir.isMobile && MobileInputController.Instance != null)
//        {
//            MobileInputController.Instance.isInteractPressed = false;
//            MobileInputController.Instance.ShowInteractButton(false);
//        }
//        ResetProgress();
//        // UI выключится сам в следующем кадре из-за проверки if (moneyItem.isPickedUp)
//    }
//}