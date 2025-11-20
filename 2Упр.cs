using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите сумму вклада: ");
        decimal amount = Convert.ToDecimal(Console.ReadLine());
        
        Console.Write("Введите количество месяцев: ");
        int months = Convert.ToInt32(Console.ReadLine());
        
        int i = 0;
        while (i < months)
        {
            amount += amount * 0.07m;
            i++;
        }
        
        Console.WriteLine($"Сумма вклада через {months} месяцев: {amount:F2}");
    }
}