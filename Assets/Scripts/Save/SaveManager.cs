using UnityEngine;
using YG;
using System.Collections.Generic;

public class SaveManager : MonoBehaviour
{
    [Header("База всех Скинов")]
    public SkinPartData[] allSkinsDatabase; // Сюда перетащить ВСЕ файлы SkinPartData

    [Header("Ссылки")]
    public PlayerMovement player;
    //public BaseController playerBase; // Ссылка на базу ИГРОКА (Base[0])

    //[Header("База всех предметов")]
    //// Сюда перетащите ВСЕ ваши ScriptableObject (ItemData), чтобы мы могли найти их по имени
    //public ItemData[] allItemsDatabase;

    //[Header("Магазин")]
    //public SpeedShopUI speedShop; // <--- ССЫЛКА НА МАГАЗИН


    private void OnEnable() => YG2.onGetSDKData += LoadGame;
    private void OnDisable() => YG2.onGetSDKData -= LoadGame;


    void Start()
    {
        // Если плагин уже загрузился до старта сцены
        if (YG2.isSDKEnabled)
        {
            LoadGame();
        }
    }

    // --- МЕТОД СОХРАНЕНИЯ ---
    public void SaveGame()
    {
        //if (player == null || playerBase == null) return;
        if (player == null) return;

        // 1. Сохраняем статы игрока
        YG2.saves.money = player.coins;
        YG2.saves.speed = player.moveSpeed;
        //YG2.saves.rebirths = player.rebirthCount;
        //YG2.saves.baseLevel = playerBase.currentLevel;


        // 2. Сохраняем базу
        YG2.saves.baseSlots.Clear(); // Очищаем старый список

        //// Проходимся по всем физическим слотам базы игрока
        //for (int i = 0; i < playerBase.slots.Count; i++)
        //{
        //    var slot = playerBase.slots[i];

        //    // Если в слоте что-то стоит
        //    if (slot.installedItem != null)
        //    {
        //        SlotSaveData data = new SlotSaveData();

        //        data.slotIndex = i; // Запоминаем номер места

        //        // Используем английское имя как ID (оно должно быть уникальным!)
        //        data.itemID = slot.installedItem.data.itemNameEN;

        //        data.level = slot.installedItem.level;

        //        // Нам нужно получить накопленные деньги из слота. 
        //        // (Вам придется сделать переменную accumulatedMoney в BaseSlot публичной, если она private)
        //        data.storedMoney = slot.GetAccumulatedMoney();

        //        YG2.saves.baseSlots.Add(data);
        //    }
        //}


        // 3. Отправляем в облако
        YG2.SaveProgress();

        // --- ДОБАВЛЯЕМ ОТПРАВКУ В ЛИДЕРБОРД ---
        // Превращаем float в int, так как лидерборды любят целые числа
        //int recordScore = Mathf.RoundToInt(player.moveSpeed);

        // "SpeedTop" - это техническое имя из консоли Яндекса
        //YG2.SetLeaderboard("SpeedTop", recordScore);
        // --------------------------------------

        Debug.Log($"Игра сохранена.");
    }

    // --- МЕТОД ЗАГРУЗКИ ---
    public void LoadGame()
    {
        //if (player == null || playerBase == null) return;
        if (player == null) return;

        // 1. Загружаем статы
        player.coins = YG2.saves.money;
        player.moveSpeed = YG2.saves.speed;
        //player.rebirthCount = YG2.saves.rebirths;
        //playerBase.LoadLevel(YG2.saves.baseLevel);


        // Если скорость при загрузке 0 (баг), ставим дефолт
        if (player.moveSpeed < 5f) player.moveSpeed = 20f;

        //// 2. Загружаем базу
        //// Сначала очищаем базу (если вдруг там что-то стояло по умолчанию)
        //foreach (var slot in playerBase.slots)
        //{
        //    slot.ClearSlot();
        //}

        //// Читаем список из сохранения
        //foreach (var data in YG2.saves.baseSlots)
        //{
        //    // Защита: есть ли такой слот физически?
        //    if (data.slotIndex < playerBase.slots.Count)
        //    {
        //        BaseSlot targetSlot = playerBase.slots[data.slotIndex];

        //        // Ищем ItemData по имени (ID)
        //        ItemData itemData = FindItemDataByID(data.itemID);

        //        if (itemData != null)
        //        {
        //            // Создаем контейнер
        //            // Нам нужна ссылка на префаб контейнера. 
        //            // Можно взять его из ItemSpawner или добавить переменную в этот скрипт.
        //            GameObject containerPrefab = FindFirstObjectByType<ItemSpawner>().containerPrefab;

        //            GameObject newItemObj = Instantiate(containerPrefab);
        //            MoneyItem moneyItem = newItemObj.GetComponent<MoneyItem>();

        //            // Настраиваем предмет
        //            moneyItem.Setup(itemData, data.level);

        //            // Ставим в слот
        //            targetSlot.PlaceItem(moneyItem);

        //            // Восстанавливаем накопленные деньги
        //            targetSlot.SetAccumulatedMoney(data.storedMoney);
        //        }
        //    }
        //}

        //if (speedShop != null)
        //{
        //    speedShop.LoadPrice(YG2.saves.speed);
        //}

        // Находим скрипт внешности
        var appearance = player.GetComponent<PlayerAppearance>();

        // Ищем в базе данных (allItemsDatabase - тут должны лежать и скины тоже!)
        // Или сделай отдельный массив public SkinPartData[] allSkinsDatabase; в SaveManager

        SkinPartData genderSkin = FindSkinByID(YG2.saves.currentGenderID);
        if (genderSkin) appearance.ApplySkin(genderSkin);

        SkinPartData matSkin = FindSkinByID(YG2.saves.currentMatID);
        if (matSkin) appearance.ApplySkin(matSkin);

        SkinPartData hairSkin = FindSkinByID(YG2.saves.currentHairID);
        if (hairSkin) appearance.ApplySkin(hairSkin);


    }

    //// Поиск карточки товара по имени
    //private ItemData FindItemDataByID(string id)
    //{
    //    foreach (var item in allItemsDatabase)
    //    {
    //        if (item.itemNameEN == id) return item;
    //    }
    //    return null;
    //}

    // Автосохранение при выходе или сворачивании
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus) SaveGame();
    }

    void OnApplicationQuit()
    {
        SaveGame();
    }

    private SkinPartData FindSkinByID(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;

        foreach (var skin in allSkinsDatabase)
        {
            if (skin.id == id)
            {
                return skin;
            }
        }
        return null; // Если скин не найден
    }

}