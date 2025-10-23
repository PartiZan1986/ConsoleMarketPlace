using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleMarketPlace
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ ДОСТАВКОЙ ===\n");

            // Инициализация продуктов
            var tv = new Product(1, "Телевизор", 29999.99m);
            var laptop = new Product(2, "Ноутбук", 45999.50m);
            var phone = new Product(3, "Смартфон", 24999.00m);

            // Инициализация курьеров
            var courier1 = new Courier(1, "Анатолий", "+7-999-123-45-67", "Автомобиль");
            var courier2 = new Courier(2, "Мария", "+7-999-765-43-21", "Велосипед");

            // Создание заказа
            var order1 = new Order(1, "ул. Энергетиков 14");
            order1.AddItem(tv, 1);
            order1.AddItem(phone, 2);

            // Назначение курьера и времени доставки
            order1.AssignCourier(courier1, new DateTime(2023, 11, 1, 12, 0, 0));

            // Создание доставки
            var delivery1 = new Delivery(1, order1, courier1, order1.DeliveryTime);

            // Вывод информации о заказе
            Console.WriteLine("ИНФОРМАЦИЯ О ЗАКАЗЕ:");
            Console.WriteLine("====================");
            Console.WriteLine(order1.ToString());

            Console.WriteLine("\nПРОЦЕСС ДОСТАВКИ:");
            Console.WriteLine("=================");

            // Процесс доставки
            delivery1.StartDelivery();
            courier1.DeliverOrder(order1);
            delivery1.CompleteDelivery();

            Console.WriteLine("\nДОПОЛНИТЕЛЬНАЯ ИНФОРМАЦИЯ:");
            Console.WriteLine("=========================");

            // Создаем еще один заказ для демонстрации
            var order2 = new Order(2, "пр. Ленина 25, кв. 43");
            order2.AddItem(laptop, 1);
            order2.AssignCourier(courier2, new DateTime(2023, 11, 1, 14, 30, 0));

            Console.WriteLine($"Второй заказ: {order2.Id} - {order2.GetTotalAmount()} руб.");
            Console.WriteLine($"Курьер: {order2.AssignedCourier.Name} на {order2.AssignedCourier.VehicleType}");

            // Демонстрация работы с коллекциями
            Console.WriteLine("\nВСЕ ПРОДУКТЫ В СИСТЕМЕ:");
            Console.WriteLine("=======================");
            var products = new List<Product> { tv, laptop, phone };
            foreach (var product in products)
            {
                Console.WriteLine($"- {product}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
