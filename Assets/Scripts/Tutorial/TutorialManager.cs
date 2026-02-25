//using UnityEngine;
//using YG; // Для сохранений

//public class TutorialManager : MonoBehaviour
//{
//    public enum TutorialState { FindItem, CarryToBase, CollectMoney, GoToShop, Completed }

//    [Header("Статус")]
//    public TutorialState currentState = TutorialState.FindItem;

//    [Header("Ссылки")]
//    public PathVisualizer pathVisualizer;

//    public PlayerInteraction playerInteraction; // Чтобы знать, что в руках
//    public BaseController playerBase;          // Чтобы знать, куда нести
//    public Transform speedShop;                // Магазин скорости

//    [Header("Настройки")]
//    public float shopDistanceCheck = 5f; // Как близко подойти к магазину

//    // Технические
//    private MoneyItem currentTargetItem;
//    private BaseSlot targetSlot;
//    private Transform moneyPad;

//    void Start()
//    {
//        //Если обучение уже пройдено -выключаем этот скрипт и стрелку
//        if (YG2.saves.tutorialCompleted)
//        {
//            DisableTutorial();
//            return;
//        }

//        // Находим нужные объекты
//        if (playerBase == null)
//        {
//            // Ищем базу игрока через GameManager или тег
//            // Предположим, что GameManager уже назначил isPlayerBase = true
//            var bases = FindObjectsByType<BaseController>(FindObjectsSortMode.None);
//            foreach (var b in bases) if (b.isPlayerBase) playerBase = b;
//        }

//        // Находим площадку сбора денег (GetMoney) на базе игрока
//        if (playerBase != null)
//        {
//            var pad = playerBase.GetComponentInChildren<GetMoney>();
//            if (pad != null) moneyPad = pad.transform;
//            targetSlot = playerBase.slots[0]; // Первый слот
//        }
//    }

//    void Update()
//    {
//        if (currentState == TutorialState.Completed) return;

//        switch (currentState)
//        {
//            // ЭТАП 1: Найти предмет
//            case TutorialState.FindItem:
//                HandleFindItem();
//                break;

//            // ЭТАП 2: Отнести на базу
//            case TutorialState.CarryToBase:
//                HandleCarryToBase();
//                break;

//            // ЭТАП 3: Забрать деньги
//            case TutorialState.CollectMoney:
//                HandleCollectMoney();
//                break;

//            // ЭТАП 4: Идти в магазин
//            case TutorialState.GoToShop:
//                HandleGoToShop();
//                break;
//        }
//    }

//    // --- ЛОГИКА ЭТАПОВ ---

//    void HandleFindItem()
//    {
//        // Защита: Если ссылки на игрока или линию не назначены в Инспекторе - выходим
//        if (playerInteraction == null || pathVisualizer == null) return;

//        // 1. Если игрок УЖЕ взял предмет (даже если мы не успели показать стрелку)
//        if (playerInteraction.currentItem != null)
//        {
//            AdvanceState(TutorialState.CarryToBase);
//            return;
//        }

//        // 2. Если текущей цели нет (или она исчезла) - ищем новую
//        if (currentTargetItem == null)
//        {
//            FindNearestItem();
//        }

//        // 3. Установка цели для стрелок
//        if (currentTargetItem != null)
//        {
//            // Предмет есть — показываем путь
//            pathVisualizer.gameObject.SetActive(true);
//            pathVisualizer.target = currentTargetItem.transform;
//        }
//        else
//        {
//            // Предмета НЕТ (спавнер еще думает) — выключаем стрелки и ждем
//            pathVisualizer.gameObject.SetActive(false);

//            // Можно попробовать поискать снова в следующем кадре
//            // (FindNearestItem вызовется сам в следующем Update, так как currentTargetItem == null)
//        }
//    }


//    void HandleCarryToBase()
//    {
//        // Если игрок выкинул предмет - возвращаемся на шаг назад
//        if (playerInteraction.currentItem == null && targetSlot.installedItem == null)
//        {
//            bool found = false;
//            foreach (var slot in playerBase.slots)
//            {
//                if (slot.installedItem != null)
//                {
//                    found = true;
//                    targetSlot = slot;
//                    var pad = slot.GetComponentInChildren<GetMoney>();
//                    if (pad != null) moneyPad = pad.transform;
//                }
//            }

//            if (!found)
//            {
//                currentState = TutorialState.FindItem;
//                return;
//            }
            
//        }

//        // Если предмет установлен в слот
//        if (targetSlot.installedItem != null)
//        {
//            AdvanceState(TutorialState.CollectMoney);
//            return;
//        }

//        // Стрелка на слот
//        pathVisualizer.target = targetSlot.transform;
//    }

//    void HandleCollectMoney()
//    {
//        // Проверяем, забрал ли игрок деньги
//        // Можно проверить balance игрока, но проще: если на плите 0 денег
//        // Или просто вести к плите
//        pathVisualizer.target = moneyPad;

//        float dist = Vector3.Distance(playerInteraction.transform.position, moneyPad.position);
//        if (dist < 2f) // Если подошел к плите
//        {
//            AdvanceState(TutorialState.GoToShop);
//        }
//    }

//    void HandleGoToShop()
//    {
//        pathVisualizer.target = speedShop;

//        float dist = Vector3.Distance(playerInteraction.transform.position, speedShop.position);
//        if (dist < shopDistanceCheck)
//        {
//            CompleteTutorial();
//        }
//    }

//    // --- ВСПОМОГАТЕЛЬНЫЕ ---

//    void FindNearestItem()
//    {
//        MoneyItem[] items = FindObjectsByType<MoneyItem>(FindObjectsSortMode.None);

//        // Если предметов вообще нет на сцене - выходим, искать нечего
//        if (items == null || items.Length == 0)
//        {
//            currentTargetItem = null;
//            return;
//        }

//        float minDst = Mathf.Infinity;
//        MoneyItem nearest = null;

//        foreach (var item in items)
//        {
//            if (!item.isPickedUp && !item.isPlaced)
//            {
//                float d = Vector3.Distance(playerInteraction.transform.position, item.transform.position);
//                if (d < minDst)
//                {
//                    minDst = d;
//                    nearest = item;
//                }
//            }
//        }
//        currentTargetItem = nearest;
//    }


//    void AdvanceState(TutorialState newState)
//    {
//        currentState = newState;
//        // Можно добавить звук успеха или эффект
//        Debug.Log("Tutorial Stage: " + newState);
//    }

//    void CompleteTutorial()
//    {
//        currentState = TutorialState.Completed;
//        YG2.saves.tutorialCompleted = true;
//        YG2.SaveProgress();

//        DisableTutorial();
//        Debug.Log("Туториал завершен!");
//    }

//    void DisableTutorial()
//    {
//        if (pathVisualizer != null)
//            pathVisualizer.gameObject.SetActive(false); // Выключаем линию
//        this.enabled = false;

//    }
//}