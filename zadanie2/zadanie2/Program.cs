using System;
static void yslovie(int n)
{
    if (n <= 0 || n % 2 == 0)
    {
        Console.WriteLine("N должно быть положительным, нечётным числом");
        return;
    }

    int mid = n / 2; 

    for (int i = 0; i < n; i++)
    {
        int d = Math.Abs(i - mid);
        int inner = n - 2 * d - 2;          

        Console.Write(new string(' ', d));  
        Console.Write('х');

        if (inner > 0)
            Console.Write(new string(' ', inner) + "х");

        Console.WriteLine();
    }
}

yslovie(5);