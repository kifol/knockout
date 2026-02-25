using System.Collections.Generic; // <--- ДОБАВИТЬ ЭТУ СТРОКУ ОБЯЗАТЕЛЬНО!

namespace YG
{
    public partial class SavesYG
    {
        // --- СТАНДАРТНЫЕ ПЕРЕМЕННЫЕ ---
        //public int idSave;
        public bool isFirstSession = true;
        public string language = "ru";
        public bool feedbackDone;
        public bool promptDone;

        // --- ВАШИ ДАННЫЕ ИГРЫ ---
        public double money = 0;       // Деньги игрока
        public float speed = 20f;   // Скорость игрока (ваша стартовая)

        // Список данных о слотах базы
        public List<SlotSaveData> baseSlots = new List<SlotSaveData>();
        public int rebirths = 0; // Количество перерождений
        public int baseLevel = 0; // Текущий уровень базы
        public bool tutorialCompleted = false; // Прошел ли обучение?

        public List<string> unlockedSkins = new List<string>();

        public string currentGenderID = "gender_male";
        public string currentMatID = "M1";
        public string currentHairID = ""; // Пусто = лысый


    }

    // --- ВСПОМОГАТЕЛЬНЫЙ КЛАСС (Структура одного слота) ---
    [System.Serializable]
    public class SlotSaveData
    {
        public int slotIndex;       // Номер слота на базе (0, 1, 2...)
        public string itemID;       // Имя предмета (ItemNameEN из ItemData)
        public int level;           // Уровень прокачки
        public double storedMoney;   // Накопленные деньги на плите
    }
}