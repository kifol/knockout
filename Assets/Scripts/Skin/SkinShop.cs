using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using YG; // Плагин Яндекса

public class SkinShop : MonoBehaviour
{
    [Header("База данных")]
    public SkinPartData[] allSkins;

    [Header("Ссылки UI")]
    public Transform contentContainer;
    public GameObject buttonPrefab;
    public PlayerAppearance playerVisuals;
    public PlayerMovement playerStats;

    [Header("Тексты")]
    public TextMeshProUGUI balanceText;

    // Временная переменная для запоминания скина перед рекламой
    private SkinPartData skinToUnlock;

    // --- ПОДПИСКА НА РЕКЛАМУ ---
    private void OnEnable() => YG2.onRewardAdv += OnAdWatched;
    private void OnDisable() => YG2.onRewardAdv -= OnAdWatched;
    // ---------------------------

    private void Start()
    {
        if (playerVisuals == null) playerVisuals = FindFirstObjectByType<PlayerAppearance>();
        if (playerStats == null) playerStats = FindFirstObjectByType<PlayerMovement>();

        ShowCategory(SkinCategory.BodyMaterial); // Категория по умолчанию
    }

    private void Update()
    {
        if (playerStats != null && balanceText != null)
            balanceText.text = CurrencyUtils.Format(playerStats.coins);
    }

    public void OpenGenderTab() => ShowCategory(SkinCategory.Gender);
    public void OpenMaterialTab() => ShowCategory(SkinCategory.BodyMaterial);
    public void OpenHairTab() => ShowCategory(SkinCategory.Hair);

    void ShowCategory(SkinCategory category)
    {
        foreach (Transform child in contentContainer) Destroy(child.gameObject);

        foreach (var skin in allSkins)
        {
            if (skin.category != category) continue;

            GameObject btnObj = Instantiate(buttonPrefab, contentContainer);
            Button btn = btnObj.GetComponent<Button>();

            // Находим элементы UI внутри кнопки
            // (Убедись, что имена Icon, Name, Price совпадают с префабом!)
            Image iconImg = btnObj.transform.Find("Icon").GetComponent<Image>();
            TextMeshProUGUI nameTxt = btnObj.transform.Find("Name").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI priceTxt = btnObj.transform.Find("Price").GetComponent<TextMeshProUGUI>();

            iconImg.sprite = skin.icon;
            nameTxt.text = skin.displayName;

            // 1. Проверяем: куплен ли?
            bool isUnlocked = YG2.saves.unlockedSkins.Contains(skin.id) || (skin.price == 0 && !skin.isAdRequired);

            // 2. Проверяем: надет ли?
            bool isEquipped = CheckIfEquipped(skin);

            if (isEquipped)
            {
                priceTxt.text = (YG2.lang == "ru") ? "Надето" : "Equipped";
                priceTxt.color = Color.green;
                btn.interactable = false;
            }
            else if (isUnlocked)
            {
                priceTxt.text = (YG2.lang == "ru") ? "Надеть" : "Equip";
                priceTxt.color = Color.white;
                btn.onClick.AddListener(() => EquipSkin(skin));
            }
            else if (skin.isAdRequired) // <--- ЛОГИКА РЕКЛАМЫ
            {
                priceTxt.text = (YG2.lang == "ru") ? "Купить за рекламу" : "AD WATCH";
                priceTxt.color = new Color(1f, 0.5f, 0f); // Оранжевый цвет

                // При нажатии запускаем рекламу
                btn.onClick.AddListener(() => TryWatchAd(skin));
            }
            else // <--- ОБЫЧНАЯ ПОКУПКА
            {
                priceTxt.text = CurrencyUtils.Format(skin.price) + "$";
                priceTxt.color = Color.yellow;
                btn.onClick.AddListener(() => BuySkin(skin));
            }
        }
    }

    // --- ЛОГИКА ПОКУПКИ И РЕКЛАМЫ ---

    void TryWatchAd(SkinPartData skin)
    {
        skinToUnlock = skin; // Запоминаем, что игрок хочет этот скин
        YG2.RewardedAdvShow("unlock_part"); // Показываем рекламу с ID "unlock_part"
    }

    void OnAdWatched(string id)
    {
        // Проверяем ID и что скин был выбран
        if (id == "unlock_part" && skinToUnlock != null)
        {
            UnlockAndEquip(skinToUnlock);
            skinToUnlock = null; // Сбрасываем
        }
    }

    void BuySkin(SkinPartData skin)
    {
        if (playerStats.coins >= skin.price)
        {
            playerStats.coins -= skin.price;
            UnlockAndEquip(skin);
        }
    }

    // Общий метод разблокировки (чтобы не дублировать код)
    void UnlockAndEquip(SkinPartData skin)
    {
        // Добавляем в сохранения, если еще нет
        if (!YG2.saves.unlockedSkins.Contains(skin.id))
        {
            YG2.saves.unlockedSkins.Add(skin.id);
        }

        EquipSkin(skin); // Надеваем
    }

    void EquipSkin(SkinPartData skin)
    {
        playerVisuals.ApplySkin(skin);

        // Сохраняем текущий выбор
        switch (skin.category)
        {
            case SkinCategory.Gender: YG2.saves.currentGenderID = skin.id; break;
            case SkinCategory.BodyMaterial: YG2.saves.currentMatID = skin.id; break;
            case SkinCategory.Hair: YG2.saves.currentHairID = skin.id; break;
        }

        YG2.SaveProgress();

        // Обновляем кнопки (чтобы нажатая стала "Надето")
        ShowCategory(skin.category);
    }

    bool CheckIfEquipped(SkinPartData skin)
    {
        if (skin.category == SkinCategory.Gender) return YG2.saves.currentGenderID == skin.id;
        if (skin.category == SkinCategory.BodyMaterial) return YG2.saves.currentMatID == skin.id;
        if (skin.category == SkinCategory.Hair) return YG2.saves.currentHairID == skin.id;
        return false;
    }
}