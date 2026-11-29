namespace BuildAnalyzer.Core;

/// <summary>Характеристики персонажа и расчёт урона сборки.</summary>
public class Character
{
    /// <summary>Имя персонажа.</summary>
    public string Name { get; set; } = "";

    /// <summary>Базовая атака персонажа.</summary>
    public double BaseAttack { get; set; }

    /// <summary>Атака оружия.</summary>
    public double WeaponAttack { get; set; }

    /// <summary>Шанс критического удара в процентах.</summary>
    public double CriticalChance { get; set; }

    /// <summary>Дополнительный критический урон в процентах.</summary>
    public double CriticalDamagePercent { get; set; }

    /// <summary>Возвращает сумму базовой атаки и атаки оружия.</summary>
    public double GetTotalAttack() => BaseAttack + WeaponAttack;

    /// <summary>Возвращает урон при критическом ударе.</summary>
    public double GetCriticalDamage() => GetTotalAttack() * (1 + CriticalDamagePercent / 100);

    /// <summary>Возвращает средний ожидаемый урон.</summary>
    public double GetAverageDamage() => GetTotalAttack() * (1 + CriticalChance / 100 * CriticalDamagePercent / 100);

    /// <summary>Определяет рейтинг по среднему урону.</summary>
    public string GetRating()
    {
        double damage = GetAverageDamage();
        if (damage < 1500) return "Слабая";
        if (damage < 2500) return "Нормальная";
        if (damage < 3500) return "Хорошая";
        return "Отличная";
    }
}
