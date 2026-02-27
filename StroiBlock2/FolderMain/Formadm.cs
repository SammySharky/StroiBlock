using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Windows.Forms;

namespace StroiBlock2.FolderMain
{
    public partial class Formadm : Form
    {
        private Dictionary<string, DataTable> _cachedDataTables;
        private DataTable _usersTable;

        // Для отслеживания новых заказов
        private System.Timers.Timer _orderCheckTimer;
        private int _lastOrderCount = 0;
        private NotifyIcon _notifyIcon;
        private ContextMenuStrip _notifyMenu;

        // Для отслеживания новых уведомлений
        private int _unreadNotifications = 0;
        private Button _btnNotificationBadge;
        private Panel _notificationPanel;
        private Panel _bottomPanel;

        public Formadm()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;

            _cachedDataTables = new Dictionary<string, DataTable>();
            _usersTable = new DataTable();

            InitializeAdminForm();
            ApplyStyling();
            InitializeOrderNotificationSystem();
            CreateBottomPanel();
        }

        private void ApplyStyling()
        {
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.Font = new Font("Arial", 9);
            this.Text = "Панель администратора";

            if (tabControlAdmin != null)
            {
                tabControlAdmin.Font = new Font("Arial", 10, FontStyle.Regular);
                tabControlAdmin.ItemSize = new Size(120, 30);
                tabControlAdmin.SizeMode = TabSizeMode.Fixed;
                tabControlAdmin.Dock = DockStyle.Fill;

                foreach (TabPage tabPage in tabControlAdmin.TabPages)
                {
                    tabPage.BackColor = Color.White;
                    tabPage.Font = new Font("Arial", 9);

                    foreach (Control control in tabPage.Controls)
                    {
                        if (control is DataGridView dgv)
                        {
                            StyleDataGridView(dgv);
                        }
                    }
                }
            }

            StyleButton(buttonAdd);
            StyleButton(buttonSave);
            StyleButton(buttonDelete);
            StyleButton(buttonUpdate);
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.Fixed3D;
            dgv.Font = new Font("Arial", 9);
            dgv.EnableHeadersVisualStyles = false;
            dgv.Dock = DockStyle.Fill;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(3)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 62, 80),
                SelectionBackColor = Color.FromArgb(189, 224, 254),
                SelectionForeColor = Color.Black,
                Font = new Font("Arial", 9),
                Padding = new Padding(3)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 248, 248)
            };

            dgv.GridColor = Color.FromArgb(220, 220, 220);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void StyleButton(Control btn)
        {
            if (btn is Button button)
            {
                button.BackColor = Color.FromArgb(52, 152, 219);
                button.ForeColor = Color.White;
                button.Font = new Font("Arial", 10, FontStyle.Bold);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Size = new Size(120, 35);
                button.Cursor = Cursors.Hand;
                button.Padding = new Padding(5);
                button.Margin = new Padding(5);

                button.MouseEnter += (s, e) =>
                {
                    button.BackColor = Color.FromArgb(41, 128, 185);
                };
                button.MouseLeave += (s, e) =>
                {
                    button.BackColor = Color.FromArgb(52, 152, 219);
                };
            }
        }

        private void CreateBottomPanel()
        {
            // Создаем нижнюю панель
            _bottomPanel = new Panel
            {
                Height = 70,
                Dock = DockStyle.Bottom,
                BackColor = Color.FromArgb(52, 73, 94),
                Padding = new Padding(10)
            };

            // Создаем панель для левой части (кнопки уведомлений)
            Panel leftPanel = new Panel
            {
                Size = new Size(200, 50),
                Location = new Point(10, 10),
                BackColor = Color.Transparent
            };

            // Создаем кнопку уведомлений
            _btnNotificationBadge = new Button
            {
                Text = "🔔 Уведомления",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Size = new Size(160, 45),
                Location = new Point(0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            _btnNotificationBadge.FlatAppearance.BorderSize = 0;
            _btnNotificationBadge.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);

            _btnNotificationBadge.Click += BtnNotificationBadge_Click;

            // Создаем метку для отображения количества непрочитанных уведомлений
            Label lblBadge = new Label
            {
                Text = "0",
                Size = new Size(24, 24),
                Location = new Point(130, 10),
                BackColor = Color.Red,
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false,
                FlatStyle = FlatStyle.Flat
            };

            // Делаем бейдж круглым
            lblBadge.Paint += (s, e) =>
            {
                Label label = s as Label;
                if (label != null)
                {
                    e.Graphics.Clear(label.BackColor);
                    using (var brush = new SolidBrush(label.BackColor))
                    {
                        e.Graphics.FillEllipse(brush, 0, 0, label.Width - 1, label.Height - 1);
                    }
                    using (var pen = new Pen(Color.White, 1))
                    {
                        e.Graphics.DrawEllipse(pen, 0, 0, label.Width - 1, label.Height - 1);
                    }

                    TextRenderer.DrawText(e.Graphics, label.Text, label.Font,
                        new Rectangle(0, 0, label.Width, label.Height),
                        label.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };

            leftPanel.Controls.Add(_btnNotificationBadge);
            leftPanel.Controls.Add(lblBadge);
            leftPanel.Tag = lblBadge; // Сохраняем ссылку на бейдж
            _notificationPanel = leftPanel;

            // Создаем панель для правой части (кнопка выхода)
            Panel rightPanel = new Panel
            {
                Size = new Size(160, 50),
                Location = new Point(_bottomPanel.Width - 170, 10),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            // Создаем кнопку выхода
            Button btnLogout = new Button
            {
                Text = "🚪 Выход",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            btnLogout.FlatAppearance.BorderSize = 0;

            btnLogout.MouseEnter += (s, e) =>
            {
                btnLogout.BackColor = Color.FromArgb(192, 57, 43);
            };
            btnLogout.MouseLeave += (s, e) =>
            {
                btnLogout.BackColor = Color.FromArgb(231, 76, 60);
            };

            btnLogout.Click += BtnLogout_Click;

            rightPanel.Controls.Add(btnLogout);

            // Добавляем панели на нижнюю панель
            _bottomPanel.Controls.Add(leftPanel);
            _bottomPanel.Controls.Add(rightPanel);

            // Добавляем нижнюю панель на форму
            this.Controls.Add(_bottomPanel);

            // Настраиваем панель с кнопками (buttonAdd, buttonSave и т.д.)
            if (panelButtons != null)
            {
                panelButtons.Dock = DockStyle.Top;
                panelButtons.Height = 60;
                panelButtons.BackColor = Color.FromArgb(236, 240, 241);

                // Перемещаем кнопки в центр
                foreach (Control control in panelButtons.Controls)
                {
                    if (control is Button btn)
                    {
                        btn.Dock = DockStyle.None;
                        btn.Margin = new Padding(5);
                    }
                }
            }

            // Настраиваем TabControl
            if (tabControlAdmin != null)
            {
                tabControlAdmin.Dock = DockStyle.Fill;
                tabControlAdmin.BringToFront();
            }

            _bottomPanel.BringToFront();
        }

        private void UpdateNotificationBadge(int count)
        {
            if (_notificationPanel != null)
            {
                _unreadNotifications = count;
                Label lblBadge = _notificationPanel.Tag as Label;

                if (lblBadge != null)
                {
                    if (count > 0)
                    {
                        lblBadge.Text = count > 99 ? "99+" : count.ToString();
                        lblBadge.Visible = true;
                        _btnNotificationBadge.BackColor = Color.FromArgb(243, 156, 18); // Оранжевый цвет при наличии уведомлений
                        _btnNotificationBadge.Text = $"🔔 Уведомления ({count})";
                    }
                    else
                    {
                        lblBadge.Visible = false;
                        _btnNotificationBadge.BackColor = Color.FromArgb(52, 152, 219); // Синий цвет по умолчанию
                        _btnNotificationBadge.Text = "🔔 Уведомления";
                    }
                }
            }
        }

        private void BtnNotificationBadge_Click(object sender, EventArgs e)
        {
            // Показываем список уведомлений
            ShowNotificationsList();

            // Не сбрасываем счетчик автоматически, только по выбору "Очистить"
        }

        private void ShowNotificationsList()
        {
            // Создаем контекстное меню с уведомлениями
            ContextMenuStrip notificationMenu = new ContextMenuStrip();
            notificationMenu.Font = new Font("Arial", 10);
            notificationMenu.BackColor = Color.White;

            try
            {
                DataTable ordersTable = DataBase.LoadTable("Заказы");
                if (ordersTable != null)
                {
                    var newOrders = ordersTable.AsEnumerable()
                        .OrderByDescending(r => r.Field<DateTime>("Дата_заказа"))
                        .Take(5); // Показываем последние 5 заказов

                    int count = 0;
                    foreach (var row in newOrders)
                    {
                        count++;
                        int orderId = row.Field<int>("OrderID");
                        DateTime orderDate = row.Field<DateTime>("Дата_заказа");
                        decimal total = row.Field<decimal>("Общая_стоимость");

                        ToolStripMenuItem item = new ToolStripMenuItem
                        {
                            Text = $"Заказ №{orderId} от {orderDate:dd.MM.yyyy} - {total:N2} руб.",
                            Tag = orderId,
                            Font = new Font("Arial", 9),
                            BackColor = count <= _unreadNotifications ? Color.FromArgb(255, 243, 205) : Color.White
                        };
                        item.Click += (s, args) =>
                        {
                            // Переходим к заказу при клике
                            SwitchToOrdersTab();
                        };

                        notificationMenu.Items.Add(item);
                    }

                    if (count == 0)
                    {
                        notificationMenu.Items.Add("Нет новых уведомлений");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при загрузке уведомлений: {ex.Message}");
                notificationMenu.Items.Add("Ошибка загрузки уведомлений");
            }

            notificationMenu.Items.Add(new ToolStripSeparator());
            notificationMenu.Items.Add("Отметить все как прочитанные", null, (s, e) =>
            {
                UpdateNotificationBadge(0);
            });
            notificationMenu.Items.Add("Перейти к заказам", null, (s, e) =>
            {
                SwitchToOrdersTab();
            });

            notificationMenu.Show(_btnNotificationBadge, new Point(0, _btnNotificationBadge.Height));
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы действительно хотите выйти из учетной записи администратора?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Останавливаем таймер
                _orderCheckTimer?.Stop();
                _orderCheckTimer?.Dispose();

                // Скрываем иконку в трее
                _notifyIcon.Visible = false;
                _notifyIcon?.Dispose();

                // Открываем форму авторизации
                Formlog authForm = new Formlog();
                authForm.Show();

                // Закрываем текущую форму
                this.Close();
            }
        }

        private void InitializeOrderNotificationSystem()
        {
            // Инициализация иконки в трее
            _notifyIcon = new NotifyIcon
            {
                Icon = SystemIcons.Information,
                Visible = true,
                Text = "СтройБлок - Панель администратора"
            };

            // Создание контекстного меню для иконки
            _notifyMenu = new ContextMenuStrip();
            _notifyMenu.Items.Add("Открыть панель администратора", null, (s, e) =>
            {
                this.Show();
                this.WindowState = FormWindowState.Normal;
            });
            _notifyMenu.Items.Add("Перейти к заказам", null, (s, e) =>
            {
                this.Show();
                this.WindowState = FormWindowState.Normal;
                SwitchToOrdersTab();
            });
            _notifyMenu.Items.Add(new ToolStripSeparator());
            _notifyMenu.Items.Add("Выход из учетной записи", null, (s, e) =>
            {
                BtnLogout_Click(s, e);
            });
            _notifyMenu.Items.Add("Завершение работы", null, (s, e) =>
            {
                _orderCheckTimer?.Stop();
                Application.Exit();
            });

            _notifyIcon.ContextMenuStrip = _notifyMenu;
            _notifyIcon.DoubleClick += (s, e) =>
            {
                this.Show();
                this.WindowState = FormWindowState.Normal;
                SwitchToOrdersTab();
            };

            // Получаем начальное количество заказов
            try
            {
                DataTable ordersTable = DataBase.LoadTable("Заказы");
                _lastOrderCount = ordersTable?.Rows.Count ?? 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при получении начального количества заказов: {ex.Message}");
                _lastOrderCount = 0;
            }

            // Настройка таймера для проверки новых заказов (каждые 10 секунд)
            _orderCheckTimer = new System.Timers.Timer(10000);
            _orderCheckTimer.Elapsed += CheckForNewOrders;
            _orderCheckTimer.AutoReset = true;
            _orderCheckTimer.Start();
        }

        private void CheckForNewOrders(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                DataTable ordersTable = DataBase.LoadTable("Заказы");
                int currentOrderCount = ordersTable?.Rows.Count ?? 0;

                if (currentOrderCount > _lastOrderCount)
                {
                    int newOrdersCount = currentOrderCount - _lastOrderCount;
                    _lastOrderCount = currentOrderCount;

                    // Получаем информацию о новых заказах
                    var newOrders = GetNewOrdersInfo(ordersTable, newOrdersCount);

                    // Показываем уведомление в UI потоке
                    this.Invoke((MethodInvoker)delegate
                    {
                        ShowNewOrderNotification(newOrders, newOrdersCount);
                        // Обновляем значок уведомлений
                        UpdateNotificationBadge(_unreadNotifications + newOrdersCount);
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при проверке новых заказов: {ex.Message}");
            }
        }

        private List<OrderNotificationInfo> GetNewOrdersInfo(DataTable ordersTable, int newOrdersCount)
        {
            var newOrders = new List<OrderNotificationInfo>();

            try
            {
                var newRows = ordersTable.AsEnumerable()
                    .OrderByDescending(r => r.Field<DateTime>("Дата_заказа"))
                    .Take(newOrdersCount);

                foreach (var row in newRows)
                {
                    var order = new OrderNotificationInfo
                    {
                        OrderId = row.Field<int>("OrderID"),
                        OrderDate = row.Field<DateTime>("Дата_заказа"),
                        TotalAmount = row.Field<decimal>("Общая_стоимость"),
                        UserId = row.Field<int>("UserID"),
                        UserName = GetUserFullName(row.Field<int>("UserID"))
                    };
                    newOrders.Add(order);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при получении информации о новых заказах: {ex.Message}");
            }

            return newOrders;
        }

        private void ShowNewOrderNotification(List<OrderNotificationInfo> newOrders, int count)
        {
            // Звуковой сигнал
            System.Media.SystemSounds.Asterisk.Play();

            if (count == 1 && newOrders.Count > 0)
            {
                var order = newOrders[0];
                string message = $"Новый заказ №{order.OrderId}\n" +
                               $"Покупатель: {order.UserName}\n" +
                               $"Сумма: {order.TotalAmount:N2} руб.\n" +
                               $"Время: {order.OrderDate:HH:mm:ss}";

                // Всплывающее уведомление
                _notifyIcon.ShowBalloonTip(5000, "Новый заказ!", message, ToolTipIcon.Info);

                // Диалоговое окно с предложением перейти к заказам
                DialogResult result = MessageBox.Show(
                    $"{message}\n\nПерейти к списку заказов?",
                    "Новый заказ",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    SwitchToOrdersTab();
                }
            }
            else
            {
                string message = $"Поступило {count} новых заказов!";

                _notifyIcon.ShowBalloonTip(5000, "Новые заказы!", message, ToolTipIcon.Info);

                DialogResult result = MessageBox.Show(
                    $"{message}\n\nПерейти к списку заказов?",
                    "Новые заказы",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    SwitchToOrdersTab();
                }
            }

            // Подсвечиваем вкладку "Заказы"
            HighlightOrdersTab();
        }

        private void HighlightOrdersTab()
        {
            foreach (TabPage tabPage in tabControlAdmin.TabPages)
            {
                if (tabPage.Text == "Заказы")
                {
                    tabPage.BackColor = Color.FromArgb(255, 243, 205);

                    // Используем System.Windows.Forms.Timer с полным именем
                    System.Windows.Forms.Timer resetTimer = new System.Windows.Forms.Timer();
                    resetTimer.Interval = 2000;
                    resetTimer.Tick += (s, e) =>
                    {
                        tabPage.BackColor = Color.White;
                        resetTimer.Stop();
                        resetTimer.Dispose();
                    };
                    resetTimer.Start();
                    break;
                }
            }
        }

        private void SwitchToOrdersTab()
        {
            foreach (TabPage tabPage in tabControlAdmin.TabPages)
            {
                if (tabPage.Text == "Заказы")
                {
                    tabControlAdmin.SelectedTab = tabPage;

                    // Принудительно обновляем данные в таблице заказов
                    DataGridView dgv = tabPage.Controls.OfType<DataGridView>().FirstOrDefault();
                    if (dgv != null)
                    {
                        LoadDataIntoDataGridView(dgv, "Заказы");
                    }
                    break;
                }
            }
        }

        private void InitializeAdminForm()
        {
            LoadUsersTable();

            foreach (TabPage tabPage in tabControlAdmin.TabPages)
            {
                foreach (Control control in tabPage.Controls)
                {
                    if (control is DataGridView dgv)
                    {
                        dgv.AllowUserToAddRows = false;
                        dgv.AllowUserToDeleteRows = false;
                        dgv.ReadOnly = false;
                        StyleDataGridView(dgv);

                        string tableName = GetTableNameByTabPage(tabPage);
                        if (tableName != null)
                        {
                            LoadDataIntoDataGridView(dgv, tableName);
                        }
                    }
                }
            }
        }

        private string GetTableNameByTabPage(TabPage tabPage)
        {
            switch (tabPage.Text)
            {
                case "Пользователи": return "Пользователи";
                case "Продукция": return "Продукция";
                case "Заказы": return "Заказы";
                case "Категории": return "Категории";
                case "Детали заказов": return "Детали_заказов";
                default: return null;
            }
        }

        private void LoadUsersTable()
        {
            try
            {
                _usersTable = DataBase.LoadTable("Пользователи");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке таблицы пользователей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetUserFullName(object userId)
        {
            if (userId == null || userId == DBNull.Value)
                return "Не указан";

            string userIdStr = userId.ToString();

            if (_usersTable != null && _usersTable.Rows.Count > 0)
            {
                var userRows = _usersTable.Select($"UserID = {userIdStr}");
                if (userRows.Length > 0)
                {
                    var userRow = userRows[0];
                    string ФИО = userRow["ФИО"]?.ToString() ?? "";

                    return $"{ФИО}".Trim();
                }
            }

            return $"Пользователь #{userIdStr}";
        }

        private void Formadm_Load(object sender, EventArgs e)
        {
            if (tabControlAdmin.TabPages.Count > 0)
            {
                tabControlAdmin.SelectedIndex = 0;
            }

            this.CenterToScreen();

            string currentTableName = GetCurrentTableName();
            DataGridView currentDgv = GetCurrentDataGridView();
            if (currentTableName != null && currentDgv != null)
            {
                LoadDataIntoDataGridView(currentDgv, currentTableName);
            }
        }

        private DataGridView GetCurrentDataGridView()
        {
            return tabControlAdmin.SelectedTab?.Controls.OfType<DataGridView>().FirstOrDefault();
        }

        private string GetCurrentTableName()
        {
            switch (tabControlAdmin.SelectedTab?.Text)
            {
                case "Пользователи": return "Пользователи";
                case "Продукция": return "Продукция";
                case "Заказы": return "Заказы";
                case "Категории": return "Категории";
                case "Детали заказов": return "Детали_заказов";
                default: return null;
            }
        }

        private DataTable GetCurrentDataTable()
        {
            string tableName = GetCurrentTableName();
            if (tableName != null && _cachedDataTables.ContainsKey(tableName))
            {
                return _cachedDataTables[tableName];
            }
            return null;
        }

        private void tabControlAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tableName = GetCurrentTableName();
            DataGridView currentDgv = GetCurrentDataGridView();

            if (tableName != null && currentDgv != null)
            {
                LoadDataIntoDataGridView(currentDgv, tableName);
            }
            else
            {
                if (currentDgv != null)
                {
                    currentDgv.DataSource = null;
                }
            }
        }

        private void LoadDataIntoDataGridView(DataGridView dgv, string tableName)
        {
            try
            {
                DataTable dataTable = DataBase.LoadTable(tableName);
                _cachedDataTables[tableName] = dataTable;

                DataTable displayTable = dataTable.Copy();

                // Переименовываем столбцы для отображения без подчеркиваний
                foreach (DataColumn column in displayTable.Columns)
                {
                    switch (column.ColumnName)
                    {
                        case "OrderID":
                            column.ColumnName = "ID заказа";
                            break;
                        case "Дата_заказа":
                            column.ColumnName = "Дата заказа";
                            break;
                        case "Общая_стоимость":
                            column.ColumnName = "Общая стоимость";
                            break;
                        case "Статус_заказа":
                            column.ColumnName = "Статус заказа";
                            break;
                        case "CategoryID":
                            column.ColumnName = "ID категории";
                            break;
                        case "ProductID":
                            column.ColumnName = "ID товара";
                            break;
                        case "OrderDetailID":
                            column.ColumnName = "ID детали";
                            break;
                        case "UserID":
                            column.ColumnName = "ID пользователя";
                            break;
                        case "Количество":
                            column.ColumnName = "Количество";
                            break;
                        case "Стоимость":
                            column.ColumnName = "Стоимость";
                            break;
                        case "Название":
                            column.ColumnName = "Название";
                            break;
                        case "Описание":
                            column.ColumnName = "Описание";
                            break;
                        case "Телефон":
                            column.ColumnName = "Телефон";
                            break;
                        case "Логин":
                            column.ColumnName = "Логин";
                            break;
                        case "Пароль":
                            column.ColumnName = "Пароль";
                            break;
                        case "ФИО":
                            column.ColumnName = "ФИО";
                            break;
                    }
                }

                if (tableName == "Заказы" && displayTable.Columns.Contains("ID пользователя"))
                {
                    displayTable.Columns.Add("Пользователь", typeof(string));
                    foreach (DataRow row in displayTable.Rows)
                    {
                        object userId = row["ID пользователя"];
                        row["Пользователь"] = GetUserFullName(userId);
                    }
                    displayTable.Columns.Remove("ID пользователя");
                }

                dgv.DataSource = displayTable;

                if (tableName == "Пользователи" && dgv.Columns.Contains("Пароль"))
                {
                    dgv.Columns["Пароль"].Visible = false;
                }

                // Обновляем количество заказов для уведомлений
                if (tableName == "Заказы")
                {
                    _lastOrderCount = dataTable?.Rows.Count ?? 0;
                }

                StyleDataGridView(dgv);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных таблицы {tableName}: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgv.DataSource = null;
            }
        }

        private void buttonAdd_Click_1(object sender, EventArgs e)
        {
            DataTable currentDataTable = GetCurrentDataTable();
            if (currentDataTable != null)
            {
                DataRow newRow = currentDataTable.NewRow();
                currentDataTable.Rows.Add(newRow);
            }
            else
            {
                MessageBox.Show("Сначала выберите таблицу для добавления данных.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonSave_Click_1(object sender, EventArgs e)
        {
            DataTable currentDataTable = GetCurrentDataTable();
            string currentTableName = GetCurrentTableName();
            DataGridView currentDgv = GetCurrentDataGridView();

            if (currentDataTable != null && !string.IsNullOrEmpty(currentTableName) && currentDgv != null)
            {
                try
                {
                    currentDgv.EndEdit();
                    currentDgv.BindingContext[currentDataTable].EndCurrentEdit();

                    DataBase.UpdateTable(currentTableName, currentDataTable);
                    MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (currentTableName == "Пользователи")
                    {
                        LoadUsersTable();
                    }

                    _cachedDataTables.Remove(currentTableName);
                    LoadDataIntoDataGridView(currentDgv, currentTableName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении изменений в таблице {currentTableName}: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Нет данных для сохранения или таблица не выбрана.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonDelete_Click_1(object sender, EventArgs e)
        {
            DataGridView currentDgv = GetCurrentDataGridView();
            DataTable currentDataTable = GetCurrentDataTable();
            string currentTableName = GetCurrentTableName();

            if (currentDgv?.CurrentRow != null && currentDataTable != null && !string.IsNullOrEmpty(currentTableName))
            {
                DialogResult confirmResult = MessageBox.Show("Вы уверены, что хотите удалить выбранную запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        DataRowView drv = (DataRowView)currentDgv.CurrentRow.DataBoundItem;
                        DataRow rowToDelete = drv.Row;

                        rowToDelete.Delete();

                        DataBase.UpdateTable(currentTableName, currentDataTable);
                        MessageBox.Show("Запись успешно удалена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        _cachedDataTables.Remove(currentTableName);
                        LoadDataIntoDataGridView(currentDgv, currentTableName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении записи из таблицы {currentTableName}: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            DataGridView currentDgv = GetCurrentDataGridView();
            string currentTableName = GetCurrentTableName();

            if (currentDgv != null && !string.IsNullOrEmpty(currentTableName))
            {
                try
                {
                    _cachedDataTables.Remove(currentTableName);

                    if (currentTableName == "Пользователи")
                    {
                        LoadUsersTable();
                    }

                    LoadDataIntoDataGridView(currentDgv, currentTableName);
                    MessageBox.Show("Данные успешно обновлены.", "Обновление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении данных таблицы {currentTableName}: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Не удалось определить текущую таблицу для обновления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void panelButtons_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Panel panel)
            {
                using (var brush = new SolidBrush(Color.FromArgb(236, 240, 241)))
                {
                    e.Graphics.FillRectangle(brush, panel.ClientRectangle);
                }
            }
        }

        private void dataGridViewUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // Останавливаем таймер при закрытии формы
            _orderCheckTimer?.Stop();
            _orderCheckTimer?.Dispose();

            // Скрываем иконку в трее
            _notifyIcon.Visible = false;
            _notifyIcon?.Dispose();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Скрываем форму в трей при сворачивании
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.Hide();
                _notifyIcon.ShowBalloonTip(1000, "СтройБлок", "Приложение свернуто в трей. Новые заказы будут отображаться здесь.", ToolTipIcon.Info);
            }

            // Обновляем положение правой панели при изменении размера формы
            if (_bottomPanel != null)
            {
                foreach (Control control in _bottomPanel.Controls)
                {
                    if (control is Panel rightPanel && control.Width == 160)
                    {
                        rightPanel.Location = new Point(_bottomPanel.Width - 170, 10);
                    }
                }
            }
        }
    }

    // Класс для хранения информации о новом заказе
    public class OrderNotificationInfo
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
    }
}