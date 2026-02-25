//using UnityEngine;
//using YG;
//using TMPro; // Для текста
//using UnityEngine.UI; // Для картинок
//using YG.Utils.LB; // Библиотека лидербордов YG2

//public class LeaderboardDisplay : MonoBehaviour
//{
//    [Header("Настройки")]
//    public string technicalName = "SpeedTop"; // Имя таблицы в консоли
//    public int maxLines = 10; // Сколько игроков показывать
//    public float updateInterval = 60f; // Обновлять раз в минуту

//    [Header("UI Ссылки")]
//    public Transform container; // Объект с VerticalLayoutGroup
//    public GameObject rowPrefab; // Префаб строки

//    private void OnEnable() => YG2.onGetLeaderboard += OnLeaderboardLoaded;
//    private void OnDisable() => YG2.onGetLeaderboard -= OnLeaderboardLoaded;

//    void Start()
//    {
//        // При старте просим загрузить данные
//        UpdateLeaderboard();

//        // Запускаем таймер авто-обновления
//        InvokeRepeating(nameof(UpdateLeaderboard), updateInterval, updateInterval);
//    }

//    void UpdateLeaderboard()
//    {
//        // Запрос к Яндексу: "Дай мне топ игроков"
//        // technicalName, maxQuantity, topShow, userShow, minRank...
//        YG2.GetLeaderboard(technicalName, maxLines, 5, "none");
//    }

//    // Этот метод вызовется сам, когда Яндекс пришлет данные
//    void OnLeaderboardLoaded(LBData data)
//    {
//        // Проверяем, что пришли данные именно нашей таблицы
//        if (data.technoName != technicalName) return;

//        // 1. Очищаем старый список
//        foreach (Transform child in container)
//        {
//            Destroy(child.gameObject);
//        }

//        // 2. Создаем новые строки
//        // entries — это массив игроков, который прислал сервер
//        if (data.entries == null) return;

//        foreach (var entry in data.players) //.entries)
//        {
//            // Создаем строку
//            GameObject newRow = Instantiate(rowPrefab, container);

//            // Находим тексты внутри префаба (по порядку или по имени)
//            // Предполагаем структуру: Row -> [Text Rank, Text Name, Text Score]
//            // Лучше создать отдельный мини-скрипт для Row, но можно и так:

//            TextMeshProUGUI[] texts = newRow.GetComponentsInChildren<TextMeshProUGUI>();

//            if (texts.Length >= 3)
//            {
//                // Ранг (1, 2, 3...)
//                texts[0].text = entry.rank.ToString() + ".";

//                // Имя (если пустое, пишем Anonymous)
//                string playerName = string.IsNullOrEmpty(entry.name) ? "Anonymous" : entry.name;

//                //// Проверка: это мы или нет? (Можно подсветить цветом)
//                //if (entry.isThisUser)
//                //{
//                //    texts[1].text = $"<color=green>{playerName}</color>";
//                //}
//                //else
//                //{
//                    texts[1].text = playerName;
//                //}

//                // Очки (Скорость)
//                // Можно использовать ваш CurrencyUtils.Format, если скорость огромная
//                // texts[2].text = CurrencyUtils.Format(entry.score); 
//                texts[2].text = entry.score.ToString();
//            }
//        }
//    }
//}