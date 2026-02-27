using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace StroiBlock2.FolderMain
{
    public partial class Formreg : Form
    {
        private static readonly string _connectionString = @"Data Source=109.233.236.26;Initial Catalog=SBShopDB;User ID=stud;Password=123456789;Encrypt=True;TrustServerCertificate=True";

        private Panel _centerPanel;
        private Panel _bottomPanel;
        private TextBox _txtFullName;
        private TextBox _txtPhoneNumber;
        private TextBox _txtUsername;
        private TextBox _txtPassword;

        private const string FullNamePlaceholder = "ФИО";
        private const string PhonePlaceholder = "Телефон";
        private const string LoginPlaceholder = "Логин";
        private const string PasswordPlaceholder = "Пароль";

        private static class AppColors
        {
            public static readonly Color Background = Color.FromArgb(240, 245, 249);
            public static readonly Color Primary = Color.FromArgb(52, 152, 219);
            public static readonly Color PrimaryDark = Color.FromArgb(41, 128, 185);
            public static readonly Color TextNormal = Color.FromArgb(44, 62, 80);
            public static readonly Color TextPlaceholder = Color.Gray;
            public static readonly Color TextLight = Color.White;
        }

        public Formreg()
        {
            InitializeComponent();
            InitializeControls();
            SetupForm();
            SetupLayout();
            AttachEventHandlers();
        }

        private void InitializeControls()
        {
            _txtFullName = new TextBox();
            _txtPhoneNumber = new TextBox();
            _txtUsername = new TextBox();
            _txtPassword = new TextBox();
            _centerPanel = new Panel();
            _bottomPanel = new Panel();
        }

        private void SetupForm()
        {
            this.Text = "Регистрация - СтройБлок";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(450, 500);
            this.Padding = new Padding(20);
            this.BackColor = AppColors.Background;
            this.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void SetupLayout()
        {
            FlowLayoutPanel mainLayoutPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = false,
                Padding = new Padding(0)
            };
            this.Controls.Add(mainLayoutPanel);

            Label headerLabel = CreateHeaderLabel();
            mainLayoutPanel.Controls.Add(headerLabel);

            ConfigureCenterPanel();
            mainLayoutPanel.Controls.Add(_centerPanel);

            ConfigureBottomPanel();
            mainLayoutPanel.Controls.Add(_bottomPanel);
        }

        private Label CreateHeaderLabel()
        {
            return new Label
            {
                Text = "РЕГИСТРАЦИЯ",
                Font = new Font("Segoe UI", 16.5F, FontStyle.Bold),
                ForeColor = AppColors.Primary,
                TextAlign = ContentAlignment.MiddleCenter,
                Width = this.ClientSize.Width - this.Padding.Horizontal,
                Height = 60,
                Margin = new Padding(0, 0, 0, 20)
            };
        }

        private void ConfigureCenterPanel()
        {
            _centerPanel.Width = this.ClientSize.Width - this.Padding.Horizontal;
            _centerPanel.Height = 300;
            _centerPanel.Margin = new Padding(0, 0, 0, 10);

            Control[] controls = CreateCenterPanelControls();
            foreach (Control control in controls)
            {
                _centerPanel.Controls.Add(control);
            }

            _centerPanel.Height = controls[controls.Length - 1].Bottom + 20;
        }

        private Control[] CreateCenterPanelControls()
        {
            int inputWidth = _centerPanel.Width;
            int inputHeight = 35;
            int inputMarginBottom = 15;

            ConfigureTextField(_txtFullName, FullNamePlaceholder);
            _txtFullName.Bounds = new Rectangle(
                (_centerPanel.Width - inputWidth) / 2,
                20,
                inputWidth,
                inputHeight);

            ConfigureTextField(_txtPhoneNumber, PhonePlaceholder);
            _txtPhoneNumber.Bounds = new Rectangle(
                (_centerPanel.Width - inputWidth) / 2,
                _txtFullName.Bottom + inputMarginBottom,
                inputWidth,
                inputHeight);

            ConfigureTextField(_txtUsername, LoginPlaceholder);
            _txtUsername.Bounds = new Rectangle(
                (_centerPanel.Width - inputWidth) / 2,
                _txtPhoneNumber.Bottom + inputMarginBottom,
                inputWidth,
                inputHeight);

            ConfigurePasswordField(_txtPassword, PasswordPlaceholder);
            _txtPassword.Bounds = new Rectangle(
                (_centerPanel.Width - inputWidth) / 2,
                _txtUsername.Bottom + inputMarginBottom,
                inputWidth,
                inputHeight);

            Button registerButton = CreateRegisterButton(inputWidth);
            registerButton.Location = new Point(
                (_centerPanel.Width - inputWidth) / 2,
                _txtPassword.Bottom + inputMarginBottom + 15);

            return new Control[]
            {
                _txtFullName,
                _txtPhoneNumber,
                _txtUsername,
                _txtPassword,
                registerButton
            };
        }

        private void ConfigureBottomPanel()
        {
            _bottomPanel.Width = this.ClientSize.Width - this.Padding.Horizontal;
            _bottomPanel.Height = 50;
            _bottomPanel.Margin = new Padding(0);

            LinkLabel linkLabel = CreateLoginLinkLabel();
            _bottomPanel.Controls.Add(linkLabel);
        }

        private void ConfigureTextField(TextBox textBox, string placeholder)
        {
            textBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            textBox.BackColor = Color.White;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.ForeColor = AppColors.TextPlaceholder;
            textBox.Text = placeholder;
            textBox.TextAlign = HorizontalAlignment.Left;
            textBox.Padding = new Padding(10, 0, 0, 0);
        }

        private void ConfigurePasswordField(TextBox textBox, string placeholder)
        {
            ConfigureTextField(textBox, placeholder);
            textBox.PasswordChar = '\0';
        }

        private Button CreateRegisterButton(int width)
        {
            Button button = new Button
            {
                Text = "ЗАРЕГИСТРИРОВАТЬСЯ",
                BackColor = AppColors.Primary,
                ForeColor = AppColors.TextLight,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(width, 45),
                Cursor = Cursors.Hand
            };

            button.Click += BtnRegister_Click;
            button.MouseEnter += (s, e) => button.BackColor = AppColors.Primary;
            button.MouseLeave += (s, e) => button.BackColor = AppColors.Primary;

            return button;
        }

        private LinkLabel CreateLoginLinkLabel()
        {
            LinkLabel linkLabel = new LinkLabel
            {
                Text = "Уже есть аккаунт? Войдите",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                LinkColor = AppColors.Primary,
                ActiveLinkColor = AppColors.PrimaryDark,
                VisitedLinkColor = AppColors.Primary,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true
            };

            Size linkSize = TextRenderer.MeasureText(linkLabel.Text, linkLabel.Font);
            linkLabel.Size = linkSize;
            linkLabel.Location = new Point(
                (_bottomPanel.Width - linkLabel.Width) / 2,
                (_bottomPanel.Height - linkLabel.Height) / 2);

            linkLabel.LinkClicked += LinkLabel_LinkClicked;

            return linkLabel;
        }

        private void AttachEventHandlers()
        {
            _txtFullName.Enter += (s, e) => HandleTextBoxEnter(_txtFullName, FullNamePlaceholder, false);
            _txtFullName.Leave += (s, e) => HandleTextBoxLeave(_txtFullName, FullNamePlaceholder, false);

            _txtPhoneNumber.Enter += (s, e) => HandleTextBoxEnter(_txtPhoneNumber, PhonePlaceholder, false);
            _txtPhoneNumber.Leave += (s, e) => HandleTextBoxLeave(_txtPhoneNumber, PhonePlaceholder, false);

            _txtUsername.Enter += (s, e) => HandleTextBoxEnter(_txtUsername, LoginPlaceholder, false);
            _txtUsername.Leave += (s, e) => HandleTextBoxLeave(_txtUsername, LoginPlaceholder, false);

            _txtPassword.Enter += (s, e) => HandleTextBoxEnter(_txtPassword, PasswordPlaceholder, true);
            _txtPassword.Leave += (s, e) => HandleTextBoxLeave(_txtPassword, PasswordPlaceholder, true);
        }

        private void HandleTextBoxEnter(TextBox textBox, string placeholder, bool isPassword)
        {
            if (textBox.Text == placeholder && textBox.ForeColor == AppColors.TextPlaceholder)
            {
                textBox.Text = "";
                textBox.ForeColor = AppColors.TextNormal;
                if (isPassword)
                {
                    textBox.PasswordChar = '*';
                }
            }
        }

        private void HandleTextBoxLeave(TextBox textBox, string placeholder, bool isPassword)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = placeholder;
                textBox.ForeColor = AppColors.TextPlaceholder;
                if (isPassword)
                {
                    textBox.PasswordChar = '\0';
                }
            }
        }

        private void LinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Formlog loginForm = new Formlog();
            loginForm.Show();
            this.Hide();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            UserRegistrationData userData = GetUserInput();

            if (!ValidateUserInput(userData))
            {
                ShowWarningMessage("Пожалуйста, заполните все поля.");
                return;
            }

            RegisterUser(userData);
        }

        private class UserRegistrationData
        {
            public string FullName { get; set; }
            public string Phone { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
        }

        private UserRegistrationData GetUserInput()
        {
            UserRegistrationData data = new UserRegistrationData();

            data.FullName = GetTextIfNotPlaceholder(_txtFullName.Text, FullNamePlaceholder);
            data.Phone = GetTextIfNotPlaceholder(_txtPhoneNumber.Text, PhonePlaceholder);
            data.Username = GetTextIfNotPlaceholder(_txtUsername.Text, LoginPlaceholder);
            data.Password = GetTextIfNotPlaceholder(_txtPassword.Text, PasswordPlaceholder);

            return data;
        }

        private string GetTextIfNotPlaceholder(string text, string placeholder)
        {
            if (text == placeholder)
            {
                return "";
            }
            return text.Trim();
        }

        private bool ValidateUserInput(UserRegistrationData data)
        {
            if (string.IsNullOrWhiteSpace(data.FullName))
                return false;
            if (string.IsNullOrWhiteSpace(data.Phone))
                return false;
            if (string.IsNullOrWhiteSpace(data.Username))
                return false;
            if (string.IsNullOrWhiteSpace(data.Password))
                return false;

            return true;
        }

        private void RegisterUser(UserRegistrationData data)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    if (IsUsernameTaken(connection, data.Username))
                    {
                        ShowErrorMessage("Пользователь с таким логином уже существует.");
                        return;
                    }

                    if (InsertUser(connection, data))
                    {
                        ShowSuccessMessage("Регистрация прошла успешно!");
                        ClearForm();
                    }
                    else
                    {
                        ShowErrorMessage("Ошибка регистрации.");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Произошла ошибка при регистрации: {ex.Message}");
            }
        }

        private bool IsUsernameTaken(SqlConnection connection, string username)
        {
            string checkSql = "SELECT COUNT(*) FROM Пользователи WHERE Логин = @Логин";

            using (SqlCommand checkCommand = new SqlCommand(checkSql, connection))
            {
                checkCommand.Parameters.AddWithValue("@Логин", username);
                int userCount = (int)checkCommand.ExecuteScalar();
                return userCount > 0;
            }
        }

        private bool InsertUser(SqlConnection connection, UserRegistrationData data)
        {
            string insertSql = "INSERT INTO Пользователи (ФИО, Телефон, Логин, Пароль) VALUES (@ФИО, @Телефон, @Логин, @Пароль)";

            using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
            {
                insertCommand.Parameters.AddWithValue("@ФИО", data.FullName);
                insertCommand.Parameters.AddWithValue("@Телефон", data.Phone);
                insertCommand.Parameters.AddWithValue("@Логин", data.Username);
                insertCommand.Parameters.AddWithValue("@Пароль", data.Password);

                int rowsAffected = insertCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        private void ClearForm()
        {
            ResetTextBox(_txtFullName, FullNamePlaceholder, false);
            ResetTextBox(_txtPhoneNumber, PhonePlaceholder, false);
            ResetTextBox(_txtUsername, LoginPlaceholder, false);
            ResetTextBox(_txtPassword, PasswordPlaceholder, true);
        }

        private void ResetTextBox(TextBox textBox, string placeholder, bool isPassword)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = AppColors.TextPlaceholder;
            if (isPassword)
            {
                textBox.PasswordChar = '\0';
            }
        }

        private void Formreg_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowWarningMessage(string message)
        {
            MessageBox.Show(message, "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}