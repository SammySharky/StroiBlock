using StroiBlock2.Models;
using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace StroiBlock2.FolderMain
{
    public partial class Formlog : Form
    {
        private readonly string _connStr = DataBase.connStr;

        private Panel _centerPanel;
        private Panel _bottomPanel;

        private readonly string _loginPlaceholder = "Логин";
        private readonly string _passwordPlaceholder = "Пароль";

        public Formlog()
        {
            InitializeComponent();
            SetupLayoutAndStyles();
        }

        private void SetupLayoutAndStyles()
        {
            this.Text = "Авторизация - СтройБлок";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(450, 400);
            this.Padding = new Padding(20);
            this.BackColor = Color.FromArgb(240, 245, 249);
            this.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var mainLayoutPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = false,
                Padding = new Padding(0)
            };
            this.Controls.Add(mainLayoutPanel);

            var headerLabel = new Label
            {
                Text = "ВХОД В СИСТЕМУ",
                Font = new Font("Segoe UI", 16.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 152, 219),
                TextAlign = ContentAlignment.MiddleCenter,
                Width = mainLayoutPanel.Width - mainLayoutPanel.Padding.Horizontal,
                Height = 60,
                Margin = new Padding(0, 0, 0, 30)
            };
            mainLayoutPanel.Controls.Add(headerLabel);

            _centerPanel = new Panel
            {
                Width = mainLayoutPanel.Width - mainLayoutPanel.Padding.Horizontal,
                Height = 200,
                Margin = new Padding(0, 0, 0, 10)
            };
            mainLayoutPanel.Controls.Add(_centerPanel);
            StyleCenterPanel(_centerPanel);

            _bottomPanel = new Panel
            {
                Width = mainLayoutPanel.Width - mainLayoutPanel.Padding.Horizontal,
                Height = 50,
                Margin = new Padding(0)
            };
            mainLayoutPanel.Controls.Add(_bottomPanel);
            StyleBottomPanel(_bottomPanel);
        }

        private void StyleCenterPanel(Panel panel)
        {
            var inputWidth = panel.Width;
            var inputHeight = 35;
            var inputMarginBottom = 15;

            txtUsername.Bounds = new Rectangle(
                (panel.Width - inputWidth) / 2,
                30,
                inputWidth,
                inputHeight);
            txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.ForeColor = Color.FromArgb(44, 62, 80);
            txtUsername.Text = _loginPlaceholder;
            txtUsername.ForeColor = Color.Gray;
            txtUsername.TextAlign = HorizontalAlignment.Left;
            txtUsername.Padding = new Padding(10, 0, 0, 0);

            txtUsername.Enter += (sender, e) => {
                if (txtUsername.Text == _loginPlaceholder && txtUsername.ForeColor == Color.Gray)
                {
                    txtUsername.Text = "";
                    txtUsername.ForeColor = Color.FromArgb(44, 62, 80);
                }
            };
            txtUsername.Leave += (sender, e) => {
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    txtUsername.Text = _loginPlaceholder;
                    txtUsername.ForeColor = Color.Gray;
                }
            };
            panel.Controls.Add(txtUsername);

            txtPassword.Bounds = new Rectangle(
                (panel.Width - inputWidth) / 2,
                txtUsername.Bottom + inputMarginBottom,
                inputWidth,
                inputHeight);
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.ForeColor = Color.FromArgb(44, 62, 80);
            txtPassword.Text = _passwordPlaceholder;
            txtPassword.ForeColor = Color.Gray;
            txtPassword.PasswordChar = '\0';
            txtPassword.TextAlign = HorizontalAlignment.Left;
            txtPassword.Padding = new Padding(10, 0, 0, 0);

            txtPassword.Enter += (sender, e) => {
                if (txtPassword.Text == _passwordPlaceholder && txtPassword.ForeColor == Color.Gray)
                {
                    txtPassword.Text = "";
                    txtPassword.ForeColor = Color.FromArgb(44, 62, 80);
                    txtPassword.PasswordChar = '*';
                }
            };
            txtPassword.Leave += (sender, e) => {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    txtPassword.Text = _passwordPlaceholder;
                    txtPassword.ForeColor = Color.Gray;
                    txtPassword.PasswordChar = '\0';
                }
            };
            panel.Controls.Add(txtPassword);

            var loginButton = new Button
            {
                Text = "ВОЙТИ",
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(inputWidth, 45),
                Cursor = Cursors.Hand,
                Location = new Point((panel.Width - inputWidth) / 2, txtPassword.Bottom + inputMarginBottom + 10)
            };
            loginButton.Click += button1_Click;

            loginButton.MouseEnter += (s, e) => { loginButton.BackColor = Color.FromArgb(41, 128, 185); };
            loginButton.MouseLeave += (s, e) => { loginButton.BackColor = Color.FromArgb(52, 152, 219); };
            panel.Controls.Add(loginButton);

            panel.Height = loginButton.Bottom + 30;
        }

        private void StyleBottomPanel(Panel panel)
        {
            var linkLabel = new LinkLabel
            {
                Text = "Нет аккаунта? Зарегистрируйтесь",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                LinkColor = Color.FromArgb(52, 152, 219),
                ActiveLinkColor = Color.FromArgb(41, 128, 185),
                VisitedLinkColor = Color.FromArgb(52, 152, 219),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
            };

            Size linkLabelSize = TextRenderer.MeasureText(linkLabel.Text, linkLabel.Font);
            linkLabel.Size = linkLabelSize;
            linkLabel.Location = new Point((panel.Width - linkLabel.Width) / 2, (panel.Height - linkLabel.Height) / 2);

            linkLabel.LinkClicked += linkLabel1_LinkClicked;
            panel.Controls.Add(linkLabel);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usernameInput = txtUsername.Text.Trim();
            string passwordInput = txtPassword.Text.Trim();

            if (usernameInput == _loginPlaceholder) usernameInput = "";
            if (passwordInput == _passwordPlaceholder) passwordInput = "";

            if (string.IsNullOrWhiteSpace(usernameInput) || string.IsNullOrWhiteSpace(passwordInput))
            {
                ShowWarningMessage("Пожалуйста, введите логин и пароль.", "Ошибка авторизации");
                return;
            }

            AuthenticateUser(usernameInput, passwordInput);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var registrationForm = new Formreg();
            registrationForm.Show();
            this.Hide();
        }

        private void Formlog_Load(object sender, EventArgs e)
        {
        }

        private void AuthenticateUser(string username, string password)
        {
            int userId = -1;
            string fetchedUsername = null;
            string fullName = null;
            bool loginSuccessful = false;

            if (username.Equals("admin", StringComparison.OrdinalIgnoreCase) && password.Equals("admin"))
            {
                userId = 1;
                fetchedUsername = "Администратор";
                fullName = "Администратор";
                loginSuccessful = true;
                Debug.WriteLine("Attempting to login as Admin (hardcoded).");
            }
            else
            {
                loginSuccessful = TryLoginFromDatabase(username, password, out userId, out fetchedUsername, out fullName);
            }

            if (loginSuccessful && userId > 0 && !string.IsNullOrEmpty(fetchedUsername))
            {
                LoginSuccess(userId, fetchedUsername, fullName);
            }
            else
            {
                ShowErrorMessage("Неверный логин или пароль.", "Ошибка авторизации");
            }
        }

        private bool TryLoginFromDatabase(string username, string password, out int userId, out string fetchedUsername, out string fullName)
        {
            userId = -1;
            fetchedUsername = null;
            fullName = null;

            try
            {
                using (var connection = new SqlConnection(_connStr))
                {
                    connection.Open();
                    string sqlQuery = "SELECT UserID, Логин, ФИО FROM Пользователи WHERE Логин = @Username AND Пароль = @Password";
                    using (var command = new SqlCommand(sqlQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userId = reader.GetInt32(reader.GetOrdinal("UserID"));
                                fetchedUsername = reader.GetString(reader.GetOrdinal("Логин"));

                                int fioOrdinal = reader.GetOrdinal("ФИО");
                                if (!reader.IsDBNull(fioOrdinal))
                                {
                                    fullName = reader.GetString(fioOrdinal);
                                }
                                else
                                {
                                    fullName = fetchedUsername;
                                }

                                Debug.WriteLine($"DB Login success for {fetchedUsername} (ID: {userId}), ФИО: {fullName}");
                                return true;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                HandleSqlError(ex);
            }
            catch (Exception ex)
            {
                HandleGeneralError(ex);
            }
            return false;
        }

        private void LoginSuccess(int userId, string username, string fullName)
        {
            UserSession.Login(userId, username, fullName);

            string welcomeName = !string.IsNullOrEmpty(fullName) ? fullName : username;
            ShowSuccessMessage($"Вход выполнен успешно! Добро пожаловать, {welcomeName}!", "Вход");

            if (username.Equals("Администратор", StringComparison.OrdinalIgnoreCase))
            {
                var adminForm = new Formadm();
                adminForm.Show();
            }
            else
            {
                var orderForm = new FormOrder();
                orderForm.Show();
            }

            this.Hide();
        }

        private void ShowErrorMessage(string message, string caption) { MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        private void ShowSuccessMessage(string message, string caption) { MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        private void ShowWarningMessage(string message, string caption) { MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning); }

        private void HandleSqlError(SqlException ex)
        {
            string errorMessage = $"Ошибка SQL при авторизации: {ex.Message}\nКод ошибки: {ex.Number}";
            MessageBox.Show(errorMessage, "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Debug.WriteLine($"SQL Exception during login: {ex.ToString()}");
        }
        private void HandleGeneralError(Exception ex)
        {
            string errorMessage = $"Произошла непредвиденная ошибка при авторизации: {ex.Message}";
            MessageBox.Show(errorMessage, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Debug.WriteLine($"General Exception during login: {ex.ToString()}");
        }
    }
}