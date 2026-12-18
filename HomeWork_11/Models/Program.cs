
using System;
using System.Reflection;
using Program.Classes;
using Program.Attributes;

namespace Program.Models
{
    public class HomeworkSix
    {
        public static void Main()
        {
            Building building1 = new Building(30.0, 10, 100, 4);

            Building building2 = new Building(15.5, 5, 40, 2);

            Console.WriteLine("=== Первое здание ===");
            building1.PrintInfo();

            Console.WriteLine("=== Второе здание ===");
            building2.PrintInfo();

            Console.WriteLine("=== Проверка свойств ===");

            Console.WriteLine(
                $"Номер первого здания: {building1.BuildingNumber}");

            Console.WriteLine(
                $"Высота первого здания: {building1.Height} м");

            Console.WriteLine(
                $"Количество этажей: {building1.Floors}");

            Console.WriteLine("\n=== Изменение свойств ===");

            building1.Height = 36.0;
            building1.Floors = 12;
            building1.Apartments = 120;
            building1.Entrances = 4;

            building1.PrintInfo();

            Console.WriteLine("=== Проверка некорректных значений ===");

            building1.Height = -10;
            building1.Floors = 0;
            building1.Apartments = -5;
            building1.Entrances = -2;

            Console.WriteLine("\nЗначения после проверки:");

            Console.WriteLine($"Высота: {building1.Height} м");
            Console.WriteLine($"Этажность: {building1.Floors}");
            Console.WriteLine($"Количество квартир: {building1.Apartments}");
            Console.WriteLine($"Количество подъездов: {building1.Entrances}");

            Console.WriteLine("\n=== Проверка пользовательского атрибута ===");

            Type buildingType = typeof(Building);

            DeveloperInfoAttribute? attribute =
                buildingType.GetCustomAttribute<DeveloperInfoAttribute>();

            if (attribute != null)
            {
                Console.WriteLine(
                    $"Разработчик: {attribute.DeveloperName}");

                Console.WriteLine(
                    $"Организация: {attribute.OrganizationName}");
            }
            else
            {
                Console.WriteLine("Атрибут не найден.");
            }

            Console.ReadLine();
        }
    }
}
