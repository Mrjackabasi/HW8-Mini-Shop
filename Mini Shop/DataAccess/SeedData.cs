
using Mini_Shop.Domain.Entities;
using Mini_Shop.Domain.Enums;
using Mini_Shop.Interfaces.Repositories;
using Mini_Shop.Interfaces.Services;

namespace Mini_Shop.DataAccess
{
    public class SeedData
    {
        private readonly IProductService _productService;
        private readonly IUserRepositori _userRepository;

        public SeedData(
            IProductService productService,
            IUserRepositori userRepository)
        {
            _productService = productService;
            _userRepository = userRepository;
        }

        public void Initialize()
        {
            List<User> users=_userRepository.GetAll();
            if(users.Count > 0) {return; }
            Admin admin = CreateAdmin();

            CreateProducts(admin.Id);

            CreateCustomers();
        }

        private Admin CreateAdmin()
        {
            Admin admin = new Admin
            {
                UserName = "hosein",
                Email = "hosein@gmail.com",
                PhoneNumber = "09120000001",
                Password = "123456",
                AccountStatus = AccountStatus.Active,
                Role = UserRole.Admin
            };

            _userRepository.AddUser(admin);

            return admin;
        }

        private void CreateProducts(int adminId)
        {
            // Electronics
            _productService.AddProduct(adminId, new Product
            {
                ProductName = "Laptop",
                Price = 45000000,
                Category = Category.Electronics,
                ProductStatus = ProductStatus.InStock
            });

            _productService.AddProduct(adminId, new Product
            {
                ProductName = "Mobile",
                Price = 25000000,
                Category = Category.Electronics,
                ProductStatus = ProductStatus.InStock
            });

            // Clothing
            _productService.AddProduct(adminId, new Product
            {
                ProductName = "T-Shirt",
                Price = 500000,
                Category = Category.Clothing,
                ProductStatus = ProductStatus.InStock
            });

            _productService.AddProduct(adminId, new Product
            {
                ProductName = "Jeans",
                Price = 1200000,
                Category = Category.Clothing,
                ProductStatus = ProductStatus.OutOfStock
            });

            // Food
            _productService.AddProduct(adminId, new Product
            {
                ProductName = "Rice",
                Price = 1500000,
                Category = Category.Food,
                ProductStatus = ProductStatus.InStock
            });

            _productService.AddProduct(adminId, new Product
            {
                ProductName = "Chocolate",
                Price = 250000,
                Category = Category.Food,
                ProductStatus = ProductStatus.InStock
            });

            // Book
            _productService.AddProduct(adminId, new Product
            {
                ProductName = "Clean Code",
                Price = 850000,
                Category = Category.Book,
                ProductStatus = ProductStatus.InStock
            });

            _productService.AddProduct(adminId, new Product
            {
                ProductName = "C# Programming",
                Price = 950000,
                Category = Category.Book,
                ProductStatus = ProductStatus.OutOfStock
            });

            // Digital
            _productService.AddProduct(adminId, new Product
            {
                ProductName = "Windows License",
                Price = 3000000,
                Category = Category.Digital,
                ProductStatus = ProductStatus.InStock
            });

            _productService.AddProduct(adminId, new Product
            {
                ProductName = "Antivirus",
                Price = 1200000,
                Category = Category.Digital,
                ProductStatus = ProductStatus.InStock
            });
        }

        private void CreateCustomers()
        {
            Customer customer1 = new Customer
            {
                UserName = "ali",
                Email = "ali@gmail.com",
                PhoneNumber = "09120000002",
                Password = "123456",
                AccountStatus = AccountStatus.Active,
                CustomerStatus = CustomerStatus.RegularCustomer,
                Role = UserRole.Customer
            };

            Customer customer2 = new Customer
            {
                UserName = "reza",
                Email = "reza@gmail.com",
                PhoneNumber = "09120000003",
                Password = "123456",
                AccountStatus = AccountStatus.Active,
                CustomerStatus = CustomerStatus.VipCustomer,
                Role = UserRole.Customer
            };

            Customer customer3 = new Customer
            {
                UserName = "sara",
                Email = "sara@gmail.com",
                PhoneNumber = "09120000004",
                Password = "123456",
                AccountStatus = AccountStatus.InActive,
                CustomerStatus = CustomerStatus.RegularCustomer,
                Role = UserRole.Customer
            };

            Customer customer4 = new Customer
            {
                UserName = "mohammad",
                Email = "mohammad@gmail.com",
                PhoneNumber = "09120000005",
                Password = "123456",
                AccountStatus = AccountStatus.Active,
                CustomerStatus = CustomerStatus.VipCustomer,
                Role = UserRole.Customer
            };

            Customer customer5 = new Customer
            {
                UserName = "zahra",
                Email = "zahra@gmail.com",
                PhoneNumber = "09120000006",
                Password = "123456",
                AccountStatus = AccountStatus.InActive,
                CustomerStatus = CustomerStatus.VipCustomer,
                Role = UserRole.Customer
            };

            _userRepository.AddUser(customer1);
            _userRepository.AddUser(customer2);
            _userRepository.AddUser(customer3);
            _userRepository.AddUser(customer4);
            _userRepository.AddUser(customer5);
        }
    }
}
