using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Console.Write("Введіть рік: ");

if (int.TryParse(Console.ReadLine(), out int year))
{
    if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
    {
        Console.WriteLine($"{year} — це високосний рік.");
    }
    else
    {
        Console.WriteLine($"{year} — це НЕ високосний рік.");
    }
}
else
{
    Console.WriteLine("Помилка: будь ласка, введіть ціле число.");
}