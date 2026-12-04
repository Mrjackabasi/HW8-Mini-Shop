
using Mini_Shop.DataAccess;
using Mini_Shop.Domain.Entities;
using Mini_Shop.Domain.Enums;
using Mini_Shop.Interfaces.Repositories;
using Mini_Shop.Interfaces.Services;
using Mini_Shop.Services.Repositories;
using Mini_Shop.Services.Service;

namespace Mini_Shop
{
    class Program
    {
        static void Main(string[] args)
        {

            IStorage<User> userStorage = new InMemoryStorage<User>();
            IStorage<Product> productStorage = new InMemoryStorage<Product>();
            IStorage<Cart> cartStorage = new InMemoryStorage<Cart>();
            IStorage<Order> orderStorage = new InMemoryStorage<Order>();


            IUserRepositori userRepository = new UserRepositori(userStorage);
            IProductRepositori productRepository = new ProductRepositori(productStorage);
            ICartRepositori cartRepository = new CartRepositori(cartStorage);
            IOrderRepositori orderRepository = new OrderRepositori(orderStorage);

            IUserService userService = new UserService(userRepository);
            IAuthenticationService authenticationService =
                new AuthenticationService(userService);

            IProductService productService =
                new ProductService(productRepository);

            ICartService cartService =
                new CartService(cartRepository, productService);

            IOrderService orderService =
                new OrderService(orderRepository);

            SeedData seedData = new SeedData(
       productService,
       userRepository);

            seedData.Initialize();


            SeedProducts(productService);

            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== MINI SHOP =====");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("0. Exit");
                Console.Write("Select: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Register(authenticationService);
                        break;

                    case "2":
                        User? user = Login(authenticationService);

                        if (user != null)
                        {
                            CustomerMenu(
                                user,
                                productService,
                                cartService,
                                orderService);
                        }
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
        }

        static void Register(IAuthenticationService authenticationService)
        {
            Console.Clear();

            Console.WriteLine("===== REGISTER =====");

            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            bool result = authenticationService.Register(username, password);

            Console.WriteLine(result
                ? "Registration successful."
                : "Registration failed. Username may already exist.");

            Pause();
        }

        static User? Login(IAuthenticationService authenticationService)
        {
            Console.Clear();

            Console.WriteLine("===== LOGIN =====");

            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            User? user = authenticationService.Login(username, password);

            if (user == null)
            {
                Console.WriteLine("Invalid username or password.");
                Pause();
                return null;
            }

            Console.WriteLine($"Welcome {user.UserName}!");
            Pause();

            return user;
        }

        static void CustomerMenu(
            User user,
            IProductService productService,
            ICartService cartService,
            IOrderService orderService)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine($"===== CUSTOMER PANEL ({user.UserName}) =====");
                Console.WriteLine("1. Show Products");
                Console.WriteLine("2. Add Product To Cart");
                Console.WriteLine("3. Show Cart");
                Console.WriteLine("4. Checkout");
                Console.WriteLine("5. Order History");
                Console.WriteLine("0. Logout");
                Console.Write("Select: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowProducts(productService);
                        break;

                    case "2":
                        AddProductToCart(user, productService, cartService);
                        break;

                    case "3":
                        ShowCart(user, cartService);
                        break;

                    case "4":
                        Checkout(user, cartService, orderService);
                        break;

                    case "5":
                        ShowOrderHistory(user, orderService);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
        }

        static void SeedProducts(IProductService productService)
        {
            productService.AddProduct(new Product
            {
                ProductName = "Laptop",
                Price = 45000000,
                Category = Category.Digital,
                ProductStatus = ProductStatus.InStock
            });

            productService.AddProduct(new Product
            {
                ProductName = "Mouse",
                Price = 500000,
                Category = Category.Electronics,
                ProductStatus = ProductStatus.InStock
            });

            productService.AddProduct(new Product
            {
                ProductName = "Keyboard",
                Price = 1200000,
                Category = Category.Electronics,
                ProductStatus = ProductStatus.InStock
            });

            productService.AddProduct(new Product
            {
                ProductName = "Programming Book",
                Price = 800000,
                Category = Category.Book,
                ProductStatus = ProductStatus.InStock
            });
        }

        static void ShowProducts(IProductService productService)
        {
            Console.Clear();

            Console.WriteLine("===== PRODUCTS =====");

            foreach (Product product in productService.GetProducts())
            {
                if (product.ProductStatus != ProductStatus.InStock)
                    continue;

                Console.WriteLine(
                    $"ID: {product.Id} | " +
                    $"Name: {product.ProductName} | " +
                    $"Price: {product.Price:N0} | " +
                    $"Category: {product.Category}");
            }

            Pause();
        }

        static void AddProductToCart(
            User user,
            IProductService productService,
            ICartService cartService)
        {
            Console.Clear();

            Console.WriteLine("===== ADD PRODUCT =====");

            foreach (Product product in productService.GetProducts())
            {
                if (product.ProductStatus == ProductStatus.InStock)
                {
                    Console.WriteLine(
                        $"{product.Id}. {product.ProductName} - {product.Price:N0}");
                }
            }


            Console.Write("Product ID: ");

            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("Invalid product ID.");
                Pause();
                return;
            }

            Console.Write("Quantity: ");

            if (!int.TryParse(Console.ReadLine(), out int quantity))
            {
                Console.WriteLine("Invalid quantity.");
                Pause();
                return;
            }

            bool result = cartService.AddProduct(
                user.Id,
                productId,
                quantity);

            Console.WriteLine(result
                ? "Product added to cart."
                : "Could not add product to cart.");

            Pause();
        }

        static void ShowCart(User user, ICartService cartService)
        {
            Console.Clear();

            Console.WriteLine("===== SHOPPING CART =====");

            Cart? cart = cartService.GetCart(user.Id);

            if (cart == null || cart.Items.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                Pause();
                return;
            }

            foreach (CartItem item in cart.Items)
            {
                Console.WriteLine(
                    $"{item.Product.ProductName} | " +
                    $"Price: {item.UnitPrice:N0} | " +
                    $"Quantity: {item.Quantity} | " +
                    $"Total: {item.TotalPrice:N0}");
            }

            decimal total = 0;

            foreach (CartItem item in cart.Items)
            {
                total += item.TotalPrice;
            }

            Console.WriteLine("---------------------------");
            Console.WriteLine($"Total Amount: {total:N0}");

            Pause();
        }

        static void Checkout(
            User user,
            ICartService cartService,
            IOrderService orderService)
        {
            Console.Clear();

            Console.WriteLine("===== CHECKOUT =====");

            Cart? cart = cartService.GetCart(user.Id);

            if (cart == null || cart.Items.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                Pause();
                return;
            }

            List<OrderItem> orderItems = new List<OrderItem>();
            List<int> purchasedProductIds = new List<int>();

            foreach (CartItem item in cart.Items)
            {
                OrderItem orderItem = new OrderItem(
                    item.Product.Id,
                    item.Product.ProductName,
                    item.UnitPrice,
                    item.Quantity);

                orderItems.Add(orderItem);
                purchasedProductIds.Add(item.Product.Id);
            }

            Order? order = orderService.CreateOrder(
                user.Id,
                orderItems);

            if (order == null)
            {
                Console.WriteLine("Order creation failed.");
                Pause();
                return;
            }

            foreach (int productId in purchasedProductIds)
            {
                cartService.RemoveProduct(user.Id, productId);
            }

            Console.WriteLine("Order completed successfully!");
            Console.WriteLine($"Order ID: {order.Id}");
            Console.WriteLine($"Order Date: {order.OrderDate}");
            Console.WriteLine($"Total Amount: {order.TotalAmount:N0}");

            Pause();
        }

        static void ShowOrderHistory(
            User user,
            IOrderService orderService)
        {
            Console.Clear();

            Console.WriteLine("===== ORDER HISTORY =====");

            List<Order> orders = orderService.GetCustomerOrder(user.Id);

            if (orders.Count == 0)
            {
                Console.WriteLine("No previous orders.");
                Pause();
                return;
            }

            foreach (Order order in orders)
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine($"Order ID: {order.Id}");
                Console.WriteLine($"Date: {order.OrderDate}");
                Console.WriteLine($"Total: {order.TotalAmount:N0}");

                foreach (OrderItem item in order.Items)
                {
                    Console.WriteLine(
                        $"{item.ProductName} | " +
                        $"{item.Quantity} x {item.UnitPrice:N0} = " +
                        $"{item.TotalPrice:N0}");
                }
            }

            Pause();
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}



