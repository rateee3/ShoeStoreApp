using System;
using System.Collections.Generic;

namespace ShoeStoreApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Login { get; set; }
        public string RoleName { get; set; }
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public int SubcategoryId { get; set; }
        public int TotalQuantity { get; set; }
        public string CategoryName { get; set; }
        public string SubcategoryName { get; set; }
        public string Name { get; set; }
        public string Production { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string Composition { get; set; }
        public decimal Price { get; set; }
        public bool HasDiscount { get; set; }
        public decimal FinalPrice => HasDiscount ? Price * 0.75m : Price;
    }

    public class StockItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int SizeId { get; set; }
        public int Quantity { get; set; }
        public decimal SizeValue { get; set; }
    }

    public class CartItem
    {
        public int ProductId { get; set; }
        public int SizeId { get; set; }
        public int Quantity { get; set; }
        public string ProductName { get; set; }
        public string Production { get; set; }
        public decimal SizeValue { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Sum => UnitPrice * Quantity;
    }

    public class OrderItem
    {
        public int ProductId { get; set; }
        public int SizeId { get; set; }
        public int Quantity { get; set; }
        public string ProductName { get; set; }
        public decimal SizeValue { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Sum => UnitPrice * Quantity;
    }

    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public string UserFullName { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal TotalSum
        {
            get
            {
                decimal s = 0;
                foreach (var i in Items) s += i.Sum;
                return s;
            }
        }
    }
}