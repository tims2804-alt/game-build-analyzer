namespace BuildAnalyzer.Core;

/// <summary>��ࠪ���⨪� ���ᮭ��� � ����� �஭� ᡮન.</summary>
public class Character
{
    /// <summary>��� ���ᮭ���.</summary>
    public string Name { get; set; } = "";

    /// <summary>������� �⠪� ���ᮭ���.</summary>
    public double BaseAttack { get; set; }

    /// <summary>�⠪� ��㦨�.</summary>
    public double WeaponAttack { get; set; }

    /// <summary>���� ����᪮�� 㤠� � ��業��.</summary>
    public double CriticalChance { get; set; }

    /// <summary>�������⥫�� ����᪨� �஭ � ��業��.</summary>
    public double CriticalDamagePercent { get; set; }

    /// <summary>�����頥� �㬬� ������� �⠪� � �⠪� ��㦨�.</summary>
    public double GetTotalAttack() => BaseAttack + WeaponAttack;

    /// <summary>�����頥� �஭ �� ����᪮� 㤠�.</summary>
    public double GetCriticalDamage() => GetTotalAttack() * (1 + CriticalDamagePercent / 100);

    /// <summary>�����頥� �।��� �������� �஭.</summary>
    public double GetAverageDamage() => GetTotalAttack() * (1 + CriticalChance / 100 * CriticalDamagePercent / 100);

    /// <summary>��।���� ३⨭� �� �।���� �஭�.</summary>
    public string GetRating()
    {
        double damage = GetAverageDamage();
        if (damage < 1500) return "������";
        if (damage < 2500) return "��ଠ�쭠�";
        if (damage < 3500) return "�����";
        return "�⫨筠�";
    }
}
