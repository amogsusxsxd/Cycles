using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите сумму вклада: ");
        decimal amount = Convert.ToDecimal(Console.ReadLine());
        
        Console.Write("Введите количество месяцев: ");
        int months = Convert.ToInt32(Console.ReadLine());
        
        for (int i = 0; i < months; i++)
        {
            amount += amount * 0.07m;
        }
        
        Console.WriteLine($"Сумма вклада через {months} месяцев: {amount:F2}");
    }
}