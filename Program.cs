#define DEBUG_ACCOUNT
using System;
using DZ11;
class Program
{
    static void Main()
    {
        Account account = new Account();
        account.Fill("1111895", 500000, AccountType.Savings);
        account.DumpToScreen();
    }
}
