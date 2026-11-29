using System;
using BuildAnalyzer.Core;
using System.Globalization;

/// <summary>���뢠�� �᫮, ࠧ��� ��� ��� �������.</summary>
static double ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string input = (Console.ReadLine() ?? "").Replace(',', '.');
        if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
            && double.IsFinite(number) && number >= 0)
            return number;

        Console.WriteLine("������ ������⥫쭮� �᫮.");
    }
}

Console.Write("��� ���ᮭ���: ");
var character = new Character
{
    Name = Console.ReadLine() ?? "",
    BaseAttack = ReadNumber("������� �⠪�: "),
    WeaponAttack = ReadNumber("�⠪� ��㦨�: "),
    CriticalChance = ReadNumber("���� ����᪮�� 㤠� (%): "),
    CriticalDamagePercent = ReadNumber("����᪨� �஭ (%): ")
};

Console.WriteLine($"\n���ઠ ���ᮭ���: {character.Name}");
Console.WriteLine($"�⮣���� �⠪�: {character.GetTotalAttack():F2}");
Console.WriteLine($"�।��� �஭: {character.GetAverageDamage():F2}");
Console.WriteLine($"���� ����᪮�� 㤠�: {character.CriticalChance:F2}%");
Console.WriteLine($"����᪨� �஭: {character.CriticalDamagePercent:F2}% ({character.GetCriticalDamage():F2} �஭� �� ���)");
Console.WriteLine($"�⮣��� ३⨭� ᡮન: {character.GetRating()}");
