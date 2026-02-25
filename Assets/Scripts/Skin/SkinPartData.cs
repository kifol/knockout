using UnityEngine;

public enum SkinCategory { Gender, BodyMaterial, Hair }
public enum GenderType { Male, Female }

[CreateAssetMenu(fileName = "New Skin Part", menuName = "Skin System/Skin Part")]
public class SkinPartData : ScriptableObject
{
    [Header("Общее")]
    public string id;             // Уникальный ID (hair_punk, mat_gold, gender_male)
    public string displayName;    // Имя для UI
    public Sprite icon;           // Иконка
    public int price;             // 0 = Бесплатно
    public bool isAdRequired;     // За рекламу?

    [Header("Тип")]
    public SkinCategory category;

    [Header("Настройки")]
    // Заполняем ТОЛЬКО то, что относится к категории

    // Если это Gender:
    public GenderType targetGender;

    // Если это BodyMaterial:
    public Material material;

    // Если это Hair:
    public GameObject hairPrefab;
}