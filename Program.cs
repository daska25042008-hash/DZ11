using System;
using DZ11;
class Program
{
    static void Main()
    {
        Buildings buildings = new Buildings();
        buildings[1].Height = 30;
        buildings[1].Floors = 10;
        buildings[1].Flats = 100;
        buildings[1].Doors = 2;
        buildings[2].Height = 40;
        buildings[2].Floors = 12;
        buildings[2].Flats = 120;
        buildings[2].Doors = 3;
        Console.WriteLine("Первое здание:");
        Console.WriteLine("Номер: " + buildings[1].Num);
        Console.WriteLine("Высота: " + buildings[1].Height);
        Console.WriteLine("Этажей: " + buildings[1].Floors);
        Console.WriteLine("Квартир: " + buildings[1].Flats);
        Console.WriteLine("Подъездов: " + buildings[1].Doors);
        Console.WriteLine("Второе здание:");
        Console.WriteLine("Номер: " + buildings[2].Num);
        Console.WriteLine("Высота: " + buildings[2].Height);
        Console.WriteLine("Этажей: " + buildings[2].Floors);
        Console.WriteLine("Квартир: " + buildings[2].Flats);
        Console.WriteLine("Подъездов: " + buildings[2].Doors);
    }
}

