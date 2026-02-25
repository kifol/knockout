using System.Globalization;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Ссылки")]
    public PlayerMovement player; // Ссылка на игрока (перетащить или найдет сам)

    [Header("Элементы Статистики")]
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI speedText;

    //[Header("Кнопки Медленного Режима")]
    //public GameObject btnSlowOn;  // Кнопка "Включить замедление"
    //public GameObject btnSlowOff; // Кнопка "Выключить замедление"
    //public float speedThreshold = 70f; // Порог появления кнопок

    void Start()
    {
        if (player == null) player = FindFirstObjectByType<PlayerMovement>();

        //// Скрываем кнопки на старте
        //if (btnSlowOn != null) btnSlowOn.SetActive(false);
        //if (btnSlowOff != null) btnSlowOff.SetActive(false);
    }

    void Update()
    {
        if (player == null) return;


            

        //string costString = CurrencyUtils.Format(player.coins);

        //coinsText.text = $"${costString}";



        //// Показываем игроку его НАКОПЛЕННУЮ скорость, даже если он в медленном режиме
        //// (чтобы он знал, что прогресс не потерян)
        //if (speedText != null) speedText.text = player.moveSpeed.ToString("F0");

        //// 2. ЛОГИКА КНОПОК
        //// Проверяем, достаточно ли мы быстрые (больше 70)
        //if (player.moveSpeed >= speedThreshold)
        //{
        //    // Если игрок УЖЕ в медленном режиме
        //    if (player.isSlowMode)
        //    {
        //        // Показываем кнопку "Выключить", скрываем "Включить"
        //        if (btnSlowOn != null) btnSlowOn.SetActive(false);
        //        if (btnSlowOff != null) btnSlowOff.SetActive(true);
        //    }
        //    else
        //    {
        //        // Если мы в быстром режиме
        //        // Показываем кнопку "Включить", скрываем "Выключить"
        //        if (btnSlowOn != null) btnSlowOn.SetActive(true);
        //        if (btnSlowOff != null) btnSlowOff.SetActive(false);
        //    }
        //}
        //else
        //{
        //    // Если скорость меньше 70 - прячем обе кнопки
        //    if (btnSlowOn != null) btnSlowOn.SetActive(false);
        //    if (btnSlowOff != null) btnSlowOff.SetActive(false);
        //}
    }
}