using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleMarketPlace
{
    public class Delivery
    {
        public int Id { get; set; }
        public Order Order { get; set; }
        public Courier Courier { get; set; }
        public DateTime DeliveryTime { get; set; }
        public string Status { get; set; }

        public Delivery(int id, Order order, Courier courier, DateTime deliveryTime)
        {
            Id = id;
            Order = order;
            Courier = courier;
            DeliveryTime = deliveryTime;
            Status = "Запланирована";
        }

        public void StartDelivery()
        {
            Status = "В пути";
            Console.WriteLine($"Доставка №{Id} началась. Курьер {Courier.Name} в пути.");
        }

        public void CompleteDelivery()
        {
            Status = "Завершена";
            Console.WriteLine($"Доставка №{Id} завершена успешно!");
        }
    }
}
