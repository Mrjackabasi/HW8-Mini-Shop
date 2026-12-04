using Mini_Shop.Domain.Entities;

namespace Mini_Shop.Interfaces.Services
{
    public interface ICartService
    {
        bool AddProduct(int customerId, int productId, int quantity);
        Cart? GetCart(int customerId);
        bool RemoveProduct(int customerId, int productId);
        bool UpdateQuantity(int customerId, int productId, int quantity);
    }
}
