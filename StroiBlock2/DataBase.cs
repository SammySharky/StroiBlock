using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using StroiBlock2.Models;

namespace StroiBlock2
{
    internal static class DataBase
    {
        public static string connStr = @"Data Source=109.233.236.26;Initial Catalog=SBShopDB;User ID=stud;Password=123456789;Encrypt=True;TrustServerCertificate=True";

        public static DataTable LoadTable(string tableName)
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                try
                {
                    connection.Open();
                    string query = $"SELECT * FROM {tableName}";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Ошибка SQL при загрузке таблицы '{tableName}':\n{ex.Message}\nКод ошибки: {ex.Number}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"SQL Exception in LoadTable ({tableName}): {ex.ToString()}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Неизвестная ошибка при загрузке таблицы '{tableName}': {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"General Exception in LoadTable ({tableName}): {ex.ToString()}");
                }
            }
            return dataTable;
        }

        public static void UpdateTable(string tableName, DataTable dataTable)
        {
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                try
                {
                    connection.Open();
                    string selectQuery = $"SELECT * FROM {tableName}";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(selectQuery, connection))
                    {
                        adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                        using (SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter))
                        {
                            Debug.WriteLine($"\n--- SqlCommandBuilder для таблицы: {tableName} ---");
                            try { Debug.WriteLine($"INSERT Command: {commandBuilder.GetInsertCommand(true).CommandText}"); } catch (Exception ex) { Debug.WriteLine($"Failed to get INSERT command for {tableName}: {ex.Message}"); }
                            try { Debug.WriteLine($"UPDATE Command: {commandBuilder.GetUpdateCommand(true).CommandText}"); } catch (Exception ex) { Debug.WriteLine($"Failed to get UPDATE command for {tableName}: {ex.Message}"); }
                            try { Debug.WriteLine($"DELETE Command: {commandBuilder.GetDeleteCommand(true).CommandText}"); } catch (Exception ex) { Debug.WriteLine($"Failed to get DELETE command for {tableName}: {ex.Message}"); }
                            Debug.WriteLine("--------------------------------------------------\n");

                            int rowsAffected = adapter.Update(dataTable);
                            Debug.WriteLine($"UpdateTable for {tableName}: {rowsAffected} rows affected.");
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show($"Ошибка SQL при сохранении изменений в таблице '{tableName}':\n{sqlEx.Message}\nКод ошибки: {sqlEx.Number}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"SQL Exception in UpdateTable ({tableName}): {sqlEx.ToString()}");
                }
                catch (InvalidOperationException ioEx)
                {
                    MessageBox.Show($"Ошибка операции при сохранении изменений в таблице '{tableName}':\n{ioEx.Message}\n\nВозможные причины:\n1. Отсутствует первичный ключ в таблице '{tableName}' в базе данных.\n2. SELECT-запрос для SqlCommandBuilder некорректен (например, не выбирает первичный ключ).", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"Invalid Operation Exception in UpdateTable ({tableName}): {ioEx.ToString()}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Неизвестная ошибка при сохранении изменений в таблице '{tableName}': {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"General Exception in UpdateTable ({tableName}): {ex.ToString()}");
                }
            }
        }

        public static List<Category> GetCategories()
        {
            List<Category> categories = new List<Category>();
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                string query = "SELECT CategoryID, Название FROM Категории ORDER BY Название";
                SqlCommand command = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["Название"].ToString()
                        });
                    }
                    reader.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Ошибка SQL при загрузке категорий: {ex.Message}\nКод ошибки: {ex.Number}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"SQL Exception in GetCategories: {ex.ToString()}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Неизвестная ошибка при загрузке категорий: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"General Exception in GetCategories: {ex.ToString()}");
                }
            }
            return categories;
        }

        public static List<Product> GetProductsByCategoryId(int categoryId)
        {
            List<Product> products = new List<Product>();
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                string query = "SELECT ProductID, Название, Описание, Стоимость, CategoryID, Количество FROM Продукция WHERE CategoryID = @CategoryID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CategoryID", categoryId);
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductID = Convert.ToInt32(reader["ProductID"]),
                            ProductName = reader["Название"].ToString(),
                            Description = reader["Описание"].ToString(),
                            Price = Convert.ToDecimal(reader["Стоимость"]),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            StockQuantity = Convert.ToInt32(reader["Количество"])
                        });
                    }
                    reader.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Ошибка SQL при загрузке продуктов для категории {categoryId}: {ex.Message}\nКод ошибки: {ex.Number}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"SQL Exception in GetProductsByCategoryId ({categoryId}): {ex.ToString()}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Неизвестная ошибка при загрузке продуктов для категории {categoryId}: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"General Exception in GetProductsByCategoryId ({categoryId}): {ex.ToString()}");
                }
            }
            return products;
        }

        public static bool SaveOrder(List<OrderItem> cartItems, out int orderId)
        {
            orderId = -1;

            if (!UserSession.IsLoggedIn || UserSession.UserId <= 0)
            {
                MessageBox.Show("Для оформления заказа необходимо войти в систему.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cartItems == null || cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Невозможно оформить заказ.", "Пустая корзина", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int currentUserId = UserSession.UserId;
            decimal totalAmount = cartItems.Sum(item => item.TotalItemPrice);

            using (SqlConnection connection = new SqlConnection(connStr))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    string orderQuery = "INSERT INTO Заказы (UserID, Дата_заказа, Общая_стоимость, Статус_заказа) VALUES (@UserID, @OrderDate, @TotalAmount, @OrderStatus); SELECT SCOPE_IDENTITY();";
                    SqlCommand orderCommand = new SqlCommand(orderQuery, connection, transaction);
                    orderCommand.Parameters.AddWithValue("@UserID", currentUserId);
                    orderCommand.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                    orderCommand.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    orderCommand.Parameters.AddWithValue("@OrderStatus", "На рассмотрении");
                    orderId = Convert.ToInt32(orderCommand.ExecuteScalar());

                    string detailQuery = "INSERT INTO Детали_заказов (OrderID, ProductID, Количество, Стоимость) VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice)";
                    foreach (var item in cartItems)
                    {
                        SqlCommand detailCommand = new SqlCommand(detailQuery, connection, transaction);
                        detailCommand.Parameters.AddWithValue("@OrderID", orderId);
                        detailCommand.Parameters.AddWithValue("@ProductID", item.ProductID);
                        detailCommand.Parameters.AddWithValue("@Quantity", item.Quantity);
                        detailCommand.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                        detailCommand.ExecuteNonQuery();

                        string updateStockQuery = "UPDATE Продукция SET Количество = Количество - @Quantity WHERE ProductID = @ProductID AND Количество >= @Quantity";
                        SqlCommand updateStockCommand = new SqlCommand(updateStockQuery, connection, transaction);
                        updateStockCommand.Parameters.AddWithValue("@Quantity", item.Quantity);
                        updateStockCommand.Parameters.AddWithValue("@ProductID", item.ProductID);
                        int rowsAffected = updateStockCommand.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new Exception($"Недостаточно товара на складе для продукта '{item.ProductName}'. Пожалуйста, проверьте наличие товара.");
                        }
                    }

                    transaction.Commit();
                    Debug.WriteLine($"Order {orderId} saved successfully for UserID {currentUserId}.");
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"Exception in SaveOrder for UserID {currentUserId}: {ex.ToString()}");
                    orderId = -1;
                    return false;
                }
            }
        }

        public static List<UserOrder> GetUserOrders()
        {
            List<UserOrder> orders = new List<UserOrder>();

            if (!UserSession.IsLoggedIn || UserSession.UserId <= 0)
            {
                MessageBox.Show("Для просмотра заказов необходимо войти в систему.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return orders;
            }

            int currentUserId = UserSession.UserId;

            using (SqlConnection connection = new SqlConnection(connStr))
            {
                connection.Open();
                string query = "SELECT OrderID, Дата_заказа, Общая_стоимость, Статус_заказа FROM Заказы WHERE UserID = @UserID ORDER BY Дата_заказа DESC";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserID", currentUserId);

                try
                {
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        UserOrder order = new UserOrder
                        {
                            OrderID = Convert.ToInt32(reader["OrderID"]),
                            OrderDate = Convert.ToDateTime(reader["Дата_заказа"]),
                            TotalAmount = Convert.ToDecimal(reader["Общая_стоимость"]),
                            OrderStatus = reader["Статус_заказа"].ToString()
                        };
                        orders.Add(order);
                    }
                    reader.Close();

                    foreach (var order in orders)
                    {
                        order.Details = GetOrderDetails(order.OrderID, connection);
                    }
                    Debug.WriteLine($"Loaded {orders.Count} orders for UserID {currentUserId}.");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Ошибка SQL при загрузке ваших заказов: {ex.Message}\nКод ошибки: {ex.Number}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"SQL Exception in GetUserOrders for UserID {currentUserId}: {ex.ToString()}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Неизвестная ошибка при загрузке ваших заказов: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"General Exception in GetUserOrders for UserID {currentUserId}: {ex.ToString()}");
                }
            }
            return orders;
        }

        internal static List<OrderItem> GetOrderDetails(int orderId, SqlConnection existingConnection)
        {
            List<OrderItem> details = new List<OrderItem>();
            string query = "SELECT od.ProductID, p.Название, od.Количество, od.Стоимость FROM Детали_заказов od JOIN Продукция p ON od.ProductID = p.ProductID WHERE od.OrderID = @OrderID";
            SqlCommand command = new SqlCommand(query, existingConnection);
            command.Parameters.AddWithValue("@OrderID", orderId);

            try
            {
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    details.Add(new OrderItem
                    {
                        ProductID = Convert.ToInt32(reader["ProductID"]),
                        ProductName = reader["Название"].ToString(),
                        Quantity = Convert.ToInt32(reader["Количество"]),
                        UnitPrice = Convert.ToDecimal(reader["Стоимость"])
                    });
                }
                reader.Close();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"SQL Exception in GetOrderDetails for OrderID {orderId}: {ex.ToString()}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"General Exception in GetOrderDetails for OrderID {orderId}: {ex.ToString()}");
            }
            return details;
        }
    }
}

namespace StroiBlock2.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
    }
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryID { get; set; }
        public int StockQuantity { get; set; }
    }

    public class OrderItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalItemPrice => Quantity * UnitPrice;
    }

    public class UserOrder
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public List<OrderItem> Details { get; set; } = new List<OrderItem>();
    }

    public static class UserSession
    {
        public static bool IsLoggedIn { get; private set; }
        public static int UserId { get; private set; }
        public static string Username { get; private set; }
        public static string fullName { get; private set; }
        public static void Login(int userId, string username, string fullName)
        {
            UserId = userId;
            Username = username;
            IsLoggedIn = true;
            UserSession.fullName = fullName;
            Debug.WriteLine($"User '{username}' (ID: {userId}) logged in. ФИО: '{fullName}'");
        }
        public static void Logout()
        {
            Debug.WriteLine($"User '{Username}' (ID: {UserId}) logged out.");
            UserId = 0;
            Username = null;
            IsLoggedIn = false;
            UserSession.fullName = null;
        }
    }
}