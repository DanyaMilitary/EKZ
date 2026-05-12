using System;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;

namespace VendingDesktop
{
    public partial class MainForm : Form
    {
        private readonly HttpClient _http;
        private readonly LoginResult _user;

        // User Control страницы
        private HomePageControl _homePage;
        private MonitorPageControl _monitorPage;
        private AdminPageControl _adminPage;
        private UserControl _currentPage;

        public MainForm(LoginResult user)
        {
            InitializeComponent();

            _http = new HttpClient();
            _http.BaseAddress = new Uri("https://localhost:7115/");
            _user = user;

            //SetupHeader();
            SetupUserMenu();
            CreatePages();

            // Загружаем главную страницу по умолчанию
            ShowHomePage();
        }

        private void CreatePages()
        {
            // Создаём страницы один раз
            _homePage = new HomePageControl(_http);
            _monitorPage = new MonitorPageControl(_http);
            _adminPage = new AdminPageControl(_http);

            // Устанавливаем Dock
            _homePage.Dock = DockStyle.Fill;
            _monitorPage.Dock = DockStyle.Fill;
            _adminPage.Dock = DockStyle.Fill;
        }

        /*
        private void SetupHeader()
        {
            // Заполняем данные пользователя
            if (lblUserName != null)
                lblUserName.Text = _user?.fullName ?? "Пользователь";
            if (lblUserRole != null)
                lblUserRole.Text = _user?.role ?? "Роль";
            if (pbUserPhoto != null)
            {
                pbUserPhoto.Image = SystemIcons.User.ToBitmap();
                pbUserPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        */

        private void SetupUserMenu()
        {
            // Создаём контекстное меню
            ContextMenuStrip userMenu = new ContextMenuStrip();

            // Пункты меню
            ToolStripMenuItem profileItem = new ToolStripMenuItem("Мой профиль");
            ToolStripMenuItem sessionsItem = new ToolStripMenuItem("Мои сессии");
            ToolStripMenuItem logoutItem = new ToolStripMenuItem("Выход");

            // Обработчики
            profileItem.Click += (s, e) => {
                MessageBox.Show("Профиль пользователя в разработке", "Мой профиль");
            };

            sessionsItem.Click += (s, e) => {
                MessageBox.Show("Активные сессии будут здесь", "Мои сессии");
            };

            logoutItem.Click += (s, e) => {
                this.Close();
                //var loginForm = new LoginForm();
                //loginForm.Show();
            };

            userMenu.Items.Add(profileItem);
            userMenu.Items.Add(sessionsItem);
            userMenu.Items.Add(new ToolStripSeparator());
            userMenu.Items.Add(logoutItem);

            /*
            // Привязываем меню к элементам
            if (pbUserPhoto != null)
            {
                pbUserPhoto.ContextMenuStrip = userMenu;
                pbUserPhoto.Click += (s, e) => userMenu.Show(pbUserPhoto, new Point(0, pbUserPhoto.Height));
            }
            if (lblUserName != null)
            {
                lblUserName.ContextMenuStrip = userMenu;
                lblUserName.Click += (s, e) => userMenu.Show(lblUserName, new Point(0, lblUserName.Height));
            }
            */
        }

        private void ShowPage(UserControl newPage)
        {
            if (_currentPage == newPage) return;

            if (_currentPage != null)
            {
                pnlContent.Controls.Remove(_currentPage);
            }

            _currentPage = newPage;
            pnlContent.Controls.Add(newPage);
        }

        private void ShowHomePage()
        {
            ShowPage(_homePage);
        }

        private void ShowMonitorPage()
        {
            ShowPage(_monitorPage);
        }

        private void ShowAdminPage()
        {
            ShowPage(_adminPage);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowHomePage();
        }

        private void btnMonitor_Click(object sender, EventArgs e)
        {
            ShowAdminPage();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            ShowMonitorPage();
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
        private void pnlHeader_Paint(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void pnlContent_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox3_Click(object sender, EventArgs e) { }
    }
}