using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace CosmetologyClinic
{
    // ============================================================
    // КАСТОМНАЯ КНОПКА С СКРУГЛЁННЫМИ УГЛАМИ
    // ============================================================

    public class RoundedButton : Button
    {
        public int BorderRadius { get; set; } = 12;
        private Color _originalColor;

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            _originalColor = BackColor;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var rect = new Rectangle(0, 0, Width, Height);
            using (var path = GetRoundedRectangle(rect, BorderRadius))
            {
                pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var brush = new SolidBrush(BackColor))
                    pevent.Graphics.FillPath(brush, path);
                TextRenderer.DrawText(pevent.Graphics, Text, Font, rect, ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // ============================================================
    // ИНТЕРФЕЙСЫ
    // ============================================================

    public interface IPerson
    {
        string GetFullName();
        string GetContactInfo();
    }

    public interface IPriceable
    {
        decimal GetPrice();
        int GetDuration();
    }

    // ============================================================
    // МОДЕЛИ
    // ============================================================

    public class Client : IPerson
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Allergies { get; set; } = string.Empty;
        public string Contraindications { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public int TotalVisits { get; set; }
        public decimal TotalSpent { get; set; }

        public string GetFullName() => FullName;
        public string GetContactInfo() => $"{Phone} / {Email}";
        public override string ToString() => $"{FullName} ({Phone})";
    }

    public class Service : IPriceable
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public decimal GetPrice() => Price;
        public int GetDuration() => DurationMinutes;
        public override string ToString() => $"{Name} - {Price:C}";
    }

    public class Employee : IPerson
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; } = true;

        public string GetFullName() => FullName;
        public string GetContactInfo() => $"{Phone} / {Email}";
        public override string ToString() => $"{FullName} - {Position}";
    }

    public enum AppointmentStatus { Scheduled, Completed, Cancelled }

    public class Appointment
    {
        public int Id { get; set; }
        public Client? Client { get; set; }
        public Service? Service { get; set; }
        public Employee? Employee { get; set; }
        public DateTime DateTime { get; set; }
        public AppointmentStatus Status { get; set; }
        public string Notes { get; set; } = string.Empty;
        public decimal DepositPaid { get; set; }

        public decimal GetPrice() => Service?.GetPrice() ?? 0;
        public string GetStatusText() => Status switch
        {
            AppointmentStatus.Scheduled => "Запланировано",
            AppointmentStatus.Completed => "Завершено",
            AppointmentStatus.Cancelled => "Отменено",
            _ => "Неизвестно"
        };
    }

    public class VisitHistory
    {
        public int Id { get; set; }
        public Client? Client { get; set; }
        public Service? Service { get; set; }
        public Employee? Employee { get; set; }
        public DateTime Date { get; set; }
        public decimal PriceAtTime { get; set; }
        public string Feedback { get; set; } = string.Empty;
        public int Rating { get; set; }
    }

    // ============================================================
    // СЕРВИС ДЛЯ РАБОТЫ С JSON
    // ============================================================

    public class FileStorage
    {
        private readonly string _dataPath = "clinic_data.json";

        public void SaveData(List<Client> clients, List<Service> services, List<Employee> employees,
                             List<Appointment> appointments, List<VisitHistory> histories)
        {
            var data = new
            {
                Clients = clients,
                Services = services,
                Employees = employees,
                Appointments = appointments,
                VisitHistories = histories
            };
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_dataPath, JsonSerializer.Serialize(data, options));
        }

        public (List<Client>, List<Service>, List<Employee>, List<Appointment>, List<VisitHistory>) LoadData()
        {
            if (!File.Exists(_dataPath)) return (new(), new(), new(), new(), new());
            var json = File.ReadAllText(_dataPath);
            var data = JsonSerializer.Deserialize<DataContainer>(json);
            return (data?.Clients ?? new(), data?.Services ?? new(), data?.Employees ?? new(),
                    data?.Appointments ?? new(), data?.VisitHistories ?? new());
        }

        private class DataContainer
        {
            public List<Client> Clients { get; set; } = new();
            public List<Service> Services { get; set; } = new();
            public List<Employee> Employees { get; set; } = new();
            public List<Appointment> Appointments { get; set; } = new();
            public List<VisitHistory> VisitHistories { get; set; } = new();
        }
    }

    // ============================================================
    // СВЕТЛАЯ ФОРМА ВХОДА
    // ============================================================

    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private RoundedButton btnLogin;

        public LoginForm()
        {
            InitializeLightLogin();
        }

        private void InitializeLightLogin()
        {
            this.Text = "ЭстетикПро";
            this.Size = new Size(480, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Логотип
            var logoLabel = new Label
            {
                Text = "🏥",
                Font = new Font("Segoe UI", 48),
                ForeColor = Color.FromArgb(72, 84, 106),
                Location = new Point(200, 50),
                Size = new Size(80, 80),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(logoLabel);

            var lblTitle = new Label
            {
                Text = "ЭстетикПро",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(72, 84, 106),
                Location = new Point(0, 130),
                Size = new Size(480, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            var lblSubtitle = new Label
            {
                Text = "Информационная система косметологической клиники",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(120, 120, 130),
                Location = new Point(0, 170),
                Size = new Size(480, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblSubtitle);

            // Карточка входа
            var loginCard = new Panel
            {
                BackColor = Color.White,
                Size = new Size(380, 280),
                Location = new Point(50, 230),
                BorderStyle = BorderStyle.None
            };
            loginCard.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(220, 220, 230), 1))
                    e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, loginCard.Width - 1, loginCard.Height - 1));
            };

            var lblUser = new Label
            {
                Text = "Логин",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 90),
                Location = new Point(40, 35),
                Size = new Size(300, 20)
            };

            txtUsername = new TextBox
            {
                Location = new Point(40, 58),
                Size = new Size(300, 35),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "admin"
            };

            var lblPass = new Label
            {
                Text = "Пароль",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 90),
                Location = new Point(40, 110),
                Size = new Size(300, 20)
            };

            txtPassword = new TextBox
            {
                Location = new Point(40, 133),
                Size = new Size(300, 35),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●',
                Text = "1234"
            };

            btnLogin = new RoundedButton
            {
                Text = "Войти",
                Location = new Point(40, 200),
                Size = new Size(300, 45),
                BackColor = Color.FromArgb(52, 168, 83),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BorderRadius = 22
            };
            btnLogin.Click += (s, e) =>
            {
                if (txtUsername.Text.Trim() == "admin" && txtPassword.Text == "1234")
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                }
            };

            loginCard.Controls.Add(lblUser);
            loginCard.Controls.Add(txtUsername);
            loginCard.Controls.Add(lblPass);
            loginCard.Controls.Add(txtPassword);
            loginCard.Controls.Add(btnLogin);

            this.Controls.Add(loginCard);
        }
    }

    // ============================================================
    // ГЛАВНАЯ ФОРМА В СВЕТЛЫХ ТОНАХ
    // ============================================================

    public class MainForm : Form
    {
        private List<Client> _clients = new();
        private List<Service> _services = new();
        private List<Employee> _employees = new();
        private List<Appointment> _appointments = new();
        private List<VisitHistory> _visitHistories = new();
        private FileStorage _storage = new();
        private int _nextId = 1;

        private TabControl mainTabControl;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStats;
        private Panel headerPanel;
        private Panel sidebarPanel;

        private ListView listViewClients;
        private ListView listViewServices;
        private ListView listViewEmployees;
        private ListView listViewAppointments;
        private ListView listViewHistory;

        public MainForm()
        {
            InitializeLightDesign();
            LoadData();
        }
        private void RefreshDashboard()
        {
            // Находим вкладку "Главная"
            if (mainTabControl.TabPages.Count > 0)
            {
                var dashboardTab = mainTabControl.TabPages[0];
                dashboardTab.Controls.Clear();

                var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };

                var welcomeLabel = new Label
                {
                    Text = "Добро пожаловать в ЭстетикПро!",
                    Font = new Font("Segoe UI", 22, FontStyle.Bold),
                    ForeColor = Color.FromArgb(72, 84, 106),
                    Dock = DockStyle.Top,
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                panel.Controls.Add(welcomeLabel);

                var statsPanel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 140,
                    Padding = new Padding(20),
                    BackColor = Color.Transparent
                };

                var clientsCard = CreateStatCard("👥", _clients.Count.ToString(), "Клиентов", "#E8F0FE", "#1A73E8");
                var servicesCard = CreateStatCard("💅", _services.Count.ToString(), "Услуг", "#E6F4EA", "#34A853");
                var employeesCard = CreateStatCard("👩‍⚕️", _employees.Count.ToString(), "Сотрудников", "#FEF7E0", "#FBBC05");
                var revenueCard = CreateStatCard("💰", _visitHistories.Sum(v => v.PriceAtTime).ToString("C"), "Выручка", "#FCE8E6", "#EA4335");

                statsPanel.Controls.Add(clientsCard);
                statsPanel.Controls.Add(servicesCard);
                statsPanel.Controls.Add(employeesCard);
                statsPanel.Controls.Add(revenueCard);
                panel.Controls.Add(statsPanel);

                dashboardTab.Controls.Add(panel);
            }
        }
        private void InitializeLightDesign()
        {
            this.Text = "ЭстетикПро";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Боковая панель
            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 260,
                BackColor = Color.White
            };
            sidebarPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(230, 230, 240), 1))
                    e.Graphics.DrawLine(pen, sidebarPanel.Width - 1, 0, sidebarPanel.Width - 1, sidebarPanel.Height);
            };

            var logoLabel = new Label
            {
                Text = "🏥 ЭстетикПро",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(72, 84, 106),
                Location = new Point(25, 30),
                Size = new Size(210, 40),
                TextAlign = ContentAlignment.MiddleLeft
            };
            sidebarPanel.Controls.Add(logoLabel);

            // Меню
            string[] menuItems = { "🏠 Главная", "👤 Клиенты", "💅 Услуги", "👩‍⚕️ Сотрудники", "📅 Записи", "📜 История" };
            int yPos = 100;
            for (int i = 0; i < menuItems.Length; i++)
            {
                int index = i;
                var btn = new RoundedButton
                {
                    Text = menuItems[i],
                    Location = new Point(15, yPos),
                    Size = new Size(230, 45),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(80, 80, 90),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    BorderRadius = 10,
                    TextAlign = ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat
                };
                btn.Click += (s, e) =>
                {
                    mainTabControl.SelectedIndex = index;
                    foreach (var b in sidebarPanel.Controls.OfType<RoundedButton>())
                        b.BackColor = Color.White;
                    btn.BackColor = Color.FromArgb(235, 245, 255);
                };
                sidebarPanel.Controls.Add(btn);
                yPos += 55;
            }

            // Верхняя панель
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White
            };
            headerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(230, 230, 240), 1))
                    e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
            };

            var titleLabel = new Label
            {
                Text = "Добро пожаловать!",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(72, 84, 106),
                Location = new Point(280, 18),
                AutoSize = true
            };
            headerPanel.Controls.Add(titleLabel);

            var btnChangeBg = new RoundedButton
            {
                Text = "🎨 Сменить фон",
                Size = new Size(140, 36),
                Location = new Point(this.ClientSize.Width - 160, 12),
                BackColor = Color.FromArgb(52, 168, 83),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BorderRadius = 18
            };
            btnChangeBg.Click += (s, e) => ChangeBackground();
            headerPanel.Controls.Add(btnChangeBg);

            // Статусная строка
            statusStrip = new StatusStrip
            {
                BackColor = Color.FromArgb(240, 242, 245),
                ForeColor = Color.FromArgb(80, 80, 90)
            };
            lblStats = new ToolStripStatusLabel("Готов к работе");
            statusStrip.Items.Add(lblStats);

            // Вкладки
            mainTabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                Location = new Point(260, 60),
                Size = new Size(this.ClientSize.Width - 260, this.ClientSize.Height - 60)
            };

            var dashboardTab = new TabPage("🏠 Главная");
            dashboardTab.BackColor = Color.FromArgb(245, 247, 250);
            mainTabControl.TabPages.Add(dashboardTab);
            RefreshDashboard(); // Заполняем главную вкладку
            mainTabControl.TabPages.Add(CreateClientsTab());
            mainTabControl.TabPages.Add(CreateServicesTab());
            mainTabControl.TabPages.Add(CreateEmployeesTab());
            mainTabControl.TabPages.Add(CreateAppointmentsTab());
            mainTabControl.TabPages.Add(CreateHistoryTab());

            this.Controls.Add(mainTabControl);
            this.Controls.Add(headerPanel);
            this.Controls.Add(sidebarPanel);
            this.Controls.Add(statusStrip);

            this.Resize += (s, e) =>
            {
                btnChangeBg.Location = new Point(this.ClientSize.Width - 160, 12);
                mainTabControl.Size = new Size(this.ClientSize.Width - 260, this.ClientSize.Height - 60);
            };
        }

        private TabPage CreateDashboardTab()
        {
            var tab = new TabPage("🏠 Главная");
            tab.BackColor = Color.FromArgb(245, 247, 250);
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };

            var welcomeLabel = new Label
            {
                Text = "Добро пожаловать в ЭстетикПро!",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(72, 84, 106),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(welcomeLabel);

            var statsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 140,
                Padding = new Padding(20),
                BackColor = Color.Transparent
            };

            var clientsCard = CreateStatCard("👥", _clients.Count.ToString(), "Клиентов", "#E8F0FE", "#1A73E8");
            var servicesCard = CreateStatCard("💅", _services.Count.ToString(), "Услуг", "#E6F4EA", "#34A853");
            var employeesCard = CreateStatCard("👩‍⚕️", _employees.Count.ToString(), "Сотрудников", "#FEF7E0", "#FBBC05");
            var revenueCard = CreateStatCard("💰", _visitHistories.Sum(v => v.PriceAtTime).ToString("C"), "Выручка", "#FCE8E6", "#EA4335");

            statsPanel.Controls.Add(clientsCard);
            statsPanel.Controls.Add(servicesCard);
            statsPanel.Controls.Add(employeesCard);
            statsPanel.Controls.Add(revenueCard);
            panel.Controls.Add(statsPanel);

            tab.Controls.Add(panel);
            return tab;
        }

        private Panel CreateStatCard(string icon, string value, string label, string bgColor, string textColor)
        {
            var card = new Panel
            {
                Size = new Size(240, 100),
                BackColor = Color.FromArgb(250, 250, 255),
                Margin = new Padding(15)
            };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(230, 230, 240), 1))
                    e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, card.Width - 1, card.Height - 1));
            };

            var iconLabel = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 32),
                ForeColor = ColorTranslator.FromHtml(textColor),
                Location = new Point(15, 28),
                AutoSize = true
            };
            var valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml(textColor),
                Location = new Point(100, 25),
                AutoSize = true
            };
            var textLabel = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 100, 110),
                Location = new Point(100, 58),
                AutoSize = true
            };

            card.Controls.Add(iconLabel);
            card.Controls.Add(valueLabel);
            card.Controls.Add(textLabel);
            return card;
        }

        private void ChangeBackground()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        this.BackgroundImage?.Dispose();
                        this.BackgroundImage = Image.FromFile(ofd.FileName);
                        this.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка загрузки фона: " + ex.Message);
                    }
                }
            }
        }

        // ========== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ==========

        private ListView CreateListView(string[] columns, int[] widths)
        {
            var listView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(80, 80, 90),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9)
            };
            listView.OwnerDraw = true;
            listView.DrawColumnHeader += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(248, 249, 250)))
                    e.Graphics.FillRectangle(brush, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, new Font("Segoe UI", 9, FontStyle.Bold), e.Bounds,
                    Color.FromArgb(72, 84, 106), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            listView.DrawSubItem += (s, e) =>
            {
                using (var brush = new SolidBrush(e.Item.Selected ? Color.FromArgb(220, 240, 255) : Color.White))
                    e.Graphics.FillRectangle(brush, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.SubItem.Text, new Font("Segoe UI", 9), e.Bounds,
                    Color.FromArgb(80, 80, 90), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            };
            listView.DrawItem += (s, e) => e.DrawDefault = false;

            for (int i = 0; i < columns.Length; i++)
                listView.Columns.Add(columns[i], widths[i]);

            return listView;
        }

        private Panel CreateBottomPanel()
        {
            return new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.White
            };
        }

        private RoundedButton CreateStyledButton(string text, Color color, Point location)
        {
            return new RoundedButton
            {
                Text = text,
                Location = location,
                Size = new Size(140, 36),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = color,
                ForeColor = Color.White,
                BorderRadius = 18
            };
        }

        // ========== ВКЛАДКА КЛИЕНТЫ ==========

        private TabPage CreateClientsTab()
        {
            var tab = new TabPage("👤 Клиенты");
            tab.BackColor = Color.FromArgb(245, 247, 250);
            var panel = new Panel { Dock = DockStyle.Fill };

            listViewClients = CreateListView(new[] { "ID", "ФИО", "Телефон", "Email", "Визитов", "Потрачено" },
                new[] { 50, 200, 120, 200, 70, 100 });

            var bottomPanel = CreateBottomPanel();

            var btnAdd = CreateStyledButton("➕ Добавить", Color.FromArgb(52, 168, 83), new Point(10, 8));
            btnAdd.Click += (s, e) =>
            {
                var form = new ClientForm();
                if (form.ShowDialog() == DialogResult.OK && form.Client != null)
                {
                    form.Client.Id = GetNextId();
                    _clients.Add(form.Client);
                    SaveAll();
                    RefreshClientsList();
                }
            };

            var btnEdit = CreateStyledButton("✏ Редактировать", Color.FromArgb(66, 133, 244), new Point(160, 8));
            btnEdit.Click += (s, e) =>
            {
                if (listViewClients.SelectedItems.Count > 0)
                {
                    int id = int.Parse(listViewClients.SelectedItems[0].Text);
                    var client = _clients.FirstOrDefault(c => c.Id == id);
                    if (client != null)
                    {
                        var form = new ClientForm(client);
                        if (form.ShowDialog() == DialogResult.OK && form.Client != null)
                        {
                            client.FullName = form.Client.FullName;
                            client.Phone = form.Client.Phone;
                            client.Email = form.Client.Email;
                            client.BirthDate = form.Client.BirthDate;
                            client.Allergies = form.Client.Allergies;
                            client.Contraindications = form.Client.Contraindications;
                            SaveAll();
                            RefreshClientsList();
                        }
                    }
                }
            };

            var btnDelete = CreateStyledButton("🗑 Удалить", Color.FromArgb(234, 67, 53), new Point(310, 8));
            btnDelete.Click += (s, e) =>
            {
                if (listViewClients.SelectedItems.Count > 0)
                {
                    int id = int.Parse(listViewClients.SelectedItems[0].Text);
                    var client = _clients.FirstOrDefault(c => c.Id == id);
                    if (client != null && MessageBox.Show($"Удалить клиента {client.FullName}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _clients.Remove(client);
                        SaveAll();
                        RefreshClientsList();
                    }
                }
            };

            bottomPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            panel.Controls.Add(listViewClients);
            panel.Controls.Add(bottomPanel);
            tab.Controls.Add(panel);
            tab.Enter += (s, e) => RefreshClientsList();
            return tab;
        }

        // ========== ВКЛАДКА УСЛУГИ ==========

        private TabPage CreateServicesTab()
        {
            var tab = new TabPage("💅 Услуги");
            tab.BackColor = Color.FromArgb(245, 247, 250);
            var panel = new Panel { Dock = DockStyle.Fill };

            listViewServices = CreateListView(new[] { "ID", "Название", "Категория", "Цена", "Длительность" },
                new[] { 50, 200, 150, 100, 100 });

            var bottomPanel = CreateBottomPanel();

            var btnAdd = CreateStyledButton("➕ Добавить", Color.FromArgb(52, 168, 83), new Point(10, 8));
            btnAdd.Click += (s, e) =>
            {
                var form = new ServiceForm();
                if (form.ShowDialog() == DialogResult.OK && form.Service != null)
                {
                    form.Service.Id = GetNextId();
                    _services.Add(form.Service);
                    SaveAll();
                    RefreshServicesList();
                }
            };

            var btnEdit = CreateStyledButton("✏ Редактировать", Color.FromArgb(66, 133, 244), new Point(160, 8));
            btnEdit.Click += (s, e) =>
            {
                if (listViewServices.SelectedItems.Count > 0)
                {
                    int id = int.Parse(listViewServices.SelectedItems[0].Text);
                    var service = _services.FirstOrDefault(s => s.Id == id);
                    if (service != null)
                    {
                        var form = new ServiceForm(service);
                        if (form.ShowDialog() == DialogResult.OK && form.Service != null)
                        {
                            service.Name = form.Service.Name;
                            service.Category = form.Service.Category;
                            service.Price = form.Service.Price;
                            service.DurationMinutes = form.Service.DurationMinutes;
                            service.Description = form.Service.Description;
                            SaveAll();
                            RefreshServicesList();
                        }
                    }
                }
            };

            var btnDelete = CreateStyledButton("🗑 Удалить", Color.FromArgb(234, 67, 53), new Point(310, 8));
            btnDelete.Click += (s, e) =>
            {
                if (listViewServices.SelectedItems.Count > 0)
                {
                    int id = int.Parse(listViewServices.SelectedItems[0].Text);
                    var service = _services.FirstOrDefault(s => s.Id == id);
                    if (service != null && MessageBox.Show($"Удалить услугу {service.Name}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _services.Remove(service);
                        SaveAll();
                        RefreshServicesList();
                    }
                }
            };

            bottomPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            panel.Controls.Add(listViewServices);
            panel.Controls.Add(bottomPanel);
            tab.Controls.Add(panel);
            tab.Enter += (s, e) => RefreshServicesList();
            return tab;
        }

        // ========== ВКЛАДКА СОТРУДНИКИ ==========

        private TabPage CreateEmployeesTab()
        {
            var tab = new TabPage("👩‍⚕️ Сотрудники");
            tab.BackColor = Color.FromArgb(245, 247, 250);
            var panel = new Panel { Dock = DockStyle.Fill };

            listViewEmployees = CreateListView(new[] { "ID", "ФИО", "Должность", "Специализация", "Телефон" },
                new[] { 50, 200, 150, 150, 120 });

            var bottomPanel = CreateBottomPanel();

            var btnAdd = CreateStyledButton("➕ Добавить", Color.FromArgb(52, 168, 83), new Point(10, 8));
            btnAdd.Click += (s, e) =>
            {
                var form = new EmployeeForm();
                if (form.ShowDialog() == DialogResult.OK && form.Employee != null)
                {
                    form.Employee.Id = GetNextId();
                    _employees.Add(form.Employee);
                    SaveAll();
                    RefreshEmployeesList();
                }
            };

            var btnEdit = CreateStyledButton("✏ Редактировать", Color.FromArgb(66, 133, 244), new Point(160, 8));
            btnEdit.Click += (s, e) =>
            {
                if (listViewEmployees.SelectedItems.Count > 0)
                {
                    int id = int.Parse(listViewEmployees.SelectedItems[0].Text);
                    var employee = _employees.FirstOrDefault(e => e.Id == id);
                    if (employee != null)
                    {
                        var form = new EmployeeForm(employee);
                        if (form.ShowDialog() == DialogResult.OK && form.Employee != null)
                        {
                            employee.FullName = form.Employee.FullName;
                            employee.Position = form.Employee.Position;
                            employee.Specialization = form.Employee.Specialization;
                            employee.Phone = form.Employee.Phone;
                            employee.Email = form.Employee.Email;
                            SaveAll();
                            RefreshEmployeesList();
                        }
                    }
                }
            };

            var btnDelete = CreateStyledButton("🗑 Удалить", Color.FromArgb(234, 67, 53), new Point(310, 8));
            btnDelete.Click += (s, e) =>
            {
                if (listViewEmployees.SelectedItems.Count > 0)
                {
                    int id = int.Parse(listViewEmployees.SelectedItems[0].Text);
                    var employee = _employees.FirstOrDefault(e => e.Id == id);
                    if (employee != null && MessageBox.Show($"Удалить сотрудника {employee.FullName}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _employees.Remove(employee);
                        SaveAll();
                        RefreshEmployeesList();
                    }
                }
            };

            bottomPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            panel.Controls.Add(listViewEmployees);
            panel.Controls.Add(bottomPanel);
            tab.Controls.Add(panel);
            tab.Enter += (s, e) => RefreshEmployeesList();
            return tab;
        }

        // ========== ВКЛАДКА ЗАПИСИ ==========

        private TabPage CreateAppointmentsTab()
        {
            var tab = new TabPage("📅 Записи");
            tab.BackColor = Color.FromArgb(245, 247, 250);
            var panel = new Panel { Dock = DockStyle.Fill };

            listViewAppointments = CreateListView(new[] { "ID", "Дата/Время", "Клиент", "Услуга", "Сотрудник", "Статус" },
                new[] { 50, 130, 200, 150, 180, 100 });

            var bottomPanel = CreateBottomPanel();

            var btnAdd = CreateStyledButton("➕ Новая запись", Color.FromArgb(52, 168, 83), new Point(10, 8));
            btnAdd.Click += (s, e) =>
            {
                if (_clients.Count == 0 || _services.Count == 0 || _employees.Count == 0)
                {
                    MessageBox.Show("Добавьте клиентов, услуги и сотрудников!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var form = new AppointmentForm(_clients, _services, _employees, _appointments);
                if (form.ShowDialog() == DialogResult.OK && form.Appointment != null)
                {
                    bool isBusy = _appointments.Any(a => a.Employee != null &&
                                                          a.Employee.Id == form.Appointment.Employee.Id &&
                                                          a.DateTime == form.Appointment.DateTime &&
                                                          a.Status != AppointmentStatus.Cancelled &&
                                                          a.Status != AppointmentStatus.Completed);
                    if (isBusy)
                    {
                        MessageBox.Show("⚠️ Сотрудник уже занят в это время!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    form.Appointment.Id = GetNextId();
                    _appointments.Add(form.Appointment);
                    SaveAll();
                    RefreshAppointmentsList();
                }
            };

            var btnComplete = CreateStyledButton("✅ Завершить", Color.FromArgb(251, 188, 5), new Point(160, 8));
            btnComplete.Click += (s, e) =>
            {
                if (listViewAppointments.SelectedItems.Count > 0)
                {
                    int id = int.Parse(listViewAppointments.SelectedItems[0].Text);
                    var apt = _appointments.FirstOrDefault(a => a.Id == id);
                    if (apt != null && apt.Status == AppointmentStatus.Scheduled)
                    {
                        apt.Status = AppointmentStatus.Completed;

                        if (apt.Client != null && apt.Service != null && apt.Employee != null)
                        {
                            var visit = new VisitHistory
                            {
                                Id = GetNextId(),
                                Client = apt.Client,
                                Service = apt.Service,
                                Employee = apt.Employee,
                                Date = apt.DateTime,
                                PriceAtTime = apt.GetPrice()
                            };
                            _visitHistories.Add(visit);
                            apt.Client.TotalVisits++;
                            apt.Client.TotalSpent += apt.GetPrice();
                        }

                        SaveAll();
                        RefreshAppointmentsList();
                        RefreshHistoryList();
                        MessageBox.Show("Визит завершён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            };

            var btnCancel = CreateStyledButton("❌ Отменить", Color.FromArgb(234, 67, 53), new Point(310, 8));
            btnCancel.Click += (s, e) =>
            {
                if (listViewAppointments.SelectedItems.Count > 0)
                {
                    int id = int.Parse(listViewAppointments.SelectedItems[0].Text);
                    var apt = _appointments.FirstOrDefault(a => a.Id == id);
                    if (apt != null && apt.Status == AppointmentStatus.Scheduled)
                    {
                        apt.Status = AppointmentStatus.Cancelled;
                        SaveAll();
                        RefreshAppointmentsList();
                        MessageBox.Show("Запись отменена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            };

            var btnDelete = CreateStyledButton("🗑 Удалить запись", Color.FromArgb(234, 67, 53), new Point(460, 8));
            btnDelete.Click += (s, e) =>
            {
                if (listViewAppointments.SelectedItems.Count > 0)
                {
                    int id = int.Parse(listViewAppointments.SelectedItems[0].Text);
                    var apt = _appointments.FirstOrDefault(a => a.Id == id);
                    if (apt != null && MessageBox.Show($"Удалить запись #{apt.Id} от {apt.DateTime:dd.MM.yyyy HH:mm}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _appointments.Remove(apt);
                        SaveAll();
                        RefreshAppointmentsList();
                        MessageBox.Show("Запись удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            };

            bottomPanel.Controls.AddRange(new Control[] { btnAdd, btnComplete, btnCancel, btnDelete });
            panel.Controls.Add(listViewAppointments);
            panel.Controls.Add(bottomPanel);
            tab.Controls.Add(panel);
            tab.Enter += (s, e) => RefreshAppointmentsList();
            return tab;
        }

        // ========== ВКЛАДКА ИСТОРИЯ ==========

        private TabPage CreateHistoryTab()
        {
            var tab = new TabPage("📜 История визитов");
            tab.BackColor = Color.FromArgb(245, 247, 250);
            var panel = new Panel { Dock = DockStyle.Fill };

            listViewHistory = CreateListView(new[] { "ID", "Дата", "Клиент", "Услуга", "Сотрудник", "Стоимость" },
                new[] { 50, 100, 200, 150, 180, 100 });

            var bottomPanel = CreateBottomPanel();

            var btnRefresh = CreateStyledButton("🔄 Обновить", Color.FromArgb(66, 133, 244), new Point(10, 8));
            btnRefresh.Click += (s, e) => RefreshHistoryList();

            var btnRevenue = CreateStyledButton("💰 Отчёт по выручке", Color.FromArgb(52, 168, 83), new Point(160, 8));
            btnRevenue.Click += (s, e) =>
            {
                var total = _visitHistories.Sum(v => v.PriceAtTime);
                MessageBox.Show($"📊 Общая выручка: {total:C}\n✅ Завершённых визитов: {_visitHistories.Count}\n👥 Всего клиентов: {_clients.Count}", "Финансовый отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            var btnDelete = CreateStyledButton("🗑 Удалить из истории", Color.FromArgb(234, 67, 53), new Point(310, 8));
            btnDelete.Click += (s, e) =>
            {
                if (listViewHistory.SelectedItems.Count > 0)
                {
                    int id = int.Parse(listViewHistory.SelectedItems[0].Text);
                    var history = _visitHistories.FirstOrDefault(v => v.Id == id);
                    if (history != null && MessageBox.Show($"Удалить запись из истории?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _visitHistories.Remove(history);
                        SaveAll();
                        RefreshHistoryList();
                        UpdateStats();
                    }
                }
            };

            bottomPanel.Controls.AddRange(new Control[] { btnRefresh, btnRevenue, btnDelete });
            panel.Controls.Add(listViewHistory);
            panel.Controls.Add(bottomPanel);
            tab.Controls.Add(panel);
            tab.Enter += (s, e) => RefreshHistoryList();
            return tab;
        }

        // ========== МЕТОДЫ ОБНОВЛЕНИЯ ==========

        private void RefreshClientsList()
        {
            listViewClients.Items.Clear();
            foreach (var c in _clients)
            {
                var item = new ListViewItem(c.Id.ToString());
                item.SubItems.Add(c.FullName);
                item.SubItems.Add(c.Phone);
                item.SubItems.Add(c.Email);
                item.SubItems.Add(c.TotalVisits.ToString());
                item.SubItems.Add(c.TotalSpent.ToString("C"));
                listViewClients.Items.Add(item);
            }
            UpdateStats();
        }

        private void RefreshServicesList()
        {
            listViewServices.Items.Clear();
            foreach (var s in _services)
            {
                var item = new ListViewItem(s.Id.ToString());
                item.SubItems.Add(s.Name);
                item.SubItems.Add(s.Category);
                item.SubItems.Add(s.Price.ToString("C"));
                item.SubItems.Add($"{s.DurationMinutes} мин");
                listViewServices.Items.Add(item);
            }
        }

        private void RefreshEmployeesList()
        {
            listViewEmployees.Items.Clear();
            foreach (var e in _employees)
            {
                var item = new ListViewItem(e.Id.ToString());
                item.SubItems.Add(e.FullName);
                item.SubItems.Add(e.Position);
                item.SubItems.Add(e.Specialization);
                item.SubItems.Add(e.Phone);
                listViewEmployees.Items.Add(item);
            }
        }

        private void RefreshAppointmentsList()
        {
            listViewAppointments.Items.Clear();
            foreach (var a in _appointments.OrderBy(a => a.DateTime))
            {
                var item = new ListViewItem(a.Id.ToString());
                item.SubItems.Add(a.DateTime.ToString("dd.MM.yyyy HH:mm"));
                item.SubItems.Add(a.Client?.GetFullName() ?? "-");
                item.SubItems.Add(a.Service?.Name ?? "-");
                item.SubItems.Add(a.Employee?.GetFullName() ?? "-");
                item.SubItems.Add(a.GetStatusText());
                listViewAppointments.Items.Add(item);
            }
        }

        private void RefreshHistoryList()
        {
            listViewHistory.Items.Clear();
            foreach (var v in _visitHistories.OrderByDescending(v => v.Date))
            {
                var item = new ListViewItem(v.Id.ToString());
                item.SubItems.Add(v.Date.ToString("dd.MM.yyyy"));
                item.SubItems.Add(v.Client?.GetFullName() ?? "-");
                item.SubItems.Add(v.Service?.Name ?? "-");
                item.SubItems.Add(v.Employee?.GetFullName() ?? "-");
                item.SubItems.Add(v.PriceAtTime.ToString("C"));
                listViewHistory.Items.Add(item);
            }
        }

        private void UpdateStats()
        {
            var totalRevenue = _visitHistories.Sum(v => v.PriceAtTime);
            lblStats.Text = $"📊 Клиентов: {_clients.Count} | Услуг: {_services.Count} | Сотрудников: {_employees.Count} | Выручка: {totalRevenue:C} | {DateTime.Now:HH:mm:ss}";

            // Обновляем главную вкладку
            RefreshDashboard();
        }

        private void LoadData()
        {
            (_clients, _services, _employees, _appointments, _visitHistories) = _storage.LoadData();
            UpdateIds();
            RefreshClientsList();
            RefreshServicesList();
            RefreshEmployeesList();
            RefreshAppointmentsList();
            RefreshHistoryList();
            UpdateStats();
        }

        private void UpdateIds()
        {
            int maxId = 0;
            if (_clients.Any()) maxId = Math.Max(maxId, _clients.Max(c => c.Id));
            if (_services.Any()) maxId = Math.Max(maxId, _services.Max(s => s.Id));
            if (_employees.Any()) maxId = Math.Max(maxId, _employees.Max(e => e.Id));
            if (_appointments.Any()) maxId = Math.Max(maxId, _appointments.Max(a => a.Id));
            if (_visitHistories.Any()) maxId = Math.Max(maxId, _visitHistories.Max(v => v.Id));
            _nextId = maxId + 1;
        }

        private int GetNextId() => _nextId++;

        private void SaveAll()
        {
            _storage.SaveData(_clients, _services, _employees, _appointments, _visitHistories);
            UpdateIds();
            UpdateStats();
        }
    }

    // ============================================================
    // ФОРМЫ ДЛЯ ДОБАВЛЕНИЯ/РЕДАКТИРОВАНИЯ (СВЕТЛЫЕ)
    // ============================================================

    public class ClientForm : Form
    {
        public Client? Client { get; set; }
        private TextBox txtFullName = new();
        private TextBox txtPhone = new();
        private TextBox txtEmail = new();
        private TextBox txtAllergies = new();
        private TextBox txtContraindications = new();
        private DateTimePicker dtpBirthDate = new();

        public ClientForm(Client? client = null)
        {
            this.Text = client == null ? "➕ Добавление клиента" : "✏ Редактирование клиента";
            this.Size = new Size(480, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Client = client ?? new Client();

            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25),
                ColumnCount = 2,
                RowCount = 7
            };
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddLabelAndControl(mainPanel, "ФИО:", 0, txtFullName);
            AddLabelAndControl(mainPanel, "Телефон:", 1, txtPhone);
            AddLabelAndControl(mainPanel, "Email:", 2, txtEmail);
            AddLabelAndControl(mainPanel, "Дата рождения:", 3, dtpBirthDate);
            AddLabelAndControl(mainPanel, "Аллергии:", 4, txtAllergies);
            AddLabelAndControl(mainPanel, "Противопоказания:", 5, txtContraindications);

            var btnSave = new RoundedButton
            {
                Text = "💾 Сохранить",
                BackColor = Color.FromArgb(52, 168, 83),
                ForeColor = Color.White,
                Height = 40,
                Width = 130,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 20
            };
            btnSave.Click += (s, e) =>
            {
                if (Client != null)
                {
                    Client.FullName = txtFullName.Text;
                    Client.Phone = txtPhone.Text;
                    Client.Email = txtEmail.Text;
                    Client.BirthDate = dtpBirthDate.Value;
                    Client.Allergies = txtAllergies.Text;
                    Client.Contraindications = txtContraindications.Text;
                    if (Client.RegistrationDate == DateTime.MinValue) Client.RegistrationDate = DateTime.Now;
                }
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnCancel = new RoundedButton
            {
                Text = "❌ Отмена",
                BackColor = Color.FromArgb(234, 67, 53),
                ForeColor = Color.White,
                Height = 40,
                Width = 130,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 20
            };
            btnCancel.Click += (s, e) => Close();

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 70, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(15) };
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnSave);

            this.Controls.Add(mainPanel);
            this.Controls.Add(buttonPanel);

            if (client != null) LoadData();
        }

        private void AddLabelAndControl(TableLayoutPanel panel, string text, int row, Control control)
        {
            var label = new Label
            {
                Text = text,
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(72, 84, 106)
            };
            control.Dock = DockStyle.Fill;
            control.Font = new Font("Segoe UI", 10);
            control.BackColor = Color.FromArgb(248, 249, 250);
            panel.Controls.Add(label, 0, row);
            panel.Controls.Add(control, 1, row);
        }

        private void LoadData()
        {
            if (Client != null)
            {
                txtFullName.Text = Client.FullName;
                txtPhone.Text = Client.Phone;
                txtEmail.Text = Client.Email;
                dtpBirthDate.Value = Client.BirthDate == DateTime.MinValue ? DateTime.Now.AddYears(-20) : Client.BirthDate;
                txtAllergies.Text = Client.Allergies;
                txtContraindications.Text = Client.Contraindications;
            }
        }
    }

    public class ServiceForm : Form
    {
        public Service? Service { get; set; }
        private TextBox txtName = new();
        private TextBox txtDescription = new();
        private ComboBox cmbCategory = new();
        private NumericUpDown nudPrice = new();
        private NumericUpDown nudDuration = new();

        public ServiceForm(Service? service = null)
        {
            this.Text = service == null ? "➕ Добавление услуги" : "✏ Редактирование услуги";
            this.Size = new Size(480, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Service = service ?? new Service();

            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25),
                ColumnCount = 2,
                RowCount = 6
            };
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new[] { "Косметология", "Массаж", "Аппаратные процедуры", "Уход за лицом", "Уход за телом" });
            nudPrice.DecimalPlaces = 2;
            nudPrice.Minimum = 0;
            nudPrice.Maximum = 100000;
            nudDuration.Minimum = 5;
            nudDuration.Maximum = 480;
            txtDescription.Multiline = true;
            txtDescription.Height = 80;

            AddLabelAndControl(mainPanel, "Название:", 0, txtName);
            AddLabelAndControl(mainPanel, "Категория:", 1, cmbCategory);
            AddLabelAndControl(mainPanel, "Цена (₽):", 2, nudPrice);
            AddLabelAndControl(mainPanel, "Длительность (мин):", 3, nudDuration);
            AddLabelAndControl(mainPanel, "Описание:", 4, txtDescription);

            var btnSave = new RoundedButton
            {
                Text = "💾 Сохранить",
                BackColor = Color.FromArgb(52, 168, 83),
                ForeColor = Color.White,
                Height = 40,
                Width = 130,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 20
            };
            btnSave.Click += (s, e) =>
            {
                if (Service != null)
                {
                    Service.Name = txtName.Text;
                    Service.Category = cmbCategory.SelectedItem?.ToString() ?? "Косметология";
                    Service.Price = nudPrice.Value;
                    Service.DurationMinutes = (int)nudDuration.Value;
                    Service.Description = txtDescription.Text;
                }
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnCancel = new RoundedButton
            {
                Text = "❌ Отмена",
                BackColor = Color.FromArgb(234, 67, 53),
                ForeColor = Color.White,
                Height = 40,
                Width = 130,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 20
            };
            btnCancel.Click += (s, e) => Close();

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 70, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(15) };
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnSave);

            this.Controls.Add(mainPanel);
            this.Controls.Add(buttonPanel);

            if (service != null) LoadData();
        }

        private void AddLabelAndControl(TableLayoutPanel panel, string text, int row, Control control)
        {
            var label = new Label
            {
                Text = text,
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(72, 84, 106)
            };
            control.Dock = DockStyle.Fill;
            control.Font = new Font("Segoe UI", 10);
            control.BackColor = Color.FromArgb(248, 249, 250);
            panel.Controls.Add(label, 0, row);
            panel.Controls.Add(control, 1, row);
        }

        private void LoadData()
        {
            if (Service != null)
            {
                txtName.Text = Service.Name;
                cmbCategory.SelectedItem = Service.Category;
                nudPrice.Value = Service.Price;
                nudDuration.Value = Service.DurationMinutes;
                txtDescription.Text = Service.Description;
            }
        }
    }

    public class EmployeeForm : Form
    {
        public Employee? Employee { get; set; }
        private TextBox txtFullName = new();
        private TextBox txtSpecialization = new();
        private TextBox txtPhone = new();
        private TextBox txtEmail = new();
        private ComboBox cmbPosition = new();
        private NumericUpDown nudSalary = new();

        public EmployeeForm(Employee? employee = null)
        {
            this.Text = employee == null ? "➕ Добавление сотрудника" : "✏ Редактирование сотрудника";
            this.Size = new Size(480, 430);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Employee = employee ?? new Employee();

            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25),
                ColumnCount = 2,
                RowCount = 7
            };
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            cmbPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPosition.Items.AddRange(new[] { "Косметолог", "Старший косметолог", "Администратор", "Директор" });
            nudSalary.Minimum = 0;
            nudSalary.Maximum = 500000;
            nudSalary.ThousandsSeparator = true;

            AddLabelAndControl(mainPanel, "ФИО:", 0, txtFullName);
            AddLabelAndControl(mainPanel, "Должность:", 1, cmbPosition);
            AddLabelAndControl(mainPanel, "Специализация:", 2, txtSpecialization);
            AddLabelAndControl(mainPanel, "Телефон:", 3, txtPhone);
            AddLabelAndControl(mainPanel, "Email:", 4, txtEmail);
            AddLabelAndControl(mainPanel, "Зарплата (₽):", 5, nudSalary);

            var btnSave = new RoundedButton
            {
                Text = "💾 Сохранить",
                BackColor = Color.FromArgb(52, 168, 83),
                ForeColor = Color.White,
                Height = 40,
                Width = 130,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 20
            };
            btnSave.Click += (s, e) =>
            {
                if (Employee != null)
                {
                    Employee.FullName = txtFullName.Text;
                    Employee.Position = cmbPosition.SelectedItem?.ToString() ?? "Косметолог";
                    Employee.Specialization = txtSpecialization.Text;
                    Employee.Phone = txtPhone.Text;
                    Employee.Email = txtEmail.Text;
                    Employee.Salary = nudSalary.Value;
                    if (Employee.HireDate == DateTime.MinValue) Employee.HireDate = DateTime.Now;
                }
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnCancel = new RoundedButton
            {
                Text = "❌ Отмена",
                BackColor = Color.FromArgb(234, 67, 53),
                ForeColor = Color.White,
                Height = 40,
                Width = 130,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 20
            };
            btnCancel.Click += (s, e) => Close();

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 70, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(15) };
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnSave);

            this.Controls.Add(mainPanel);
            this.Controls.Add(buttonPanel);

            if (employee != null) LoadData();
        }

        private void AddLabelAndControl(TableLayoutPanel panel, string text, int row, Control control)
        {
            var label = new Label
            {
                Text = text,
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(72, 84, 106)
            };
            control.Dock = DockStyle.Fill;
            control.Font = new Font("Segoe UI", 10);
            control.BackColor = Color.FromArgb(248, 249, 250);
            panel.Controls.Add(label, 0, row);
            panel.Controls.Add(control, 1, row);
        }

        private void LoadData()
        {
            if (Employee != null)
            {
                txtFullName.Text = Employee.FullName;
                cmbPosition.SelectedItem = Employee.Position;
                txtSpecialization.Text = Employee.Specialization;
                txtPhone.Text = Employee.Phone;
                txtEmail.Text = Employee.Email;
                nudSalary.Value = Employee.Salary;
            }
        }
    }

    public class AppointmentForm : Form
    {
        public Appointment? Appointment { get; set; }
        private ComboBox cmbClient = new();
        private ComboBox cmbService = new();
        private ComboBox cmbEmployee = new();
        private DateTimePicker dtpDateTime = new();
        private TextBox txtNotes = new();

        public AppointmentForm(List<Client> clients, List<Service> services, List<Employee> employees, List<Appointment> existingAppointments)
        {
            this.Text = "📅 Новая запись";
            this.Size = new Size(520, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Appointment = new Appointment();

            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25),
                ColumnCount = 2,
                RowCount = 5
            };
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClient.DataSource = clients.ToList();
            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.DataSource = services.ToList();
            cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmployee.DataSource = employees.ToList();
            dtpDateTime.Format = DateTimePickerFormat.Custom;
            dtpDateTime.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpDateTime.ShowUpDown = true;
            txtNotes.Multiline = true;
            txtNotes.Height = 80;

            AddLabelAndControl(mainPanel, "Клиент:", 0, cmbClient);
            AddLabelAndControl(mainPanel, "Услуга:", 1, cmbService);
            AddLabelAndControl(mainPanel, "Сотрудник:", 2, cmbEmployee);
            AddLabelAndControl(mainPanel, "Дата и время:", 3, dtpDateTime);
            AddLabelAndControl(mainPanel, "Заметки:", 4, txtNotes);

            var btnSave = new RoundedButton
            {
                Text = "💾 Сохранить",
                BackColor = Color.FromArgb(52, 168, 83),
                ForeColor = Color.White,
                Height = 40,
                Width = 130,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 20
            };
            btnSave.Click += (s, e) =>
            {
                if (Appointment != null)
                {
                    Appointment.Client = (Client)cmbClient.SelectedItem;
                    Appointment.Service = (Service)cmbService.SelectedItem;
                    Appointment.Employee = (Employee)cmbEmployee.SelectedItem;
                    Appointment.DateTime = dtpDateTime.Value;
                    Appointment.Notes = txtNotes.Text;
                    Appointment.Status = AppointmentStatus.Scheduled;

                    if (Appointment.Employee != null)
                    {
                        var conflict = existingAppointments.Any(a => a.Employee != null &&
                                                                       a.Employee.Id == Appointment.Employee.Id &&
                                                                       a.DateTime == Appointment.DateTime &&
                                                                       a.Status != AppointmentStatus.Cancelled &&
                                                                       a.Status != AppointmentStatus.Completed);
                        if (conflict)
                        {
                            MessageBox.Show("⚠️ Сотрудник уже занят в это время!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnCancel = new RoundedButton
            {
                Text = "❌ Отмена",
                BackColor = Color.FromArgb(234, 67, 53),
                ForeColor = Color.White,
                Height = 40,
                Width = 130,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 20
            };
            btnCancel.Click += (s, e) => Close();

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 70, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(15) };
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnSave);

            this.Controls.Add(mainPanel);
            this.Controls.Add(buttonPanel);
        }

        private void AddLabelAndControl(TableLayoutPanel panel, string text, int row, Control control)
        {
            var label = new Label
            {
                Text = text,
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(72, 84, 106)
            };
            control.Dock = DockStyle.Fill;
            control.Font = new Font("Segoe UI", 10);
            control.BackColor = Color.FromArgb(248, 249, 250);
            panel.Controls.Add(label, 0, row);
            panel.Controls.Add(control, 1, row);
        }
    }

    // ============================================================
    // ТОЧКА ВХОДА
    // ============================================================

    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
            }

            Application.Run(new MainForm());
        }
    }
}