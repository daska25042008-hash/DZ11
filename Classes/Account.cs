using System;
using System.Collections;
namespace DZ11
{
    public class Account
    {
        private static int count = 0;
        private int num;
        private double money;
        private AccountType type;
        private Queue transactions = new Queue();
        public string Holder { get; set; } = "";
        public int Num
        {
            get { return num; }
        }
        public AccountType Type
        {
            get { return type; }
        }
        public BankTransaction this[int index]
        {
            get
            {
                if (index < 0 || index >= transactions.Count)
                    throw new IndexOutOfRangeException("Неверный номер операции");
                return (BankTransaction)transactions.ToArray()[index]!;
            }
        }
        private static int NextNum()
        {
            count++;
            return count;
        }
        public Account()
        {
            num = NextNum();
        }
        public void Fill(double m, AccountType t)
        {
            money = m;
            type = t;
        }
        public void Put(double sum)
        {
            if (sum > 0)
            {
                money = money + sum;
                transactions.Enqueue(new BankTransaction(sum));
            }
        }
        public bool Take(double sum)
        {
            if (sum > 0 && money >= sum)
            {
                money = money - sum;
                transactions.Enqueue(new BankTransaction(-sum));
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool Transfer(Account from, double sum)
        {
            if (from.Take(sum))
            {
                Put(sum);
                return true;
            }
            else
            {
                return false;
            }
        }
        public double GetMoney()
        {
            return money;
        }
        public void ShowTransactions()
        {
            foreach (BankTransaction transaction in transactions)
            {
                Console.WriteLine("Дата: " + transaction.Date + ", сумма: " + transaction.Amount);
            }
        }
    }
}
