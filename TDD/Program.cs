using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;

namespace TDD
{
    internal class Program
    {
        // тест 5 статические методы tdd
        private static void RunHardwareTests()
        {
            Console.WriteLine("Запуск автоматических тестов совместимости железа...");

            ComputerCase testCase = new ComputerCase();

            // создание несовм детали
            Motherboard intelBoard = new Motherboard("ASUS lga1700", 12000m, "LGA1700");
            Processor amdCpu = new Processor("AMD Ryzen 5", 15000m, "AM5", 65);

            testCase.AddComponent(intelBoard);
            testCase.AddComponent(amdCpu);

            // Тест 1 ошибка сокветов
            string socketResult = testCase.CheckCompatibility();
            Debug.Assert(socketResult.Contains("ОШИБКА СОВМЕСТИМОСТИ"));
            Console.WriteLine("Тест 1 (Проверка несовместимых сокетов) — +");

            // Тест 2 нехватка ватт
            ComputerCase powerTestCase = new ComputerCase();
            powerTestCase.AddComponent(new Processor("Intel i9", 40000m, "LGA1700", 125));
            powerTestCase.AddComponent(new VideoCard("RTX 4090", 150000m, 450));
            powerTestCase.AddComponent(new PowerSupply("Слабый БП", 3000m, 500)); // 575 != 500

            string powerResult = powerTestCase.CheckCompatibility();
            Debug.Assert(powerResult.Contains("ОШИБКА ПИТАНИЯ"));
            Console.WriteLine("Тест 2 (Проверка перегрузки Блока Питания) — +");

            Console.WriteLine("Все Unit-тесты успешно пройдены!\n");
        }

        private static void Main(string[] args)
        {
            // запуск тестов по tdd
            RunHardwareTests();

            // симулятор сборщика пк
            ComputerCase myPC = new ComputerCase();

            // набор комплект на выбор
            List<IComponent> shopStorage = new List<IComponent>
            {
                new Motherboard("MSI PRO B650", 16000m, "AM5"),
                new Processor("AMD Ryzen 7 7800X3D", 35000m, "AM5", 120),
                new VideoCard("NVIDIA RTX 4070 Ti", 85000m, 285),
                new PowerSupply("Deepcool 750W", 7000m, 750),
                new PowerSupply("Aerocool VX 400W", 2000m, 400) // слабый бп для тестов
            };

            bool building = true;
            while (building)
            {
                Console.WriteLine("Детали на складе");
                for (int i = 0; i < shopStorage.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {shopStorage[i].GetInfo()}");
                }
                Console.WriteLine($"{shopStorage.Count + 1}. Проверить сборку и включить ПК");

                Console.Write("Номер детали чтобы установить её в корпус: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice > 0 && choice <= shopStorage.Count)
                {
                    IComponent selected = shopStorage[choice - 1];
                    myPC.AddComponent(selected);
                    Console.WriteLine($"\nДобавлено: {selected.Title}");
                }
                else if (choice == shopStorage.Count + 1)
                {
                    building = false;
                }
                else
                {
                    Console.WriteLine("\nНеверный пункт выбора.");
                }
            }

            // выводим итог конфиги компа
            Console.WriteLine("\nсостав системного блока");
            foreach (IComponent part in myPC.Components)
            {
                Console.WriteLine($"- {part.Title}");
            }
            Console.WriteLine($"Общая стоимость железа: {myPC.TotalPrice} руб.");

            // совместимость библиотеки
            Console.WriteLine(myPC.CheckCompatibility());
        }
    }
}
