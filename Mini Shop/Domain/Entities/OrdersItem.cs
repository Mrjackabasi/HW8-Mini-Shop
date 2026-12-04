
namespace Mini_Shop.Domain.Entities
{
    public class OrderItem
    {
        public int ProductId { get; }
        public string ProductName { get; }
        public decimal UnitPrice { get; }
        public int Quantity { get; }

        public decimal TotalPrice
        {
            get
            {
                return UnitPrice * Quantity;
            }
        }

        public OrderItem(
            int productId,
            string productName,
            decimal unitPrice,
            int quantity)
        {
            ProductId = productId;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
}
