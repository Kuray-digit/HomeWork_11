
using System;
using Program.Classes;

namespace Program.Models
{
    public class HomeworkSix
    {
        public static void Main()
        {
            Buildings buildings = new Buildings();

            Building building1 = new Building(30.0, 10, 100, 4);
            Building building2 = new Building(15.5, 5, 40, 2);
            Building building3 = new Building(45.0, 15, 180, 6);

            buildings.Add(building1);
            buildings.Add(building2);
            buildings.Add(building3);

            Console.WriteLine(
                $"Количество добавленных зданий: {buildings.Count}");

            Console.WriteLine("\n=== Первое здание ===");
            buildings[0].PrintInfo();

            Console.WriteLine("=== Второе здание ===");
            buildings[1].PrintInfo();

            Console.WriteLine("=== Третье здание ===");
            buildings[2].PrintInfo();

            Console.WriteLine("=== Проверка индексатора ===");

            Building selectedBuilding = buildings[1];

            Console.WriteLine(
                $"Получено здание с номером: {selectedBuilding.BuildingNumber}");

            Console.WriteLine(
                $"Его высота: {selectedBuilding.Height} м");

            selectedBuilding.Height = 20.0;

            Console.WriteLine(
                $"Новая высота второго здания: {buildings[1].Height} м");

            Console.ReadLine();
        }
    }
}
