using Mini_Shop.Domain.Entities;
using Mini_Shop.Interfaces.Repositories;
using Mini_Shop.Interfaces.Services;

namespace Mini_Shop.Services.Service
{
    internal class CartService : ICartService
    {
        private readonly ICartRepositori _cartRepository;
        private readonly IProductService _productService;

        public CartService(ICartRepositori cartRepository,
                           IProductService productService)
        {
            _cartRepository = cartRepository;
            _productService = productService;
        }
        public bool RemoveProduct(int customerId, int productId)
        {
            if (customerId <= 0 || productId <= 0)
                return false;

            Cart? cart = _cartRepository.FindByCustomerId(customerId);

            if (cart == null)
                return false;

            return cart.RemoveProduct(productId);
        }

        public bool UpdateQuantity(int customerId, int productId, int quantity)
        {
            if (customerId <= 0 || productId <= 0 || quantity <= 0)
                return false;

            Cart? cart = _cartRepository.FindByCustomerId(customerId);

            if (cart == null)
                return false;

            return cart.UpdateQuantity(productId, quantity);
        }
        public bool AddProduct(int customerId, int productId, int quantity)
        {
            if (customerId <= 0 || productId <= 0 || quantity <= 0)
                return false;

            Product? product = _productService.GetProductById(productId);

            if (product == null)
                return false;

            Cart? cart = _cartRepository.FindByCustomerId(customerId);

            if (cart == null)
            {
                cart = new Cart(customerId);

                if (!cart.AddProduct(product, quantity))
                    return false;

                _cartRepository.Add(cart);
                return true;
            }

            return cart.AddProduct(product, quantity);
        }

        public Cart? GetCart(int customerId)
        {
            return _cartRepository.FindByCustomerId(customerId);
        }
    }
}
