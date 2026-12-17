using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using ObuvStore.Models;

namespace ObuvStore.Services
{
    public class DatabaseService
    {
        private string connStr = @"Server=.\SQLEXPRESS;Database=ObuvDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public AppUser AuthenticateUser(string login, string password)
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            string sql = "SELECT Users.Id, Roles.Name, Users.LastName, Users.FirstName, Users.MiddleName " +
                         "FROM Users JOIN Roles ON Users.RoleId = Roles.Id WHERE Login = @l AND Password = @p";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@l", login);
            cmd.Parameters.AddWithValue("@p", password);

            SqlDataReader r = cmd.ExecuteReader();
            AppUser user = null;
            if (r.Read())
            {
                user = new AppUser();
                user.Id = r.GetInt32(0);
                user.RoleName = r.GetString(1);
                string mid = r.IsDBNull(4) ? "" : r.GetString(4);
                user.FullName = (r.GetString(2) + " " + r.GetString(3) + " " + mid).Trim();
            }
            conn.Close();
            return user;
        }

        public List<ProductItem> GetAllProducts()
        {
            List<ProductItem> list = new List<ProductItem>();
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            string sql = "SELECT p.Id, p.Article, p.CategoryId, c.Name, p.Name, p.Description, " +
                         "p.ManufacturerId, m.Name, p.SupplierId, s.Name, p.Price, p.UnitId, u.Name, " +
                         "ISNULL(SUM(ps.StockQuantity), 0), p.DiscountPercent, p.PhotoPath " +
                         "FROM Products p " +
                         "JOIN Categories c ON p.CategoryId = c.Id " +
                         "JOIN Manufacturers m ON p.ManufacturerId = m.Id " +
                         "JOIN Suppliers s ON p.SupplierId = s.Id " +
                         "JOIN Units u ON p.UnitId = u.Id " +
                         "LEFT JOIN ProductStocks ps ON p.Id = ps.ProductId " +
                         "GROUP BY p.Id, p.Article, p.CategoryId, c.Name, p.Name, p.Description, " +
                         "p.ManufacturerId, m.Name, p.SupplierId, s.Name, p.Price, p.UnitId, u.Name, p.DiscountPercent, p.PhotoPath";

            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                ProductItem p = new ProductItem();
                p.Id = r.GetInt32(0);
                p.Article = r.GetString(1);
                p.CategoryId = r.GetInt32(2);
                p.CategoryName = r.GetString(3);
                p.ProductName = r.GetString(4);
                p.Description = r.IsDBNull(5) ? "" : r.GetString(5);
                p.ManufacturerId = r.GetInt32(6);
                p.ManufacturerName = r.GetString(7);
                p.SupplierId = r.GetInt32(8);
                p.SupplierName = r.GetString(9);
                p.Price = r.GetDecimal(10);
                p.UnitId = r.GetInt32(11);
                p.UnitName = r.GetString(12);
                p.StockQuantity = r.GetInt32(13);
                p.DiscountPercent = r.GetByte(14);
                p.PhotoPath = r.IsDBNull(15) ? "" : r.GetString(15);
                list.Add(p);
            }
            conn.Close();
            return list;
        }

        public DataTable GetTable(string tableName)
        {
            SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, Name FROM " + tableName, conn);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public void SaveProduct(ProductItem p, bool isEdit)
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            string sql;
            if (isEdit)
            {
                sql = "UPDATE Products SET Name=@name, UnitId=@unit, Price=@price, SupplierId=@sup, " +
                      "ManufacturerId=@man, CategoryId=@cat, DiscountPercent=@disc, Description=@desc, PhotoPath=@photo WHERE Id=@id";
            }
            else
            {
                sql = "INSERT INTO Products (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, DiscountPercent, Description, PhotoPath) " +
                      "OUTPUT INSERTED.Id VALUES (@art, @name, @unit, @price, @sup, @man, @cat, @disc, @desc, @photo)";
            }

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.Parameters.AddWithValue("@art", "ART-" + DateTime.Now.ToString("HHmmssff"));
            cmd.Parameters.AddWithValue("@name", p.ProductName);
            cmd.Parameters.AddWithValue("@unit", p.UnitId);
            cmd.Parameters.AddWithValue("@price", p.Price);
            cmd.Parameters.AddWithValue("@sup", p.SupplierId);
            cmd.Parameters.AddWithValue("@man", p.ManufacturerId);
            cmd.Parameters.AddWithValue("@cat", p.CategoryId);
            cmd.Parameters.AddWithValue("@disc", (byte)p.DiscountPercent);
            cmd.Parameters.AddWithValue("@desc", p.Description == "" ? (object)DBNull.Value : p.Description);
            cmd.Parameters.AddWithValue("@photo", p.PhotoPath == "" ? (object)DBNull.Value : p.PhotoPath);

            int productId = p.Id;
            if (isEdit)
            {
                cmd.ExecuteNonQuery();
            }
            else
            {
                productId = (int)cmd.ExecuteScalar();
            }

            SqlCommand delStock = new SqlCommand("DELETE FROM ProductStocks WHERE ProductId = @id", conn);
            delStock.Parameters.AddWithValue("@id", productId);
            delStock.ExecuteNonQuery();

            SqlCommand insStock = new SqlCommand("INSERT INTO ProductStocks (ProductId, SizeId, StockQuantity) VALUES (@id, (SELECT TOP 1 Id FROM Sizes), @qty)", conn);
            insStock.Parameters.AddWithValue("@id", productId);
            insStock.Parameters.AddWithValue("@qty", p.StockQuantity);
            insStock.ExecuteNonQuery();

            conn.Close();
        }

        public bool CanDelete(int productId)
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM OrderItems WHERE ProductId = @id", conn);
            cmd.Parameters.AddWithValue("@id", productId);
            int count = (int)cmd.ExecuteScalar();
            conn.Close();
            return count == 0;
        }

        public void DeleteProduct(int productId)
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", productId);
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        public List<OrderItem> GetAllOrders()
        {
            List<OrderItem> list = new List<OrderItem>();
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            string sql = "SELECT o.Id, o.OrderNumber, o.OrderStatusId, s.Name, o.PickupPointId, " +
                         "p.PostalCode + ', ' + p.City + ', ' + p.Street + ', ' + ISNULL(p.Building, ''), " +
                         "o.OrderDate, o.DeliveryDate " +
                         "FROM Orders o " +
                         "JOIN OrderStatuses s ON o.OrderStatusId = s.Id " +
                         "JOIN PickupPoints p ON o.PickupPointId = p.Id";

            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                OrderItem item = new OrderItem();
                item.Id = r.GetInt32(0);
                item.OrderNumber = r.GetInt32(1);
                item.StatusId = r.GetInt32(2);
                item.StatusName = r.GetString(3);
                item.PickupPointId = r.GetInt32(4);
                item.PickupAddress = r.GetString(5).TrimEnd(',', ' ');
                item.OrderDate = r.GetDateTime(6);
                item.DeliveryDate = r.GetDateTime(7);
                list.Add(item);
            }

            conn.Close();
            return list;
        }

        public DataTable GetPickupPoints()
        {
            SqlConnection conn = new SqlConnection(connStr);
            string sql = "SELECT Id, PostalCode + ', ' + City + ', ' + Street + ', ' + ISNULL(Building, '') AS Name FROM PickupPoints";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public void SaveOrder(OrderItem order, int userId, bool isEdit)
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            string sql;
            if (isEdit)
            {
                sql = "UPDATE Orders SET OrderNumber=@num, OrderStatusId=@status, PickupPointId=@point, " +
                      "OrderDate=@odate, DeliveryDate=@ddate WHERE Id=@id";
            }
            else
            {
                sql = "INSERT INTO Orders (OrderNumber, UserId, PickupPointId, OrderStatusId, OrderDate, DeliveryDate, PickupCode) " +
                      "VALUES (@num, @user, @point, @status, @odate, @ddate, @code)";
            }

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", order.Id);
            cmd.Parameters.AddWithValue("@num", order.OrderNumber);
            cmd.Parameters.AddWithValue("@user", userId);
            cmd.Parameters.AddWithValue("@point", order.PickupPointId);
            cmd.Parameters.AddWithValue("@status", order.StatusId);
            cmd.Parameters.AddWithValue("@odate", order.OrderDate.Date);
            cmd.Parameters.AddWithValue("@ddate", order.DeliveryDate.Date);
            cmd.Parameters.AddWithValue("@code", new Random().Next(100, 999));

            cmd.ExecuteNonQuery();
            conn.Close();
        }

        public void DeleteOrder(int orderId)
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Orders WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", orderId);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
