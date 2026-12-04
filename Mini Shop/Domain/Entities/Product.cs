using Mini_Shop.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.AccessControl;
using System.Text;

namespace Mini_Shop.Domain.Entities
{
    public class Product:BaseEntities
    {

        public string  ProductName   { get; set; }
        public decimal Price { get; set; }
        public ProductStatus ProductStatus { get; set; }
        public Category Category { get; set; }



    }
}
