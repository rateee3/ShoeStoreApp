using System;
using System.Collections.Generic;
using Npgsql;
using ShoeStoreApp.Models;

namespace ShoeStoreApp.Data
{
    public class UserRepository
    {
        public User FindByLogin(string login)
        {
            const string sql = @"
                SELECT u.id, u.last_name, u.first_name, u.middle_name, u.login, r.name
                FROM users u JOIN roles r ON r.id = u.role_id WHERE u.login = @login";
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new User
                    {
                        Id = r.GetInt32(0),
                        LastName = r.GetString(1),
                        FirstName = r.GetString(2),
                        MiddleName = r.IsDBNull(3) ? null : r.GetString(3),
                        Login = r.GetString(4),
                        RoleName = r.GetString(5)
                    };
                }
            }
        }
    }

    public class ProductRepository
    {
        public List<Product> GetCatalog()
        {
            const string sql = @"
                SELECT p.id, p.subcategory_id, c.name, sc.name, p.name, p.production,
                       p.image, p.description, p.composition, p.price,
                       COALESCE((SELECT SUM(quantity) FROM stock_items WHERE product_id = p.id),0),
                       CASE WHEN EXISTS (
                            SELECT 1 FROM order_items oi JOIN orders o ON o.id = oi.order_id
                            WHERE oi.product_id = p.id
                              AND o.order_date >= date_trunc('month', now()) - interval '1 month'
                              AND o.order_date <  date_trunc('month', now())
                       ) THEN false ELSE true END
                FROM products p
                JOIN subcategories sc ON sc.id = p.subcategory_id
                JOIN categories c ON c.id = sc.category_id
                ORDER BY c.name, sc.name, p.name";
            var list = new List<Product>();
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    list.Add(new Product
                    {
                        Id = r.GetInt32(0),
                        SubcategoryId = r.GetInt32(1),
                        CategoryName = r.GetString(2),
                        SubcategoryName = r.GetString(3),
                        Name = r.GetString(4),
                        Production = r.IsDBNull(5) ? null : r.GetString(5),
                        Image = r.IsDBNull(6) ? null : r.GetString(6),
                        Description = r.IsDBNull(7) ? null : r.GetString(7),
                        Composition = r.IsDBNull(8) ? null : r.GetString(8),
                        Price = r.GetDecimal(9),
                        TotalQuantity = r.GetInt32(10),
                        HasDiscount = r.GetBoolean(11)
                    });
            return list;
        }

        public List<StockItem> GetStock(int productId)
        {
            var list = new List<StockItem>();
            const string sql = @"SELECT s.id, s.product_id, s.size_id, sz.value, s.quantity
                                 FROM stock_items s JOIN sizes sz ON sz.id = s.size_id
                                 WHERE s.product_id = @pid ORDER BY sz.value";
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@pid", productId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new StockItem
                        {
                            Id = r.GetInt32(0), ProductId = r.GetInt32(1), SizeId = r.GetInt32(2),
                            SizeValue = r.GetDecimal(3), Quantity = r.GetInt32(4)
                        });
            }
            return list;
        }

        public List<Category> GetCategories()
        {
            var list = new List<Category>();
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand("SELECT id, name FROM categories ORDER BY name", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) list.Add(new Category { Id = r.GetInt32(0), Name = r.GetString(1) });
            return list;
        }

        public int Insert(Product p)
        {
            const string sql = @"INSERT INTO products
                (subcategory_id,name,production,image,description,composition,price)
                VALUES (@sid,@n,@p,@i,@d,@c,@pr) RETURNING id";
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sid", p.SubcategoryId);
                cmd.Parameters.AddWithValue("@n", p.Name);
                cmd.Parameters.AddWithValue("@p", (object)p.Production ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@i", (object)p.Image ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@d", (object)p.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@c", (object)p.Composition ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@pr", p.Price);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Product p)
        {
            const string sql = @"UPDATE products SET subcategory_id=@sid, name=@n, production=@p,
                                 image=@i, description=@d, composition=@c, price=@pr WHERE id=@id";
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sid", p.SubcategoryId);
                cmd.Parameters.AddWithValue("@n", p.Name);
                cmd.Parameters.AddWithValue("@p", (object)p.Production ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@i", (object)p.Image ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@d", (object)p.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@c", (object)p.Composition ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@pr", p.Price);
                cmd.Parameters.AddWithValue("@id", p.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand("DELETE FROM products WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public int GetSubcategoryId(string category, string subcategory)
        {
            const string sql = @"SELECT sc.id FROM subcategories sc
                                 JOIN categories c ON c.id = sc.category_id
                                 WHERE c.name=@c AND sc.name=@s LIMIT 1";
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@c", category);
                cmd.Parameters.AddWithValue("@s", subcategory);
                var o = cmd.ExecuteScalar();
                return o == null ? 0 : (int)o;
            }
        }
    }

    public class StockRepository
    {
        public void Upsert(int productId, int sizeId, int qty)
        {
            const string sql = @"INSERT INTO stock_items (product_id,size_id,quantity) VALUES (@p,@s,@q)
                                 ON CONFLICT (product_id,size_id) DO UPDATE SET quantity = stock_items.quantity + @q";
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@p", productId);
                cmd.Parameters.AddWithValue("@s", sizeId);
                cmd.Parameters.AddWithValue("@q", qty);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public class OrderRepository
    {
        public int CreateOrder(int userId, IEnumerable<CartItem> items)
        {
            using (var conn = Db.Open())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    int orderId;
                    using (var cmd = new NpgsqlCommand("INSERT INTO orders (user_id) VALUES (@u) RETURNING id", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@u", userId);
                        orderId = (int)cmd.ExecuteScalar();
                    }
                    foreach (var it in items)
                    {
                        using (var cmd = new NpgsqlCommand(
                            @"INSERT INTO order_items(order_id,product_id,size_id,quantity,unit_price)
                              VALUES (@o,@p,@s,@q,@u)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@o", orderId);
                            cmd.Parameters.AddWithValue("@p", it.ProductId);
                            cmd.Parameters.AddWithValue("@s", it.SizeId);
                            cmd.Parameters.AddWithValue("@q", it.Quantity);
                            cmd.Parameters.AddWithValue("@u", it.UnitPrice);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new NpgsqlCommand(
                            @"UPDATE stock_items SET quantity = quantity - @q WHERE product_id=@p AND size_id=@s", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@q", it.Quantity);
                            cmd.Parameters.AddWithValue("@p", it.ProductId);
                            cmd.Parameters.AddWithValue("@s", it.SizeId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                    return orderId;
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public List<Order> GetAll()
        {
            var dict = new Dictionary<int, Order>();
            const string sql = @"
                SELECT o.id, o.order_date, u.id, u.last_name||' '||u.first_name||' '||COALESCE(u.middle_name,''),
                       oi.product_id, p.name, oi.size_id, sz.value, oi.quantity, oi.unit_price
                FROM orders o
                JOIN users u ON u.id = o.user_id
                LEFT JOIN order_items oi ON oi.order_id = o.id
                LEFT JOIN products p ON p.id = oi.product_id
                LEFT JOIN sizes sz ON sz.id = oi.size_id
                ORDER BY o.id DESC, oi.id";
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    var id = r.GetInt32(0);
                    if (!dict.TryGetValue(id, out var o))
                    {
                        o = new Order { Id = id, OrderDate = r.GetDateTime(1), UserId = r.GetInt32(2), UserFullName = r.GetString(3) };
                        dict[id] = o;
                    }
                    if (!r.IsDBNull(4))
                        o.Items.Add(new OrderItem
                        {
                            ProductId = r.GetInt32(4),
                            ProductName = r.IsDBNull(5) ? "" : r.GetString(5),
                            SizeId = r.GetInt32(6),
                            SizeValue = r.IsDBNull(7) ? 0 : r.GetDecimal(7),
                            Quantity = r.GetInt32(8),
                            UnitPrice = r.GetDecimal(9)
                        });
                }
            }
            return new List<Order>(dict.Values);
        }

        public void Delete(int orderId)
        {
            using (var conn = Db.Open())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    using (var cmd = new NpgsqlCommand(
                        @"UPDATE stock_items s SET quantity = s.quantity + oi.quantity
                          FROM order_items oi
                          WHERE oi.order_id=@oid AND s.product_id=oi.product_id AND s.size_id=oi.size_id", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@oid", orderId);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new NpgsqlCommand("DELETE FROM orders WHERE id=@oid", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@oid", orderId);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public void UpdateDate(int orderId, DateTime date)
        {
            using (var conn = Db.Open())
            using (var cmd = new NpgsqlCommand("UPDATE orders SET order_date=@d WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@d", date);
                cmd.Parameters.AddWithValue("@id", orderId);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateItemQuantity(int orderId, int productId, int sizeId, int newQty)
        {
            using (var conn = Db.Open())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    int oldQty;
                    using (var cmd = new NpgsqlCommand(
                        @"SELECT quantity FROM order_items WHERE order_id=@o AND product_id=@p AND size_id=@s", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@o", orderId);
                        cmd.Parameters.AddWithValue("@p", productId);
                        cmd.Parameters.AddWithValue("@s", sizeId);
                        oldQty = (int)cmd.ExecuteScalar();
                    }
                    int delta = newQty - oldQty;
                    using (var cmd = new NpgsqlCommand(
                        @"UPDATE order_items SET quantity=@q WHERE order_id=@o AND product_id=@p AND size_id=@s", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@q", newQty);
                        cmd.Parameters.AddWithValue("@o", orderId);
                        cmd.Parameters.AddWithValue("@p", productId);
                        cmd.Parameters.AddWithValue("@s", sizeId);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new NpgsqlCommand(
                        @"UPDATE stock_items SET quantity = quantity - @d WHERE product_id=@p AND size_id=@s", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@d", delta);
                        cmd.Parameters.AddWithValue("@p", productId);
                        cmd.Parameters.AddWithValue("@s", sizeId);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }
    }
}