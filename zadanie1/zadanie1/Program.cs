// ==================ПОМЕТКА==================
// модификаторы тип_возвращаемого_значения название_метода(параметры)
// {
//     тело метода
// }
// ===========================================

using System;

public class Program
{
    public static string vichisleniya(double initialDeposit, int years, double interestRate)
    {
        double kapital = initialDeposit;
        string result = "";

        for(int year = 1; year <= years; year++)
        {
            kapital *= (1 + interestRate / 100);
            result += $"Год {year}: {kapital:F2} руб\n";
        }

        return result;
    }

    public static void Main()
    {
        Console.WriteLine(vichisleniya(1000, 3, 10));
    }
}