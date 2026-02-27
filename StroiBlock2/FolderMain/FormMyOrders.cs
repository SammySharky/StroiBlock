using OfficeOpenXml;
using StroiBlock2.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace StroiBlock2.FolderMain
{
    public partial class FormMyOrders : Form
    {
        private List<UserOrder> _userOrders;

        private const int COLUMN_WIDTH_ID = 70;
        private const int COLUMN_WIDTH_DATE = 150;
        private const int COLUMN_WIDTH_AMOUNT = 100;
        private const int COLUMN_WIDTH_STATUS = 120;
        private const int COLUMN_WIDTH_PRODUCT = 250;
        private const int COLUMN_WIDTH_QUANTITY = 60;
        private const int COLUMN_WIDTH_UNIT_PRICE = 100;
        private const int COLUMN_WIDTH_ITEM_TOTAL = 110;

        private readonly Color _primaryColor = Color.FromArgb(52, 152, 219);
        private readonly Color _secondaryColor = Color.FromArgb(240, 245, 249);
        private readonly Color _accentColor = Color.FromArgb(41, 128, 185);
        private readonly Color _textColor = Color.FromArgb(44, 62, 80);
        private readonly Color _successColor = Color.FromArgb(46, 204, 113);
        private readonly Color _warningColor = Color.FromArgb(231, 76, 60);

        private Font _uiFontRegular = new Font("Segoe UI", 9F, FontStyle.Regular);
        private Font _uiFontBold = new Font("Segoe UI", 9F, FontStyle.Bold);
        private Font _headerFont = new Font("Segoe UI", 14F, FontStyle.Bold);

        public FormMyOrders(int userId)
        {
            InitializeComponent();
            SetupFormStyles();
            InitializeComponents();

            if (!UserSession.IsLoggedIn || UserSession.UserId <= 0)
            {
                MessageBox.Show("Ошибка доступа: Пользователь не вошел в систему или ID пользователя некорректен.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            string userNameDisplay = !string.IsNullOrEmpty(UserSession.fullName) ? UserSession.fullName : UserSession.Username;
            this.Text = $"История заказов - {userNameDisplay}";
        }

        private void SetupFormStyles()
        {
            this.BackColor = _secondaryColor;
            this.Font = _uiFontRegular;
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void InitializeComponents()
        {
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = _primaryColor,
                Padding = new Padding(20, 15, 20, 15)
            };

            var headerLabel = new Label
            {
                Text = "ИСТОРИЯ ЗАКАЗОВ",
                Font = _headerFont,
                ForeColor = Color.White,
                AutoSize = true,
                Dock = DockStyle.Left
            };

            string userNameDisplay;
            if (UserSession.IsLoggedIn)
            {
                userNameDisplay = !string.IsNullOrEmpty(UserSession.fullName) ? UserSession.fullName : UserSession.Username;
            }
            else
            {
                userNameDisplay = "Не авторизован";
            }

            var userInfoLabel = new Label
            {
                Text = $"Пользователь: {userNameDisplay}",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = true,
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight
            };

            headerPanel.Controls.Add(userInfoLabel);
            headerPanel.Controls.Add(headerLabel);
            this.Controls.Add(headerPanel);

            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = _secondaryColor
            };

            var ordersLabel = new Label
            {
                Text = "СПИСОК ЗАКАЗОВ",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _textColor,
                AutoSize = true,
                Location = new Point(0, 0)
            };
            mainPanel.Controls.Add(ordersLabel);

            dgvOrders.Location = new Point(0, 25);
            dgvOrders.Size = new Size(mainPanel.Width, 200);
            dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ConfigureDataGridView(dgvOrders);
            mainPanel.Controls.Add(dgvOrders);

            var detailsLabel = new Label
            {
                Text = "ДЕТАЛИ ЗАКАЗА",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _textColor,
                AutoSize = true,
                Location = new Point(0, 225)
            };
            mainPanel.Controls.Add(detailsLabel);

            dgvOrderDetails.Location = new Point(0, 250);
            dgvOrderDetails.Size = new Size(mainPanel.Width, 200);
            dgvOrderDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            ConfigureDataGridView(dgvOrderDetails);
            mainPanel.Controls.Add(dgvOrderDetails);

            this.Controls.Add(mainPanel);

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var btnBack = CreateStyledButton("ЗАКРЫТЬ", 120);
            btnBack.Click += btnBack_Click;

            var btnReceipt = CreateStyledButton("ТОВАРНЫЙ ЧЕК", 150);
            btnReceipt.Click += btnReceipt_Click;

            var btnCatalog = CreateStyledButton("КАТАЛОГ", 120);
            btnCatalog.Click += button1_Click;

            btnBack.Location = new Point(20, 15);
            btnReceipt.Location = new Point(150, 15);
            btnCatalog.Location = new Point(310, 15);

            bottomPanel.Controls.AddRange(new Control[] { btnBack, btnReceipt, btnCatalog });
            this.Controls.Add(bottomPanel);

            this.Controls.SetChildIndex(bottomPanel, 0);
            this.Controls.SetChildIndex(mainPanel, 1);
            this.Controls.SetChildIndex(headerPanel, 2);

            SetupDataGridViews();
        }

        private Button CreateStyledButton(string text, int width)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(width, 40),
                BackColor = _primaryColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };

            button.MouseEnter += (s, e) => button.BackColor = _accentColor;
            button.MouseLeave += (s, e) => button.BackColor = _primaryColor;

            return button;
        }

        private void FormMyOrders_Load(object sender, EventArgs e)
        {
            if (_userOrders == null || !_userOrders.Any())
            {
                LoadUserOrders();
            }
        }

        private void SetupDataGridViews()
        {
            ConfigureDataGridView(dgvOrders);

            dgvOrders.Columns.Clear();
            dgvOrders.Columns.Add(CreateTextBoxColumn("ID Заказа", "OrderID", COLUMN_WIDTH_ID, DataGridViewContentAlignment.MiddleRight));
            dgvOrders.Columns.Add(CreateTextBoxColumn("Дата заказа", "OrderDate", COLUMN_WIDTH_DATE, DataGridViewContentAlignment.MiddleLeft, "dd.MM.yyyy HH:mm:ss"));
            dgvOrders.Columns.Add(CreateTextBoxColumn("Сумма", "TotalAmount", COLUMN_WIDTH_AMOUNT, DataGridViewContentAlignment.MiddleRight, "N2"));
            dgvOrders.Columns.Add(new DataGridViewStatusColumn
            {
                HeaderText = "Статус",
                DataPropertyName = "OrderStatus",
                ReadOnly = true,
                Width = COLUMN_WIDTH_STATUS,
                Name = "colOrderStatus"
            });

            dgvOrders.CellClick += dgvOrders_CellClick;

            ConfigureDataGridView(dgvOrderDetails);

            dgvOrderDetails.Columns.Clear();
            dgvOrderDetails.Columns.Add(CreateTextBoxColumn("Наименование товара", "ProductName", COLUMN_WIDTH_PRODUCT));
            dgvOrderDetails.Columns.Add(CreateTextBoxColumn("Кол-во", "Quantity", COLUMN_WIDTH_QUANTITY, DataGridViewContentAlignment.MiddleRight));
            dgvOrderDetails.Columns.Add(CreateTextBoxColumn("Цена за шт.", "UnitPrice", COLUMN_WIDTH_UNIT_PRICE, DataGridViewContentAlignment.MiddleRight, "N2"));
            dgvOrderDetails.Columns.Add(CreateTextBoxColumn("Стоимость", "TotalItemPrice", COLUMN_WIDTH_ITEM_TOTAL, DataGridViewContentAlignment.MiddleRight, "N2"));
        }

        private void ConfigureDataGridView(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            dgv.DefaultCellStyle.Font = _uiFontRegular;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 252);
            dgv.DefaultCellStyle.SelectionForeColor = _textColor;
            dgv.ColumnHeadersDefaultCellStyle.Font = _uiFontBold;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = _primaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.GridColor = Color.FromArgb(220, 220, 220);
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.EnableHeadersVisualStyles = false;
        }

        private DataGridViewTextBoxColumn CreateTextBoxColumn(string headerText, string dataPropertyName, int width,
            DataGridViewContentAlignment alignment = DataGridViewContentAlignment.MiddleLeft, string format = "")
        {
            var column = new DataGridViewTextBoxColumn
            {
                HeaderText = headerText,
                DataPropertyName = dataPropertyName,
                ReadOnly = true,
                Width = width,
                Name = $"col{dataPropertyName}"
            };
            column.DefaultCellStyle.Alignment = alignment;
            column.DefaultCellStyle.Padding = new Padding(alignment == DataGridViewContentAlignment.MiddleRight ? 0 : 3, 3, alignment == DataGridViewContentAlignment.MiddleRight ? 3 : 0, 0);
            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle.Format = format;
            }
            return column;
        }

        private void LoadUserOrders()
        {
            if (!UserSession.IsLoggedIn || UserSession.UserId <= 0)
            {
                return;
            }

            try
            {
                _userOrders = DataBase.GetUserOrders();

                dgvOrders.DataSource = _userOrders;

                if (!_userOrders.Any())
                {
                    dgvOrderDetails.DataSource = null;
                    MessageBox.Show("У вас пока нет оформленных заказов.", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке заказов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvOrders.DataSource = null;
                dgvOrderDetails.DataSource = null;
            }
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvOrders.SelectedRows.Count > 0)
            {
                UserOrder selectedOrder = dgvOrders.SelectedRows[0].DataBoundItem as UserOrder;

                if (selectedOrder != null)
                {
                    dgvOrderDetails.DataSource = selectedOrder.Details;
                    dgvOrderDetails.Refresh();
                }
            }
            else
            {
                dgvOrderDetails.DataSource = null;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите заказ для создания товарного чека.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            UserOrder selectedOrder = dgvOrders.CurrentRow.DataBoundItem as UserOrder;
            if (selectedOrder != null)
            {
                CreateOrderReceipt(selectedOrder);
            }
        }

        private void CreateOrderReceipt(UserOrder order)
        {
            string userFullName = !string.IsNullOrEmpty(UserSession.fullName) ? UserSession.fullName : UserSession.Username;
            string filename = $"Товарный_чек_Заказ_{order.OrderID}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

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

                        receiptSheet.Cells[currentRow, 1].Value = "СВОДКА ПО ЗАКАЗУ";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Color.SetColor(Color.DarkGreen);
                        receiptSheet.Cells[currentRow, 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        receiptSheet.Cells[currentRow, 1].Style.Fill.BackgroundColor.SetColor(Color.LightGreen);
                        receiptSheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        currentRow++;
                        currentRow++;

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

                        receiptSheet.Cells[currentRow, 1].Value = $"Товарный чек Номер {order.OrderID} от «{order.OrderDate:dd}» {GetMonthName(order.OrderDate.Month)} {order.OrderDate:yyyy}г.";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        receiptSheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        currentRow++;

                        receiptSheet.Cells[currentRow, 1].Value = $"Покупатель: {userFullName}";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        currentRow++;

                        receiptSheet.Cells[currentRow, 1].Value = $"Статус заказа: {order.OrderStatus}";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Color.SetColor(Color.DarkBlue);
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

                        foreach (var item in order.Details)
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
                        currentRow++;
                        currentRow++;

                        receiptSheet.Cells[currentRow, 1].Value = $"Дата выполнения заказа: {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
                        receiptSheet.Cells[currentRow, 1, currentRow, 6].Merge = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Bold = true;
                        receiptSheet.Cells[currentRow, 1].Style.Font.Color.SetColor(Color.DarkGreen);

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
                    Debug.WriteLine($"Error creating order receipt: {ex}");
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

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (_userOrders == null || !_userOrders.Any())
            {
                MessageBox.Show("Нет данных для отчета. У вас пока нет заказов.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string userFullNameForReport;
            if (UserSession.IsLoggedIn)
            {
                userFullNameForReport = !string.IsNullOrEmpty(UserSession.fullName) ? UserSession.fullName : UserSession.Username;
            }
            else
            {
                userFullNameForReport = "НеизвестныйПользователь";
            }

            userFullNameForReport = new string(userFullNameForReport.Where(c => char.IsLetterOrDigit(c) || c == ' ').ToArray()).Trim();
            userFullNameForReport = userFullNameForReport.Replace(" ", "_");

            string filename = $"Отчет_Заказы_{userFullNameForReport}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                Title = "Сохранить отчет по заказам в Excel",
                FileName = filename,
                AddExtension = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    CreateExcelReport(sfd.FileName);
                    MessageBox.Show($"Отчет успешно сохранен в:\n{sfd.FileName}", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DialogResult openResult = MessageBox.Show("Открыть файл Excel сейчас?", "Отчет сохранен",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (openResult == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при создании Excel-отчета: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debug.WriteLine($"Error creating Excel report: {ex.ToString()}");
                }
            }
        }

        private void CreateExcelReport(string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet summarySheet = package.Workbook.Worksheets.Add("Сводка заказов");

                string userFullName;
                if (UserSession.IsLoggedIn)
                {
                    userFullName = !string.IsNullOrEmpty(UserSession.fullName) ? UserSession.fullName : UserSession.Username;
                }
                else
                {
                    userFullName = "Неизвестный пользователь";
                }

                var headerCell = summarySheet.Cells["A1"];
                headerCell.Value = $"Отчет по заказам пользователя: {userFullName}";
                headerCell.Style.Font.Size = 14;
                headerCell.Style.Font.Bold = true;

                summarySheet.Cells["A2"].Value = $"Дата отчета: {DateTime.Now:dd.MM.yyyy HH:mm:ss}";

                string[] headers = { "ID Заказа", "Дата", "Сумма", "Статус" };
                int colIndex = 1;
                foreach (var headerText in headers)
                {
                    var cell = summarySheet.Cells[4, colIndex];
                    cell.Value = headerText;
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    colIndex++;
                }

                int rowIndex = 5;
                foreach (var order in _userOrders)
                {
                    summarySheet.Cells[rowIndex, 1].Value = order.OrderID;
                    summarySheet.Cells[rowIndex, 2].Value = order.OrderDate;
                    summarySheet.Cells[rowIndex, 3].Value = order.TotalAmount;
                    summarySheet.Cells[rowIndex, 4].Value = order.OrderStatus;

                    summarySheet.Cells[rowIndex, 2].Style.Numberformat.Format = "dd.MM.yyyy HH:mm:ss";
                    summarySheet.Cells[rowIndex, 3].Style.Numberformat.Format = "₽ #,##0.00";
                    rowIndex++;
                }

                summarySheet.Cells[summarySheet.Dimension.Address].AutoFitColumns();

                ExcelWorksheet detailsSheet = package.Workbook.Worksheets.Add("Детализация");

                string[] detailHeaders = { "ID Заказа", "Продукт", "Кол-во", "Цена за шт.", "Итого" };
                colIndex = 1;
                foreach (var headerText in detailHeaders)
                {
                    var cell = detailsSheet.Cells[1, colIndex];
                    cell.Value = headerText;
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(200, 220, 240));
                    colIndex++;
                }
                rowIndex = 2;
                foreach (var order in _userOrders)
                {
                    if (order.Details != null)
                    {
                        foreach (var item in order.Details)
                        {
                            detailsSheet.Cells[rowIndex, 1].Value = order.OrderID;
                            detailsSheet.Cells[rowIndex, 2].Value = item.ProductName;
                            detailsSheet.Cells[rowIndex, 3].Value = item.Quantity;
                            detailsSheet.Cells[rowIndex, 4].Value = item.UnitPrice;
                            detailsSheet.Cells[rowIndex, 5].Value = item.TotalItemPrice;

                            detailsSheet.Cells[rowIndex, 4].Style.Numberformat.Format = "₽ #,##0.00";
                            detailsSheet.Cells[rowIndex, 5].Style.Numberformat.Format = "₽ #,##0.00";
                            rowIndex++;
                        }
                    }
                }

                detailsSheet.Cells[detailsSheet.Dimension.Address].AutoFitColumns();

                package.Save();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormOrder Frm2 = new FormOrder();
            Frm2.Show();
            this.Hide();
        }
    }

    public class DataGridViewStatusColumn : DataGridViewTextBoxColumn
    {
        public DataGridViewStatusColumn()
        {
            this.CellTemplate = new DataGridViewStatusCell();
        }
    }

    public class DataGridViewStatusCell : DataGridViewTextBoxCell
    {
        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds,
            int rowIndex, DataGridViewElementStates elementState, object value, object formattedValue,
            string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle,
            DataGridViewPaintParts paintParts)
        {
            string status = value?.ToString().ToLowerInvariant() ?? string.Empty;
            Color statusColor = Color.LightGray;

            switch (status)
            {
                case "обрабатывается":
                case "на рассмотрении":
                    statusColor = Color.FromArgb(255, 243, 205);
                    break;
                case "в процессе":
                    statusColor = Color.FromArgb(209, 231, 255);
                    break;
                case "отправлен":
                    statusColor = Color.FromArgb(212, 237, 218);
                    break;
                case "завершен":
                    statusColor = Color.FromArgb(200, 230, 201);
                    break;
                case "отменен":
                    statusColor = Color.FromArgb(248, 215, 218);
                    break;
                default:
                    break;
            }

            using (SolidBrush brush = new SolidBrush(statusColor))
            {
                graphics.FillRectangle(brush, cellBounds);
            }

            if (formattedValue != null)
            {
                Color textColor = (elementState & DataGridViewElementStates.Selected) != 0 ? cellStyle.SelectionForeColor : cellStyle.ForeColor;

                TextRenderer.DrawText(graphics, formattedValue.ToString(), cellStyle.Font, cellBounds,
                    textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            if ((paintParts & DataGridViewPaintParts.Border) != 0)
            {
                base.Paint(graphics, clipBounds, cellBounds, rowIndex, elementState, value, formattedValue,
                    errorText, cellStyle, advancedBorderStyle, DataGridViewPaintParts.Border);
            }
        }
    }
}