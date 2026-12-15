using System;
using DZ11;
class Program
{
    static void Main()
    {
        Account a = new Account();
        a.Fill(5000, AccountType.Savings);
        a.Holder = "Иванов";
        Account b = new Account();
        b.Fill(3000, AccountType.Current);
        b.Holder = "Петров";
        bool result = b.Transfer(a, 2000);
        Console.WriteLine("Первый счет:");
        Console.WriteLine("Номер счета: " + a.Num);
        Console.WriteLine("Баланс: " + a.GetMoney());
        Console.WriteLine("Тип счета: " + a.Type);
        Console.WriteLine("Владелец: " + a.Holder);
        Console.WriteLine("Второй счет:");
        Console.WriteLine("Номер счета: " + b.Num);
        Console.WriteLine("Баланс: " + b.GetMoney());
        Console.WriteLine("Тип счета: " + b.Type);
        Console.WriteLine("Владелец: " + b.Holder);
        Console.WriteLine("Операция успешна: " + result);
        Console.WriteLine("История операций первого счета:");
        a.ShowTransactions();
        Console.WriteLine("История операций второго счета:");
        b.ShowTransactions();
        Console.WriteLine("Проверка индексатора:");
        Console.WriteLine("Первая операция первого счета:");
        Console.WriteLine("Дата: " + a[0].Date);
        Console.WriteLine("Сумма: " + a[0].Amount);
        Console.WriteLine("Первая операция второго счета:");
        Console.WriteLine("Дата: " + b[0].Date);
        Console.WriteLine("Сумма: " + b[0].Amount);
    }
}
