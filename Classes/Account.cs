using System;
using System.Diagnostics;
namespace DZ11
{
    public enum AccountType
    {
        Current = 1,
        Savings = 2
    }
    public class Account
    {
        private string num = "";
        private double money;
        private AccountType type;
        public void Fill(string n, double m, AccountType t)
        {
            num = n;
            money = m;
            type = t;
        }
        public string GetNum()
        {
            return num;
        }
        public double GetMoney()
        {
            return money;
        }
        public AccountType GetTypeAccount()
        {
            return type;
        }
        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine("Номер счета: " + num);
            Console.WriteLine("Баланс: " + money);
            Console.WriteLine("Тип счета: " + type);
        }
    }
}
