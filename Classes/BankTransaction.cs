using System;
namespace DZ11
{
    public class BankTransaction
    {
        private readonly DateTime date;
        private readonly double amount;
        public BankTransaction(double sum)
        {
            date = DateTime.Now;
            amount = sum;
        }
        public DateTime Date
        {
            get { return date; }
        }
        public double Amount
        {
            get { return amount; }
        }
    }
}
