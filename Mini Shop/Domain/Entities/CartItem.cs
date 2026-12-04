using Mini_Shop.Domain.Entities;

public class CartItem
{
    public Product Product { get; }
    public decimal UnitPrice { get; }
    public int Quantity { get; private set; }

    public decimal TotalPrice => UnitPrice * Quantity;

    public CartItem(Product product, int quantity)
    {
        if (product == null)
            throw new ArgumentNullException("Product");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        Product = product;
        UnitPrice = product.Price;
        Quantity = quantity;
    }

    public bool AddQuantity(int quantity)
    {
        if (quantity <= 0 )
            return false;

        Quantity += quantity;
        return true;
    }
}