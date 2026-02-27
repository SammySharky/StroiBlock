using OfficeOpenXml;
using StroiBlock2.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StroiBlock2.FolderMain
{

    public partial class CartManager : Form
    {

        EPPlusLicense license = new EPPlusLicense();

        public static string connStr = @"Data Source=109.233.236.26;Initial Catalog=SBShopDB;User ID=stud;Password=123456789;Encrypt=True;TrustServerCertificate=True";

        private List<CartItem> _cartItems;
        private DataGridView dgvCart;
        private Button btnBack;
        private Button btnOrder;
        private Label lblTotal;
        private Label lblTitle;

        public static List<CartItem> Items { get; private set; } = new List<CartItem>();

        public CartManager()
        {
            InitializeComponent();
            InitializeComponents();
            LoadCartData();
        }

        public CartManager(int userId) : this()
        {
        }

        private void InitializeComponents()
        {
            this.Text = "Корзина покупок";
            this.Size = new Size(700, 550);
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle = new Label
            {
                Text = "Ваша корзина",
                Location = new Point(20, 15),
                Size = new Size(300, 30),
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            this.Controls.Add(lblTitle);

            dgvCart = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(640, 300),
                ReadOnly = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Font = new Font("Arial", 9),
                EnableHeadersVisualStyles = false
            };

            dgvCart.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };

            dgvCart.DefaultCellStyle.SelectionBackColor = Color.FromArgb(189, 224, 254);
            dgvCart.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvCart.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Товар",
                DataPropertyName = "ProductName",
                Width = 200,
                ReadOnly = true
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Цена за шт.",
                DataPropertyName = "UnitPrice",
                Width = 100,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            var quantityColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Кол-во",
                DataPropertyName = "Quantity",
                Width = 80,
                ReadOnly = false
            };
            quantityColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCart.Columns.Add(quantityColumn);

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Сумма",
                DataPropertyName = "TotalItemPrice",
                Width = 100,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            var deleteColumn = new DataGridViewButtonColumn
            {
                HeaderText = "Удалить",
                Text = "❌",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            dgvCart.Columns.Add(deleteColumn);

            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
            dgvCart.CellClick += dgvCart_CellClick;
            dgvCart.CellValidating += dgvCart_CellValidating;

            lblTotal = new Label
            {
                Location = new Point(20, 380),
                Size = new Size(400, 30),
                Font = new Font("Arial", 14, FontStyle.Bold),
                Text = "Общая сумма: 0.00 руб.",
                ForeColor = Color.FromArgb(231, 76, 60)
            };

            btnBack = new Button
            {
                Location = new Point(20, 430),
                Size = new Size(120, 40),
                Text = "⬅️ Назад",
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += btnBack_Click;

            btnOrder = new Button
            {
                Location = new Point(540, 430),
                Size = new Size(120, 40),
                Text = "Заказать",
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnOrder.FlatAppearance.BorderSize = 0;
            btnOrder.Click += btnOrder_Click;

            this.Controls.AddRange(new Control[] { dgvCart, lblTotal, btnBack, btnOrder });
        }

        private void LoadCartData()
        {
            _cartItems = Items.ToList();
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cartItems;
            UpdateTotalAmount();
        }

        private void UpdateTotalAmount()
        {
            decimal total = _cartItems.Sum(item => item.TotalItemPrice);
            lblTotal.Text = $"Общая сумма: {total:N2} руб.";
        }

        public static void AddOrUpdateItem(int productId, string productName, decimal unitPrice, int quantity)
        {
            var existingItem = Items.FirstOrDefault(item => item.ProductID == productId);

            if (existingItem != null)
            {
                existingItem.Quantity = quantity;
            }
            else
            {
                Items.Add(new CartItem
                {
                    ProductID = productId,
                    ProductName = productName,
                    UnitPrice = unitPrice,
                    Quantity = quantity
                });
            }
        }

        public static decimal GetTotalAmount()
        {
            return Items.Sum(item => item.TotalItemPrice);
        }

        public static void ClearCart()
        {
            Items.Clear();
        }

        private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2 && e.RowIndex >= 0)
            {
                try
                {
                    var newQuantity = Convert.ToInt32(dgvCart.Rows[e.RowIndex].Cells[2].Value);
                    if (newQuantity <= 0)
                    {
                        MessageBox.Show("Количество должно быть больше 0.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        LoadCartData();
                        return;
                    }

                    var productId = _cartItems[e.RowIndex].ProductID;
                    var product = DataBase.GetProductsByCategoryId(1)
                        .FirstOrDefault(p => p.ProductID == productId);

                    if (product != null && newQuantity > product.StockQuantity)
                    {
                        MessageBox.Show($"Недостаточно товара на складе. Максимальное количество: {product.StockQuantity}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        LoadCartData();
                        return;
                    }

                    var item = Items.FirstOrDefault(i => i.ProductID == productId);
                    if (item != null)
                    {
                        item.Quantity = newQuantity;
                    }

                    UpdateTotalAmount();
                }
                catch (FormatException)
                {
                    MessageBox.Show("Введите корректное число.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadCartData();
                }
            }
        }

        private void dgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 4)
            {
                var productName = _cartItems[e.RowIndex].ProductName;
                DialogResult result = MessageBox.Show($"Удалить товар '{productName}' из корзины?", "Подтверждение удаления",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    var productId = _cartItems[e.RowIndex].ProductID;
                    Items.RemoveAll(item => item.ProductID == productId);
                    LoadCartData();

                    if (Items.Count == 0)
                    {
                        MessageBox.Show("Корзина пуста.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void dgvCart_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                if (!int.TryParse(e.FormattedValue.ToString(), out int value) || value <= 0)
                {
                    e.Cancel = true;
                    MessageBox.Show("Введите положительное целое число.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("Для оформления заказа необходимо войти в систему.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_cartItems == null || _cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Добавьте товары перед оформлением заказа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int orderId;

                List<OrderItem> orderItems = _cartItems.Select(cartItem => new OrderItem
                {
                    ProductID = cartItem.ProductID,
                    ProductName = cartItem.ProductName,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.UnitPrice
                }).ToList();

                bool orderSaved = DataBase.SaveOrder(orderItems, out orderId);

                if (orderSaved && orderId > 0)
                {
                    CreateExcelReceipt(orderId, _cartItems);

                    MessageBox.Show($"Заказ №{orderId} успешно оформлен!\nТоварный чек сохранен в файл.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearCart();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении заказа в базу данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Debug.WriteLine($"Error in btnOrder_Click: {ex}");
            }
        }

        private string GetUserFullName()
        {
            try
            {
                using (var connection = new System.Data.SqlClient.SqlConnection(connStr))
                {
                    connection.Open();
                    string query = "SELECT ФИО FROM Пользователи WHERE UserID = @UserID";
                    using (var command = new System.Data.SqlClient.SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", UserSession.UserId);
                        var result = command.ExecuteScalar();
                        return result?.ToString() ?? UserSession.Username;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting user full name: {ex}");
                return UserSession.Username;
            }
        }

        private void CreateExcelReceipt(int orderId, List<CartItem> items)
        {
            string userFullName = GetUserFullName();
            string filename = $"Товарный_чек_Заказ_{orderId}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                Title = "Сохранить товарный чек",
                FileName = filename,
                AddExtension = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    FileInfo fileInfo = new FileInfo(sfd.FileName);

                    using (ExcelPackage package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet receiptSheet = package.Workbook.Worksheets.Add("Товарный чек");

                        receiptSheet.Cells.Style.Font.Name = "Arial";
                        receiptSheet.Cells.Style.Font.Size = 10;

                        int currentRow = 1;

                        receiptSheet.Cells[currentRow, 1].Value = "Продавец: ООО «СтройБлок»";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        currentRow++;

                        receiptSheet.Cells[currentRow, 1].Value = "ИНН: 220910029306, Наименование: ИП Терехов Е. Н.";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        currentRow++;

                        receiptSheet.Cells[currentRow, 1].Value = "Адрес продавца: 658200, Алтайский край, г Рубцовск, пер Гражданский, д. 16, кв. 54";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        currentRow++;
                        currentRow++;

                        receiptSheet.Cells[currentRow, 1].Value = $"Товарный чек Номер {orderId} от «{DateTime.Now:dd}» {GetMonthName(DateTime.Now.Month)} {DateTime.Now:yyyy}г.";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        receiptSheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        currentRow++;

                        receiptSheet.Cells[currentRow, 1].Value = $"Покупатель: {userFullName}";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        currentRow++;
                        currentRow++;

                        string[] headers = { "№", "Товар", "Ед.", "Цена", "Кол-во", "Сумма" };
                        for (int i = 0; i < headers.Length; i++)
                        {
                            var cell = receiptSheet.Cells[currentRow, i + 1];
                            cell.Value = headers[i];
                            cell.Style.Font.Bold = true;
                            cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                            cell.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        }
                        currentRow++;

                        int itemNumber = 1;
                        decimal totalAmount = 0;

                        foreach (var item in items)
                        {
                            receiptSheet.Cells[currentRow, 1].Value = itemNumber;
                            receiptSheet.Cells[currentRow, 2].Value = item.ProductName;
                            receiptSheet.Cells[currentRow, 3].Value = "шт";
                            receiptSheet.Cells[currentRow, 4].Value = item.UnitPrice;
                            receiptSheet.Cells[currentRow, 5].Value = item.Quantity;
                            receiptSheet.Cells[currentRow, 6].Value = item.TotalItemPrice;

                            receiptSheet.Cells[currentRow, 4].Style.Numberformat.Format = "#,##0.00";
                            receiptSheet.Cells[currentRow, 6].Style.Numberformat.Format = "#,##0.00";

                            for (int col = 1; col <= 6; col++)
                            {
                                receiptSheet.Cells[currentRow, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            }

                            totalAmount += item.TotalItemPrice;
                            itemNumber++;
                            currentRow++;
                        }

                        receiptSheet.Cells[currentRow, 1].Value = "Итого:";
                        receiptSheet.Cells[currentRow, 1, currentRow, 5].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        receiptSheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;

                        receiptSheet.Cells[currentRow, 6].Value = totalAmount;
                        receiptSheet.Cells[currentRow, 6].Style.Numberformat.Format = "#,##0.00";
                        receiptSheet.Cells[currentRow, 6].Style.Font.Bold = true;
                        receiptSheet.Cells[currentRow, 6].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        receiptSheet.Cells[currentRow, 6].Style.Fill.BackgroundColor.SetColor(Color.LightGreen);
                        receiptSheet.Cells[currentRow, 6].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        currentRow++;

                        receiptSheet.Cells[currentRow, 1].Value = $"Всего наименований {itemNumber - 1}, на сумму {totalAmount:#,##0.00} руб.";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        currentRow++;
                        currentRow++;

                        receiptSheet.Cells[currentRow, 1].Value = NumberToWordsRus(totalAmount);
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Italic = true;
                        currentRow++;
                        currentRow += 2;

                        receiptSheet.Cells[currentRow, 1].Value = "Отпустил: ___________________________";
                        receiptSheet.Cells[currentRow, 1, currentRow, 3].Merge = true;

                        receiptSheet.Cells[currentRow, 4].Value = "Получил: ___________________________";
                        receiptSheet.Cells[currentRow, 4, currentRow, 6].Merge = true;
                        currentRow++;

                        receiptSheet.Cells[currentRow, 1].Value = "(подпись продавца)";
                        receiptSheet.Cells[currentRow, 1, currentRow, 3].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                        receiptSheet.Cells[currentRow, 4].Value = "(подпись покупателя)";
                        receiptSheet.Cells[currentRow, 4, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 4].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                        receiptSheet.Cells[receiptSheet.Dimension.Address].AutoFitColumns();

                        package.Save();
                    }

                    DialogResult openResult = MessageBox.Show("Товарный чек успешно сохранен. Открыть файл сейчас?", "Чек сохранен", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (openResult == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при создании товарного чека: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"Error creating Excel receipt: {ex}");
                }
            }
        }

        private string GetMonthName(int month)
        {
            string[] months = { "Января", "Февраля", "Марта", "Апреля", "Мая", "Июня",
                              "Июля", "Августа", "Сентября", "Октября", "Ноября", "Декабря" };
            return months[month - 1];
        }

        private string NumberToWordsRus(decimal amount)
        {
            int rubles = (int)amount;
            int kopecks = (int)((amount - rubles) * 100);

            return $"{RublesToWords(rubles)} руб. {kopecks:00} коп.";
        }

        private string RublesToWords(int number)
        {
            if (number == 0) return "ноль";

            var units = new[] { "", "один", "два", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять" };
            var teens = new[] { "десять", "одиннадцать", "двенадцать", "тринадцать", "четырнадцать", "пятнадцать", "шестнадцать", "семнадцать", "восемнадцать", "девятнадцать" };
            var tens = new[] { "", "", "двадцать", "тридцать", "сорок", "пятьдесят", "шестьдесят", "семьдесят", "восемьдесят", "девяносто" };
            var hundreds = new[] { "", "сто", "двести", "триста", "четыреста", "пятьсот", "шестьсот", "семьсот", "восемьсот", "девятьсот" };

            if (number < 10) return units[number];
            if (number < 20) return teens[number - 10];
            if (number < 100) return $"{tens[number / 10]} {units[number % 10]}".Trim();
            if (number < 1000) return $"{hundreds[number / 100]} {RublesToWords(number % 100)}".Trim();

            return number.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormOrder Frm7 = new FormOrder();
            Frm7.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void CartManager_Load(object sender, EventArgs e)
        {
            LoadCartData();
        }
    }

    public class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalItemPrice => Quantity * UnitPrice;
    }
}