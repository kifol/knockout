using System;
using System.Globalization; // <--- ВАЖНО: Добавлена эта библиотека
using UnityEngine;
using YG;

public static class CurrencyUtils
{
    private static readonly string[] SuffixesEN = new string[]
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    private static readonly string[] SuffixesRU = new string[]
    {
        "", "К", "М", "Б", "Т", "Кв", "Кн", "Ск", "Сп", "Ок", "Н", "Д"
    };

    public static string Format(double value)
    {
        if (value < 1000)
        {
            return value.ToString("F0");
        }

        int exponent = (int)(Math.Log10(value) / 3);
        string[] currentSuffixes = (YG2.lang == "ru") ? SuffixesRU : SuffixesEN;

        if (exponent < currentSuffixes.Length)
        {
            double shortValue = value / Math.Pow(1000, exponent);

            // --- ИЗМЕНЕНИЯ ЗДЕСЬ ---

            // 1. Формат "0.#" означает: 
            //    - Обязательно покажи целую часть.
            //    - Покажи дробную часть (одну цифру), ТОЛЬКО если она не ноль.

            // 2. CultureInfo.InvariantCulture принудительно ставит ТОЧКУ.

            return $"{shortValue.ToString("0.#", CultureInfo.InvariantCulture)}{currentSuffixes[exponent]}";
        }
        else
        {
            // Для научных чисел тоже используем точку
            return value.ToString("0.0e+0", CultureInfo.InvariantCulture);
        }
    }
}