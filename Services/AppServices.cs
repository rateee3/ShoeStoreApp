using System.Collections.Generic;
using System.Linq;
using ShoeStoreApp.Data;
using ShoeStoreApp.Models;

namespace ShoeStoreApp.Services
{
    public class CatalogService
    {
        private readonly ProductRepository _products = new ProductRepository();
        public List<Product> Load() => _products.GetCatalog();
        public List<StockItem> GetStock(int id) => _products.GetStock(id);
        public List<Category> GetCategories() => _products.GetCategories();

        public List<Product> Filter(List<Product> source, string search, string category, bool sortAsc)
        {
            IEnumerable<Product> q = source;
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(p => p.Name.IndexOf(search, System.StringComparison.OrdinalIgnoreCase) >= 0);
            if (!string.IsNullOrWhiteSpace(category) && category != "Все категории")
                q = q.Where(p => p.CategoryName == category);
            q = sortAsc ? q.OrderBy(p => p.FinalPrice) : q.OrderByDescending(p => p.FinalPrice);
            return q.ToList();
        }
    }

    public class CartService
    {
        private readonly List<CartItem> _items = new List<CartItem>();
        public IReadOnlyList<CartItem> Items => _items;
        public decimal Total => _items.Sum(i => i.Sum);

        public void Add(Product p, StockItem size, int qty)
        {
            if (qty <= 0) return;
            var ex = _items.FirstOrDefault(i => i.ProductId == p.Id && i.SizeId == size.SizeId);
            if (ex != null) { ex.Quantity += qty; return; }
            _items.Add(new CartItem
            {
                ProductId = p.Id, SizeId = size.SizeId, ProductName = p.Name,
                Production = p.Production, SizeValue = size.SizeValue,
                Quantity = qty, UnitPrice = p.FinalPrice
            });
        }
        public void Remove(CartItem it) => _items.Remove(it);
        public void Clear() => _items.Clear();
    }

    public class OrderService
    {
        private readonly OrderRepository _orders = new OrderRepository();
        public List<Order> GetAll() => _orders.GetAll();
        public int Place(int userId, IEnumerable<CartItem> items) => _orders.CreateOrder(userId, items);
        public void Delete(int id) => _orders.Delete(id);
        public void UpdateDate(int id, System.DateTime dt) => _orders.UpdateDate(id, dt);
        public void UpdateItemQuantity(int o, int p, int s, int q) => _orders.UpdateItemQuantity(o, p, s, q);
    }
}