using System;
using DZ11;
class Program
{
    static void Main()
    {
        Building a = new Building();
        a.Height = 30;
        a.Floors = 10;
        a.Flats = 100;
        a.Doors = 2;
        Console.WriteLine("Номер здания: " + a.Num);
        Console.WriteLine("Высота здания: " + a.Height);
        Console.WriteLine("Количество этажей: " + a.Floors);
        Console.WriteLine("Количество квартир: " + a.Flats);
        Console.WriteLine("Количество подъездов: " + a.Doors);
        Console.WriteLine("Высота одного этажа: " + a.GetFloorHeight());
        Console.WriteLine("Квартир в подъезде: " + a.GetFlatsInDoor());
        Console.WriteLine("Квартир на этаже: " + a.GetFlatsOnFloor());
        Console.WriteLine("Квартир на этаже в одном подъезде: " + a.GetFlatsOnFloorInDoor());
    }
}
