//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;
//using YG; // Для проверки языка

//public class RebirthUI : MonoBehaviour
//{
//    [Header("Ссылки")]
//    public GameObject rebirthWindow; // Сама панель
//    public PlayerMovement player;

//    [Header("Элементы Интерфейса")]
//    public TextMeshProUGUI multiplierText; // "Множитель: 1.5x"
//    public TextMeshProUGUI multiplierText1; // "Множитель: 1.5x"

//    public TextMeshProUGUI currentRText; 
//    public TextMeshProUGUI currentRText1; 


//    public TextMeshProUGUI costText;       // "Нужна скорость: 40"
//    public TextMeshProUGUI buttonText;     // Текст на кнопке "Переродиться"
//    public Button rebirthButton;           // Сама кнопка
//    public Image progressBar;              // Круг или полоска прогресса

//    public SpeedShopUI speedShop; // <--- ССЫЛКА НА МАГАЗИН


//    void Start()
//    {
//        // Автопоиск игрока
//        if (player == null) player = FindFirstObjectByType<PlayerMovement>();

//        // Скрываем окно на старте
//        if (rebirthWindow != null) rebirthWindow.SetActive(false);
//    }

//    void Update()
//    {
//        // Обновляем данные только если окно открыто
//        if (rebirthWindow != null && rebirthWindow.activeSelf)
//        {
//            UpdateUI();
//        }
//    }

//    // Метод для кнопки открытия/закрытия окна
//    public void ToggleWindow()
//    {
//        bool isActive = !rebirthWindow.activeSelf;
//        rebirthWindow.SetActive(isActive);

//        // Показываем/скрываем курсор для ПК
//        if (!YG2.envir.isMobile)
//        {
//            Cursor.lockState = isActive ? CursorLockMode.None : CursorLockMode.Locked;
//            Cursor.visible = isActive;
//        }
//    }

//    void UpdateUI()
//    {
//        if (player == null) return;

//        float currentSpeed = player.moveSpeed;
//        float cost = player.GetNextRebirthCost();
//        float currentMult = player.GetRebirthMultiplier();
//        float nextMult = currentMult + 0.5f;
        

//        // 1. Тексты
//        bool isRu = YG2.lang == "ru";

//        multiplierText.text = isRu
//            ? $"<color=yellow>{currentMult:F1}x Денег</color>"
//            : $"<color=yellow>{currentMult:F1}x Money</color>";
//        multiplierText1.text = isRu
//            ? $"<color=green>{nextMult:F1}x Денег</color>"
//            : $"<color=green>{nextMult:F1}x Money</color>";

//        currentRText.text = isRu
//            ? $"<color=yellow>Перерождение {player.rebirthCount:F0}</color>"
//            : $"<color=yellow>Rebirth {player.rebirthCount:F0}</color>";

//        currentRText1.text = isRu
//            ? $"<color=green>Перерождение {player.rebirthCount + 1:F0}</color>"
//            : $"<color=green>Rebirth {player.rebirthCount:F0}</color>";


//        costText.text = isRu
//            ? $"Скорость: {currentSpeed:F0} / {cost}"
//            : $"Speed: {currentSpeed:F0} / {cost}";

//        // 2. Прогресс бар (0..1)
//        if (progressBar != null)
//        {
//            // Защита от деления на ноль, хотя cost всегда > 40
//            float progress = Mathf.Clamp01(currentSpeed / cost);
//            progressBar.fillAmount = progress;
//        }

//        // 3. Кнопка (Активна только если хватает скорости)
//        if (currentSpeed >= cost)
//        {
//            rebirthButton.interactable = true;
//            buttonText.text = isRu ? "ПЕРЕРОДИТЬСЯ" : "REBIRTH";
//        }
//        else
//        {
//            rebirthButton.interactable = false;
//            buttonText.text = isRu ? "НЕДОСТАТОЧНО СКОРОСТИ" : "NEED MORE SPEED";
//        }
//    }

//    // Метод для кнопки "Переродиться"
//    public void OnClickRebirth()
//    {
//        player.DoRebirth();
//        speedShop.LoadPrice(player.moveSpeed);

//        ToggleWindow(); // Закрываем окно после успеха
//    }
//}