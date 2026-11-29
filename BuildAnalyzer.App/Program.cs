using System;
using System.Globalization;
using BuildAnalyzer.Core;

/// <summary>Считывает неотрицательное число, принимая точку и запятую.</summary>
static double ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string input = (Console.ReadLine() ?? "").Replace(',', '.');
        if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
            && double.IsFinite(number) && number >= 0)
            return number;

        Console.WriteLine("Введите неотрицательное число.");
    }
}

Console.Write("Имя персонажа: ");
var character = new Character
{
    Name = Console.ReadLine() ?? "",
    BaseAttack = ReadNumber("Базовая атака: "),
    WeaponAttack = ReadNumber("Атака оружия: "),
    CriticalChance = ReadNumber("Шанс критического удара (%): "),
    CriticalDamagePercent = ReadNumber("Критический урон (%): ")
};

Console.WriteLine($"\nСборка персонажа: {character.Name}");
Console.WriteLine($"Итоговая атака: {character.GetTotalAttack():F2}");
Console.WriteLine($"Средний урон: {character.GetAverageDamage():F2}");
Console.WriteLine($"Шанс критического удара: {character.CriticalChance:F2}%");
Console.WriteLine($"Критический урон: {character.CriticalDamagePercent:F2}% ({character.GetCriticalDamage():F2} урона при крите)");
Console.WriteLine($"Итоговый рейтинг сборки: {character.GetRating()}");
