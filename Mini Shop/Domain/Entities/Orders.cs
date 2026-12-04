
using Mini_Shop.Domain.Enums;

namespace Mini_Shop.Domain.Entities
{
    public class Order : BaseEntities
    {
        public int CustomerId { get; }

        public DateTime OrderDate { get; }
        public OrderStatus Status { get; set; } = OrderStatus.PendingPayment;

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();


        public decimal TotalAmount
        {
            get
            {
                decimal total = 0;

                foreach (OrderItem item in Items)
                {
                    total += item.TotalPrice;
                }

                return total;
            }
        }

        public Order(int customerId)
        {
            CustomerId = customerId;
            OrderDate = DateTime.Now;
        }
    }
}
