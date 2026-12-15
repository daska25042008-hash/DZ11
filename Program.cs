using System;
using System.Reflection;
using DZ11;
class Program
{
    static void Main()
    {
        Type type = typeof(Building);
        BuildingDeveloperInfoAttribute attribute = (BuildingDeveloperInfoAttribute)Attribute.GetCustomAttribute(type, typeof(BuildingDeveloperInfoAttribute))!;
        Console.WriteLine("Разработчик: " + attribute.Developer);
        Console.WriteLine("Организация: " + attribute.Organization);
    }
}
