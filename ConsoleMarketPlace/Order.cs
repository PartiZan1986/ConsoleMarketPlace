using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleMarketPlace
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string DeliveryAddress { get; set; }
        public List<OrderItem> Items { get; set; }
        public Courier AssignedCourier { get; set; }
        public DateTime DeliveryTime { get; set; }

        public Order(int id, string deliveryAddress)
        {
            Id = id;
            OrderDate = DateTime.Now;
            DeliveryAddress = deliveryAddress;
            Items = new List<OrderItem>();
        }

        public void AddItem(Product product, int quantity)
        {
            Items.Add(new OrderItem(product, quantity));
        }

        public decimal GetTotalAmount()
        {
            decimal total = 0;
            foreach (var item in Items)
            {
                total += item.GetSubtotal();
            }
            return total;
        }

        public void AssignCourier(Courier courier, DateTime deliveryTime)
        {
            AssignedCourier = courier;
            DeliveryTime = deliveryTime;
        }

        public override string ToString()
        {
            return $"Заказ №: {Id}\n" +
                   $"Товары: {string.Join(", ", Items)}\n" +
                   $"Адрес доставки: {DeliveryAddress}\n" +
                   $"Курьер: {AssignedCourier?.Name ?? "Не назначен"}\n" +
                   $"Время доставки: {DeliveryTime:dd/MM/yyyy HH:mm}\n" +
                   $"Общая сумма: {GetTotalAmount()} руб.";
        }
    }
}
