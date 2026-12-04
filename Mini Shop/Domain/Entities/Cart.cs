using Mini_Shop.Domain.Entities;

public class Cart : BaseEntities
{
    private readonly List<CartItem> _items = new List<CartItem>();
    public List<CartItem> Items
    {
        get
        {
            return _items;
        }
    }
    public int CustomerId { get; }
    public Cart(int customerId)
    {
        if (customerId <= 0)
            throw new ArgumentException("CustomerId must be greater than zero.");

        CustomerId = customerId;
    }

    public bool AddProduct(Product product, int quantity)
    {
        if (product == null || quantity <= 0)
            return false;

        foreach (CartItem item in _items)
        {
            if (item.Product.Id == product.Id)
            {
                return item.AddQuantity(quantity);
            }
        }

        _items.Add(new CartItem(product, quantity));
        return true;
    }
    public bool RemoveProduct(int productId)
    {
        foreach (CartItem item in _items)
        {
            if (item.Product.Id == productId)
            {
                _items.Remove(item);
                return true;
            }
        }

        return false;
    }
    public bool UpdateQuantity(int productId, int quantity)
    {
        if (quantity <= 0)
            return false;

        foreach (CartItem item in _items)
        {
            if (item.Product.Id == productId)
            {
                int difference = quantity - item.Quantity;

                if (difference > 0)
                    return item.AddQuantity(difference);

                item.AddQuantity(-difference);
                return true;
            }
        }

        return false;
    }
}