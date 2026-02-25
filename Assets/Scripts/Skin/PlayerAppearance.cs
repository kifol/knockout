using UnityEngine;

public class PlayerAppearance : MonoBehaviour
{
    [Header("Анимация")]
    public Animator playerAnimator; // Ссылка на Аниматор (на родительском объекте Player)
    public Avatar maleAvatar;       // Файл аватара для мужчины
    public Avatar femaleAvatar;     // Файл аватара для женщины

    [Header("Корневые объекты")]
    public GameObject maleRoot;
    public GameObject femaleRoot;

    [Header("Кости для волос (mixamorig:HeadTop_End)")]
    public Transform maleHeadBone;
    public Transform femaleHeadBone;

    [Header("Рендереры МУЖЧИНЫ")]
    public Renderer[] maleBodyParts; // Торс, Руки, Ноги, Голова

    [Header("Рендереры ЖЕНЩИНЫ")]
    public Renderer[] femaleBodyParts; // Торс, Руки, Ноги, Голова

    // --- Текущее состояние ---
    private bool isMale = true;
    private GameObject currentHairObject;

    // Запоминаем текущие выборы, чтобы при смене пола перенести их (если возможно)
    private Material currentMaterial;
    private GameObject currentHairPrefab;

    void Start()
    {
        // Инициализация (можно загружать из сохранений тут)
    }

    // 1. Смена ПОЛА
    public void SetGender(GenderType gender)
    {
        isMale = (gender == GenderType.Male);

        // 1. Переключаем модели
        maleRoot.SetActive(isMale);
        femaleRoot.SetActive(!isMale);

        // 2. МЕНЯЕМ АВАТАР В АНИМАТОРЕ (Главная часть)
        if (playerAnimator != null)
        {
            if (isMale)
            {
                playerAnimator.avatar = maleAvatar;
            }
            else
            {
                playerAnimator.avatar = femaleAvatar;
            }

            // ВАЖНО: Перезагружаем аниматор, чтобы он подхватил новые кости
            playerAnimator.Rebind();
        }

        // 3. Обновляем внешность (волосы и материалы)
        RefreshHair();
        RefreshMaterial();
    }

    // 2. Смена МАТЕРИАЛА (Цвет кожи/одежды)
    public void SetMaterial(Material mat)
    {
        currentMaterial = mat;
        RefreshMaterial();
    }

    void RefreshMaterial()
    {
        if (currentMaterial == null) return;

        // Выбираем активный массив частей тела
        Renderer[] activeParts = isMale ? maleBodyParts : femaleBodyParts;

        foreach (var part in activeParts)
        {
            if (part != null)
                part.material = currentMaterial;
        }
    }

    // 3. Смена ВОЛОС
    public void SetHair(GameObject prefab)
    {
        currentHairPrefab = prefab;
        RefreshHair();
    }

    void RefreshHair()
    {
        // Удаляем старые волосы
        if (currentHairObject != null) Destroy(currentHairObject);

        if (currentHairPrefab == null) return;

        // Определяем, на чью голову вешать
        Transform activeBone = isMale ? maleHeadBone : femaleHeadBone;

        // Создаем
        currentHairObject = Instantiate(currentHairPrefab, activeBone);

        // Сбрасываем позицию в ноль относительно кости
        //currentHairObject.transform.localPosition = Vector3.zero;
        currentHairObject.transform.localRotation = Quaternion.identity;
        currentHairObject.transform.localScale = Vector3.one;
    }

    // Метод для вызова из магазина (универсальный)
    public void ApplySkin(SkinPartData skin)
    {
        //switch (skin.category)
        //{
        //    case SkinCategory.Gender:
        //        SetGender(skin.targetGender);
        //        break;
        //    case SkinCategory.BodyMaterial:
        //        SetMaterial(skin.material);
        //        break;
        //    case SkinCategory.Hair:
        //        SetHair(skin.hairPrefab);
        //        break;
        //}
        SetGender(skin.targetGender);
        SetHair(skin.hairPrefab);
        SetMaterial(skin.material);
        // Ищем камеру и просим обновить рендеры
        if (Camera.main != null)
        {
            var camScript = Camera.main.GetComponent<ThirdPersonCamera>();
            if (camScript != null)
            {
                camScript.RefreshRenderers();
            }
        }

    }
}