using System;
using System.Reflection;
using DZ11;
class Program
{
    static void Main()
    {
        Type type = typeof(Rational);
        object[] attributes = type.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);
        foreach (DeveloperInfoAttribute attribute in attributes)
        {
            Console.WriteLine("Разработчик: " + attribute.Developer);
            Console.WriteLine("Дата разработки: " + attribute.Date);
            Console.WriteLine();
        }
    }
}
