using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace VendingDesktop
{
    public partial class AddMachineForm : Form
    {
        public VendingMachine NewMachine { get; private set; }

        // Элементы управления
        private Label lblTitle;
        private TextBox txtName;
        private ComboBox cmbManufacturer;
        private ComboBox cmbModel;

        private ComboBox cmbWorkMode;
        private TextBox txtEmpty1;
        private TextBox txtEmpty2;

        private TextBox txtAddress;
        private TextBox txtPlace;
        private TextBox txtCoordinates;

        private TextBox txtSerialNumber;
        private TextBox txtWorkTime;
        private TextBox txtRFIDService;

        private TextBox txtKitOnline;
        private TextBox txtRFIDCash;
        private TextBox txtRFIDLoad;

        private ComboBox cmbPriority;
        private Label lblPaymentSystems;
        private CheckBox chkCash;
        private CheckBox chkCashless;
        private CheckBox chkQR;

        private TextBox txtModem;
        private TextBox txtNotes;

        private Button btnCreate;
        private Button btnCancel;

        public AddMachineForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Заголовок синий, крупный
            lblTitle = new Label
            {
                Text = "Создание торгового автомата",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 152, 219),
                Location = new Point(20, 15),
                Size = new Size(350, 35)
            };
            Controls.Add(lblTitle);

            int fieldWidth = 220;
            int labelWidth = 160;
            int spacingX = 240;
            int startX = 20;
            int startY = 65;
            int rowHeight = 55;

            // ========== РЯД 1 ==========
            int y = startY;

            // Название ТА *
            var lblName = new Label { Text = "Название ТА *", Location = new Point(startX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            var lblNameStar = new Label { Text = "*", Location = new Point(startX + labelWidth - 10, y), Size = new Size(10, 25), ForeColor = Color.Red };
            txtName = new TextBox { Location = new Point(startX, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblName);
            Controls.Add(lblNameStar);
            Controls.Add(txtName);

            // Производитель ТА *
            var lblManufacturer = new Label { Text = "Производитель ТА *", Location = new Point(startX + spacingX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            var lblManufacturerStar = new Label { Text = "*", Location = new Point(startX + spacingX + labelWidth - 10, y), Size = new Size(10, 25), ForeColor = Color.Red };
            cmbManufacturer = new ComboBox { Location = new Point(startX + spacingX, y + 25), Size = new Size(fieldWidth, 25), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White };
            Controls.Add(lblManufacturer);
            Controls.Add(lblManufacturerStar);
            Controls.Add(cmbManufacturer);

            // Модель ТА *
            var lblModel = new Label { Text = "Модель ТА *", Location = new Point(startX + spacingX * 2, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            var lblModelStar = new Label { Text = "*", Location = new Point(startX + spacingX * 2 + labelWidth - 10, y), Size = new Size(10, 25), ForeColor = Color.Red };
            cmbModel = new ComboBox { Location = new Point(startX + spacingX * 2, y + 25), Size = new Size(fieldWidth, 25), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White };
            Controls.Add(lblModel);
            Controls.Add(lblModelStar);
            Controls.Add(cmbModel);

            // ========== РЯД 2 ==========
            y += rowHeight;

            // Режим работы *
            var lblWorkMode = new Label { Text = "Режим работы *", Location = new Point(startX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            var lblWorkModeStar = new Label { Text = "*", Location = new Point(startX + labelWidth - 10, y), Size = new Size(10, 25), ForeColor = Color.Red };
            cmbWorkMode = new ComboBox { Location = new Point(startX, y + 25), Size = new Size(fieldWidth, 25), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White };
            Controls.Add(lblWorkMode);
            Controls.Add(lblWorkModeStar);
            Controls.Add(cmbWorkMode);

            // Производитель ТА (Slave)
            var lblSlaveManufacturer = new Label { Text = "Производитель ТА (Slave)", Location = new Point(startX + spacingX, y), Size = new Size(labelWidth + 20, 25), ForeColor = Color.Black };
            txtEmpty1 = new TextBox { Location = new Point(startX + spacingX, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblSlaveManufacturer);
            Controls.Add(txtEmpty1);

            // Модель ТА (Slave)
            var lblSlaveModel = new Label { Text = "Модель ТА (Slave)", Location = new Point(startX + spacingX * 2, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            txtEmpty2 = new TextBox { Location = new Point(startX + spacingX * 2, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblSlaveModel);
            Controls.Add(txtEmpty2);

            // ========== РЯД 3 ==========
            y += rowHeight;

            // Адрес *
            var lblAddress = new Label { Text = "Адрес *", Location = new Point(startX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            var lblAddressStar = new Label { Text = "*", Location = new Point(startX + labelWidth - 10, y), Size = new Size(10, 25), ForeColor = Color.Red };
            txtAddress = new TextBox { Location = new Point(startX, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblAddress);
            Controls.Add(lblAddressStar);
            Controls.Add(txtAddress);

            // Место *
            var lblPlace = new Label { Text = "Место *", Location = new Point(startX + spacingX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            var lblPlaceStar = new Label { Text = "*", Location = new Point(startX + spacingX + labelWidth - 10, y), Size = new Size(10, 25), ForeColor = Color.Red };
            txtPlace = new TextBox { Location = new Point(startX + spacingX, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblPlace);
            Controls.Add(lblPlaceStar);
            Controls.Add(txtPlace);

            // Координаты
            var lblCoordinates = new Label { Text = "Координаты", Location = new Point(startX + spacingX * 2, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            txtCoordinates = new TextBox { Location = new Point(startX + spacingX * 2, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblCoordinates);
            Controls.Add(txtCoordinates);

            // ========== РЯД 4 ==========
            y += rowHeight;

            // Номер автомата *
            var lblSerialNumber = new Label { Text = "Номер автомата *", Location = new Point(startX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            var lblSerialNumberStar = new Label { Text = "*", Location = new Point(startX + labelWidth - 10, y), Size = new Size(10, 25), ForeColor = Color.Red };
            txtSerialNumber = new TextBox { Location = new Point(startX, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblSerialNumber);
            Controls.Add(lblSerialNumberStar);
            Controls.Add(txtSerialNumber);

            // Время работы
            var lblWorkTime = new Label { Text = "Время работы", Location = new Point(startX + spacingX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            txtWorkTime = new TextBox { Location = new Point(startX + spacingX, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblWorkTime);
            Controls.Add(txtWorkTime);

            // RFID карты обслуживания
            var lblRFIDService = new Label { Text = "RFID карты обслуживания", Location = new Point(startX + spacingX * 2, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            txtRFIDService = new TextBox { Location = new Point(startX + spacingX * 2, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblRFIDService);
            Controls.Add(txtRFIDService);

            // ========== РЯД 5 ==========
            y += rowHeight;

            // ID кассы Kit Online
            var lblKitOnline = new Label { Text = "ID кассы Kit Online", Location = new Point(startX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            txtKitOnline = new TextBox { Location = new Point(startX, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblKitOnline);
            Controls.Add(txtKitOnline);

            // RFID карты инкассации
            var lblRFIDCash = new Label { Text = "RFID карты инкассации", Location = new Point(startX + spacingX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            txtRFIDCash = new TextBox { Location = new Point(startX + spacingX, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblRFIDCash);
            Controls.Add(txtRFIDCash);

            // RFID карты загрузки
            var lblRFIDLoad = new Label { Text = "RFID карты загрузки", Location = new Point(startX + spacingX * 2, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            txtRFIDLoad = new TextBox { Location = new Point(startX + spacingX * 2, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblRFIDLoad);
            Controls.Add(txtRFIDLoad);

            // ========== РЯД 6 ==========
            y += rowHeight;

            // Приоритет обслуживания *
            var lblPriority = new Label { Text = "Приоритет обслуживания *", Location = new Point(startX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            var lblPriorityStar = new Label { Text = "*", Location = new Point(startX + labelWidth - 10, y), Size = new Size(10, 25), ForeColor = Color.Red };
            cmbPriority = new ComboBox { Location = new Point(startX, y + 25), Size = new Size(fieldWidth, 25), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.White };
            Controls.Add(lblPriority);
            Controls.Add(lblPriorityStar);
            Controls.Add(cmbPriority);

            // Платёжные системы: (надпись)
            lblPaymentSystems = new Label { Text = "Платёжные системы: *", Location = new Point(startX + spacingX, y), Size = new Size(120, 25), ForeColor = Color.Black };
            Controls.Add(lblPaymentSystems);

            // Чекбоксы - на одном уровне с полем ввода "Приоритет обслуживания"
            // Поле ввода начинается с +25 по Y, поэтому чекбоксы тоже сдвигаем
            int checkBoxY = y + 25; // чтобы были на одном уровне с полем ввода

            chkCash = new CheckBox { Text = "Купюропр.", Location = new Point(startX + spacingX + 120, checkBoxY), Size = new Size(100, 25) };
            chkCashless = new CheckBox { Text = "Модуль б/н опл.", Location = new Point(startX + spacingX + 220, checkBoxY), Size = new Size(120, 25) };
            chkQR = new CheckBox { Text = "QR-платежи", Location = new Point(startX + spacingX + 340, checkBoxY), Size = new Size(100, 25) };
            Controls.Add(chkCash);
            Controls.Add(chkCashless);
            Controls.Add(chkQR);

            // ========== РЯД 7 ==========
            y += rowHeight;

            // Модем
            var lblModem = new Label { Text = "Модем *", Location = new Point(startX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            txtModem = new TextBox { Location = new Point(startX, y + 25), Size = new Size(fieldWidth, 25) };
            Controls.Add(lblModem);
            Controls.Add(txtModem);

            // ========== РЯД 8 ==========
            y += rowHeight;

            // Примечания
            var lblNotes = new Label { Text = "Примечания", Location = new Point(startX, y), Size = new Size(labelWidth, 25), ForeColor = Color.Black };
            txtNotes = new TextBox { Location = new Point(startX, y + 25), Size = new Size(600, 60), Multiline = true, ScrollBars = ScrollBars.Vertical };
            Controls.Add(lblNotes);
            Controls.Add(txtNotes);

            // ========== КНОПКИ ==========
            int buttonY = y + 90;

            btnCreate = new Button
            {
                Text = "Создать",
                Location = new Point(startX, buttonY),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCreate.Click += BtnCreate_Click;
            Controls.Add(btnCreate);

            btnCancel = new Button
            {
                Text = "Отменить",
                Location = new Point(startX + 140, buttonY),
                Size = new Size(120, 40),
                BackColor = Color.White,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);

            // Заполняем ComboBox-ы
            InitializeComboBoxes();
        }

        private void InitializeComboBoxes()
        {
            cmbManufacturer.Items.AddRange(new[] { "ООО ВендТех", "АО КофеМаш", "ЗАО СнекВенд", "ООО АкваВенд" });
            cmbModel.Items.AddRange(new[] { "VendCore X-200", "CoffeeMaster Pro", "SnackVend S-300", "AquaVend 2025" });
            cmbWorkMode.Items.AddRange(new[] { "Стандартный", "Круглосуточный", "Офисный" });
            cmbPriority.Items.AddRange(new[] { "Высокий", "Средний", "Низкий" });

            if (cmbManufacturer.Items.Count > 0) cmbManufacturer.SelectedIndex = 0;
            if (cmbModel.Items.Count > 0) cmbModel.SelectedIndex = 0;
            if (cmbWorkMode.Items.Count > 0) cmbWorkMode.SelectedIndex = 0;
            if (cmbPriority.Items.Count > 0) cmbPriority.SelectedIndex = 1;
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            // Проверка обязательных полей (со звёздочкой)
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("Заполните 'Название ТА'", "Ошибка"); return; }
            if (cmbManufacturer.SelectedItem == null)
            { MessageBox.Show("Выберите 'Производитель ТА'", "Ошибка"); return; }
            if (cmbModel.SelectedItem == null)
            { MessageBox.Show("Выберите 'Модель ТА'", "Ошибка"); return; }
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            { MessageBox.Show("Заполните 'Адрес'", "Ошибка"); return; }
            if (string.IsNullOrWhiteSpace(txtPlace.Text))
            { MessageBox.Show("Заполните 'Место'", "Ошибка"); return; }
            if (string.IsNullOrWhiteSpace(txtSerialNumber.Text))
            { MessageBox.Show("Заполните 'Номер автомата'", "Ошибка"); return; }

            var paymentSystems = new List<string>();
            if (chkCash.Checked) paymentSystems.Add("Купюропр.");
            if (chkCashless.Checked) paymentSystems.Add("Модуль б/н опл.");
            if (chkQR.Checked) paymentSystems.Add("QR-платежи");

            NewMachine = new VendingMachine
            {
                Name = txtName.Text,
                Company = cmbManufacturer.SelectedItem.ToString(),
                Model = cmbModel.SelectedItem.ToString(),
                WorkMode = cmbWorkMode.SelectedItem?.ToString(),
                Location = $"{txtAddress.Text}, {txtPlace.Text}",
                Coordinates = txtCoordinates.Text,
                SerialNumber = txtSerialNumber.Text,
                WorkTime = txtWorkTime.Text,
                Modem = txtModem.Text,
                Notes = txtNotes.Text,
                PaymentSystems = string.Join(", ", paymentSystems),
                Priority = cmbPriority.SelectedItem?.ToString(),
                Status = "Работает",
                FullIncome = 0,
                StartDate = DateTime.Now.ToString("dd.MM.yyyy")
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}