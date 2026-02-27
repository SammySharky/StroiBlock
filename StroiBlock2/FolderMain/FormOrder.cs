using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using StroiBlock2;
using StroiBlock2.Models;
using System.Diagnostics;

namespace StroiBlock2.FolderMain
{
    public partial class FormOrder : Form
    {
        private List<Category> _categories;
        private TabControl tabControl1;
        private Label label2;
        private Panel headerPanel;
        private Panel bottomPanel;

        private readonly Color _primaryColor = Color.FromArgb(52, 152, 219);
        private readonly Color _secondaryColor = Color.FromArgb(240, 245, 249);
        private readonly Color _accentColor = Color.FromArgb(41, 128, 185);
        private readonly Color _textColor = Color.FromArgb(44, 62, 80);
        private readonly Color _successColor = Color.FromArgb(46, 204, 113);
        private readonly Color _warningColor = Color.FromArgb(231, 76, 60);
        private readonly Color _cardColor = Color.White;

        public FormOrder()
        {
            InitializeComponent();
            SetupFormStyles();
            InitializeComponents();
            LoadCategoriesStructure();
            UpdateTotalAmount();
        }

        public FormOrder(int userId) : this()
        {
        }

        private void SetupFormStyles()
        {
            this.Text = "Оформление заказа - СтройБлок";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1200, 650);
            this.BackColor = _secondaryColor;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void InitializeComponents()
        {
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = _primaryColor,
                Padding = new Padding(20)
            };

            var headerLabel = new Label
            {
                Text = "КАТАЛОГ ТОВАРОВ",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Dock = DockStyle.Left
            };

            var userInfoLabel = new Label
            {
                Text = UserSession.IsLoggedIn ? $"👤 {UserSession.fullName}" : "Не авторизован",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = true,
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight
            };

            headerPanel.Controls.Add(userInfoLabel);
            headerPanel.Controls.Add(headerLabel);
            this.Controls.Add(headerPanel);

            tabControl1 = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(180, 30),
                Padding = new Point(10, 5)
            };
            this.Controls.Add(tabControl1);

            bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 120,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            label2 = new Label
            {
                Name = "label2",
                Text = "Сумма заказа: 0.00 руб.",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = _primaryColor,
                AutoSize = true,
                Location = new Point(20, 15)
            };
            bottomPanel.Controls.Add(label2);

            var buttonPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Location = new Point(20, 50),
                WrapContents = false
            };

            var buttons = new[]
            {
                new { Text = "ОФОРМИТЬ ЗАКАЗ", Name = "btnOrder", Click = (EventHandler)btnOrder_Click_1 },
                new { Text = "ОЧИСТИТЬ КОРЗИНУ", Name = "btnCancel", Click = (EventHandler)btnCancel_Click_1 },
                new { Text = "ОБНОВИТЬ", Name = "buttonUpdate", Click = (EventHandler)buttonUpdate_Click },
                new { Text = "МОИ ЗАКАЗЫ", Name = "button1", Click = (EventHandler)button1_Click },
                new { Text = "СТАТУС", Name = "btnStatus", Click = (EventHandler)btnStatus_Click }
            };

            foreach (var btnInfo in buttons)
            {
                var button = CreateStyledButton(btnInfo.Text, 180);
                button.Name = btnInfo.Name;
                button.Click += btnInfo.Click;
                buttonPanel.Controls.Add(button);
            }

            bottomPanel.Controls.Add(buttonPanel);
            this.Controls.Add(bottomPanel);
            this.Controls.SetChildIndex(bottomPanel, 0);
            this.Controls.SetChildIndex(tabControl1, 1);
            this.Controls.SetChildIndex(headerPanel, 2);

            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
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
                Margin = new Padding(5),
                UseMnemonic = false
            };

            button.MouseEnter += (s, e) => button.BackColor = _accentColor;
            button.MouseLeave += (s, e) => button.BackColor = _primaryColor;

            return button;
        }

        private void LoadCategoriesStructure()
        {
            _categories = DataBase.GetCategories();

            if (_categories == null || _categories.Count == 0)
            {
                MessageBox.Show("Не удалось загрузить категории товаров.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            tabControl1.TabPages.Clear();

            foreach (var category in _categories)
            {
                var tabPage = new TabPage($" {category.CategoryName.ToUpper()}")
                {
                    Tag = category.CategoryID,
                    BackColor = _secondaryColor,
                    Padding = new Padding(10),
                    Font = new Font("Segoe UI", 9F, FontStyle.Regular)
                };

                var flowPanel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,
                    BackColor = Color.Transparent,
                    Padding = new Padding(10),
                    AutoScrollMargin = new Size(10, 10)
                };

                tabPage.Controls.Add(flowPanel);
                tabControl1.TabPages.Add(tabPage);
            }

            if (tabControl1.TabPages.Count > 0)
            {
                LoadProductsForSelectedTab(tabControl1.TabPages[0]);
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab != null)
            {
                LoadProductsForSelectedTab(tabControl1.SelectedTab);
            }
        }

        private void LoadProductsForSelectedTab(TabPage selectedTab)
        {
            if (selectedTab.Tag is int categoryId)
            {
                var flowPanel = selectedTab.Controls.OfType<FlowLayoutPanel>().FirstOrDefault();

                if (flowPanel != null)
                {
                    var products = DataBase.GetProductsByCategoryId(categoryId);
                    DisplayProducts(flowPanel, products);
                }
            }
        }

        private void DisplayProducts(FlowLayoutPanel panel, List<Product> products)
        {
            panel.SuspendLayout();
            panel.Controls.Clear();

            if (products == null || products.Count == 0)
            {
                var emptyLabel = new Label
                {
                    Text = "В этой категории пока нет товаров",
                    AutoSize = true,
                    Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    Margin = new Padding(20)
                };
                panel.Controls.Add(emptyLabel);
                panel.ResumeLayout();
                return;
            }

            foreach (var product in products)
            {
                var productCard = CreateProductCard(product);
                panel.Controls.Add(productCard);
            }
            panel.ResumeLayout();
        }

        private Panel CreateProductCard(Product product)
        {
            var card = new Panel
            {
                Size = new Size(350, 180),
                Margin = new Padding(10),
                BackColor = _cardColor,
                BorderStyle = BorderStyle.None,
                Tag = product,
                Padding = new Padding(15)
            };

            card.Paint += (s, e) =>
            {
                var rect = card.ClientRectangle;
                rect.Inflate(-1, -1);
                ControlPaint.DrawBorder(e.Graphics, rect,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 200, 200), 1, ButtonBorderStyle.Solid);
            };

            var lblName = new Label
            {
                Text = product.ProductName,
                Location = new Point(10, 10),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = true,
                ForeColor = _textColor,
                MaximumSize = new Size(300, 0)
            };
            card.Controls.Add(lblName);

            var lblDesc = new Label
            {
                Text = string.IsNullOrEmpty(product.Description) ? "Описание отсутствует" : product.Description,
                Location = new Point(10, 35),
                Size = new Size(320, 40),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };
            card.Controls.Add(lblDesc);
            var lblPrice = new Label
            {
                Text = $"Цена: {product.Price:C}",
                Location = new Point(10, 80),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _primaryColor
            };
            card.Controls.Add(lblPrice);

            var stockColor = product.StockQuantity == 0 ? _warningColor : _successColor;
            var stockIcon = product.StockQuantity == 0 ? "❌" : "✅";
            var stockText = product.StockQuantity == 0 ? "Нет в наличии" : $"В наличии: {product.StockQuantity} шт.";

            var lblStock = new Label
            {
                Text = $"{stockIcon} {stockText}",
                Location = new Point(10, 105),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = stockColor
            };
            card.Controls.Add(lblStock);

            int currentCartQuantity = CartManager.Items.FirstOrDefault(item => item.ProductID == product.ProductID)?.Quantity ?? 0;

            var numQuantity = new NumericUpDown
            {
                Minimum = 0,
                Maximum = Math.Max(0, product.StockQuantity),
                Value = product.StockQuantity == 0 ? 0 : (currentCartQuantity > 0 ? currentCartQuantity : 1),
                Enabled = product.StockQuantity > 0,
                Location = new Point(180, 100),
                Size = new Size(60, 25),
                Font = new Font("Segoe UI", 9F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            if (numQuantity.Value > numQuantity.Maximum && numQuantity.Maximum > 0)
            {
                numQuantity.Value = numQuantity.Maximum;
            }

            card.Controls.Add(numQuantity);

            var btnAdd = new Button
            {
                Text = "В КОРЗИНУ",
                Location = new Point(250, 98),
                Size = new Size(90, 30),
                Tag = product.ProductID,
                Enabled = product.StockQuantity > 0,
                BackColor = product.StockQuantity > 0 ? _successColor : Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnAdd.Click += (s, e) => AddToCart(product, (int)numQuantity.Value);

            if (product.StockQuantity > 0)
            {
                btnAdd.MouseEnter += (s, e) => btnAdd.BackColor = Color.FromArgb(39, 174, 96);
                btnAdd.MouseLeave += (s, e) => btnAdd.BackColor = _successColor;
            }

            card.Controls.Add(btnAdd);

            return card;
        }

        private void AddToCart(Product product, int quantity)
        {
            if (quantity <= 0)
            {
                MessageBox.Show("Укажите количество больше 0.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (quantity > product.StockQuantity)
            {
                MessageBox.Show("Превышено доступное количество товара.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CartManager.AddOrUpdateItem(product.ProductID, product.ProductName, product.Price, quantity);
            UpdateTotalAmount();

            MessageBox.Show($" {product.ProductName} ({quantity} шт.) добавлен в корзину!\n\n" +
                          $"Общая сумма: {CartManager.GetTotalAmount():C}",
                "Корзина обновлена", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (tabControl1.SelectedTab != null)
            {
                LoadProductsForSelectedTab(tabControl1.SelectedTab);
            }
        }

        private void UpdateTotalAmount()
        {
            decimal total = CartManager.GetTotalAmount();
            var itemCount = CartManager.Items.Sum(item => item.Quantity);
            label2.Text = $"Сумма заказа: {total:C} руб. ({itemCount} шт.)";
            label2.ForeColor = total > 0 ? _primaryColor : Color.Gray;
        }

        private void btnOrder_Click_1(object sender, EventArgs e)
        {
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("Для оформления заказа необходимо войти в систему.", "Требуется авторизация",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CartManager.Items.Count == 0)
            {
                MessageBox.Show("Ваша корзина пуста. Добавьте товары перед оформлением заказа.", "Корзина пуста",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cartForm = new CartManager(UserSession.UserId);
            cartForm.ShowDialog();

            LoadCategoriesStructure();
            UpdateTotalAmount();
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            if (CartManager.Items.Count > 0)
            {
                var result = MessageBox.Show("Вы уверены, что хотите полностью очистить корзину?\n\n" +
                                           $"Товаров: {CartManager.Items.Sum(item => item.Quantity)} шт.\n" +
                                           $"Сумма: {CartManager.GetTotalAmount():C}",
                    "Очистка корзины", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    CartManager.ClearCart();
                    MessageBox.Show("Корзина успешно очищена", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCategoriesStructure();
                    UpdateTotalAmount();
                }
            }
            else
            {
                MessageBox.Show("Корзина уже пуста.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            LoadCategoriesStructure();
            UpdateTotalAmount();
            MessageBox.Show("Список товаров обновлен", "Обновление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            CheckAuthorizationStatus();
        }

        private void FormOrder_Load(object sender, EventArgs e)
        {
            Debug.WriteLine($"ФОРМА ЗАКАЗА ЗАГРУЖЕНА:");
            Debug.WriteLine($"- UserSession.IsLoggedIn: {UserSession.IsLoggedIn}");
            Debug.WriteLine($"- UserSession.UserId: {UserSession.UserId}");
            Debug.WriteLine($"- UserSession.Username: {UserSession.Username ?? "null"}");

            if (!UserSession.IsLoggedIn)
            {
                Debug.WriteLine("ПРЕДУПРЕЖДЕНИЕ: Пользователь не авторизован при загрузке FormOrder");
            }
        }

        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("Для просмотра заказов необходимо войти в систему.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var myOrdersForm = new CartManager();
            myOrdersForm.ShowDialog();
        }

        public void CheckAuthorizationStatus()
        {
            if (UserSession.IsLoggedIn && UserSession.UserId > 0)
            {

            }
            else
            {
                MessageBox.Show("Вы не авторизованы в системе.", "Статус авторизации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("Для просмотра заказов необходимо войти в систему.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ordersForm = new FormMyOrders(UserSession.UserId);
            ordersForm.Show();
            this.Hide();
        }

        private void dataGridViewUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void panelButtons_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}