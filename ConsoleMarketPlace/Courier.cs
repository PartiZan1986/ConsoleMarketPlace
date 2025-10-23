using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleMarketPlace
{
    public class Courier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string VehicleType { get; set; }

        public Courier(int id, string name, string phone, string vehicleType)
        {
            Id = id;
            Name = name;
            Phone = phone;
            VehicleType = vehicleType;
        }

        public void DeliverOrder(Order order)
        {
            Console.WriteLine($"Курьер {Name} доставляет заказ №{order.Id}");
        }
    }
}
