using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace VendingDesktop
{
    public partial class MonitorPageControl : UserControl
    {
        private readonly HttpClient _http;
        private List<VendingMachine> _allMachines;
        private List<VendingMachine> _filteredMachines;
        private int _currentPage = 1;
        private int _pageSize = 10;

        // Элементы управления
        private DataGridView dgvMachines;
        private ComboBox cmbPageSize;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnExport;
        private Label lblTitle;
        private Label lblTotalCount;
        private Panel pnlPagination;

        public MonitorPageControl(HttpClient http)
        {
            _http = http;
            //InitializeComponent();
            SetupControls();
            LoadMachines();
        }

        private void SetupControls()
        {
            // Заголовок
            lblTitle = new Label
            {
                Text = "Торговые автоматы",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 15),
                Size = new Size(300, 35)
            };
            this.Controls.Add(lblTitle);

            // Всего найдено
            lblTotalCount = new Label
            {
                Text = "Всего найдено 0 шт.",
                Location = new Point(20, 55),
                Size = new Size(200, 25)
            };
            this.Controls.Add(lblTotalCount);

            // Показать записей
            var lblPageSize = new Label
            {
                Text = "Показать:",
                Location = new Point(20, 90),
                Size = new Size(60, 25)
            };
            this.Controls.Add(lblPageSize);

            cmbPageSize = new ComboBox
            {
                Location = new Point(85, 88),
                Size = new Size(60, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPageSize.Items.AddRange(new[] { "10", "25", "50", "100" });
            cmbPageSize.SelectedItem = "10";
            cmbPageSize.SelectedIndexChanged += (s, e) =>
            {
                _pageSize = int.Parse(cmbPageSize.SelectedItem.ToString());
                _currentPage = 1;
                DisplayCurrentPage();
                UpdatePaginationButtons();
            };
            this.Controls.Add(cmbPageSize);

            var lblRecords = new Label
            {
                Text = "записей",
                Location = new Point(150, 90),
                Size = new Size(50, 25)
            };
            this.Controls.Add(lblRecords);

            // Фильтр
            txtSearch = new TextBox
            {
                Location = new Point(250, 88),
                Size = new Size(200, 25),
                Text = "Фильтр по названию"
            };
            txtSearch.TextChanged += (s, e) =>
            {
                ApplyFilter();
            };
            this.Controls.Add(txtSearch);

            // Кнопка Добавить
            btnAdd = new Button
            {
                Text = "+ Добавить",
                Location = new Point(470, 86),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAdd.Click += async (s, e) =>
            {
                using (var addForm = new AddMachineForm())
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        var response = await _http.PostAsJsonAsync("api/Machines", addForm.NewMachine);
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Аппарат добавлен!", "Успех");
                            LoadMachines();
                        }
                        else
                        {
                            var error = await response.Content.ReadAsStringAsync();
                            MessageBox.Show($"Ошибка: {error}", "Ошибка");
                        }
                    }
                }
            };
            this.Controls.Add(btnAdd);

            // Кнопка Экспорт
            btnExport = new Button
            {
                Text = "↓ Экспорт",
                Location = new Point(580, 86),
                Size = new Size(100, 30)
            };
            btnExport.Click += (s, e) => MessageBox.Show("Экспорт данных", "Экспорт");
            this.Controls.Add(btnExport);

            // DataGridView
            dgvMachines = new DataGridView
            {
                Location = new Point(20, 130),
                Size = new Size(850, 400),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                AutoGenerateColumns = false
            };

            // Добавляем колонки
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MachineID",
                HeaderText = "ID",
                DataPropertyName = "MachineID",
                Width = 50
            });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "Название автомата",
                DataPropertyName = "Name",
                Width = 150
            });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Model",
                HeaderText = "Модель",
                DataPropertyName = "Model",
                Width = 120
            });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Company",
                HeaderText = "Компания",
                DataPropertyName = "Company",
                Width = 120
            });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Modem",
                HeaderText = "Модем",
                DataPropertyName = "Modem",
                Width = 80
            });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Location",
                HeaderText = "Адрес/Место",
                DataPropertyName = "Location",
                Width = 180
            });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StartDate",
                HeaderText = "В работе с",
                DataPropertyName = "StartDate",
                Width = 100
            });
            dgvMachines.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "Actions",
                HeaderText = "Действия",
                Text = "✏️ 🗑️ 🔓",
                UseColumnTextForButtonValue = true,
                Width = 100
            });

            // Выделение нечетных строк
            dgvMachines.RowPrePaint += (s, e) =>
            {
                if (e.RowIndex % 2 == 0)
                    dgvMachines.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                else
                    dgvMachines.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            };

            dgvMachines.CellClick += DgvMachines_CellClick;
            this.Controls.Add(dgvMachines);

            // Панель пагинации
            pnlPagination = new Panel
            {
                Location = new Point(20, 540),
                Size = new Size(300, 35)
            };
            this.Controls.Add(pnlPagination);
        }

        private void ApplyFilter()
        {
            var searchText = txtSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
                _filteredMachines = _allMachines;
            else
                _filteredMachines = _allMachines
                    .Where(m => (m.Name?.ToLower().Contains(searchText) ?? false))
                    .ToList();

            _currentPage = 1;
            UpdateTotalCount();
            DisplayCurrentPage();
            UpdatePaginationButtons();
        }

        private async void LoadMachines()
        {
            try
            {
                var machines = await _http.GetFromJsonAsync<List<VendingMachine>>("api/Machines");
                _allMachines = machines ?? new List<VendingMachine>();
                _filteredMachines = _allMachines;
                UpdateTotalCount();
                DisplayCurrentPage();
                UpdatePaginationButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка");
            }
        }

        private void UpdateTotalCount()
        {
            lblTotalCount.Text = $"Всего найдено {_filteredMachines.Count} шт.";
        }

        private void DisplayCurrentPage()
        {
            if (_filteredMachines == null) return;
            var pagedData = _filteredMachines
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();
            dgvMachines.DataSource = null;
            dgvMachines.DataSource = pagedData;
        }

        private void UpdatePaginationButtons()
        {
            pnlPagination.Controls.Clear();
            int totalPages = (int)Math.Ceiling((double)_filteredMachines.Count / _pageSize);
            if (totalPages <= 1) return;

            var btnFirst = new Button { Text = "«", Width = 40, Height = 30 };
            btnFirst.Click += (s, e) => { _currentPage = 1; DisplayCurrentPage(); UpdatePaginationButtons(); };
            btnFirst.Enabled = _currentPage > 1;
            pnlPagination.Controls.Add(btnFirst);

            var btnPrev = new Button { Text = "‹", Width = 40, Height = 30 };
            btnPrev.Click += (s, e) => { _currentPage--; DisplayCurrentPage(); UpdatePaginationButtons(); };
            btnPrev.Enabled = _currentPage > 1;
            pnlPagination.Controls.Add(btnPrev);

            var lblPage = new Label { Text = $"{_currentPage} / {totalPages}", Width = 60, Height = 30, TextAlign = ContentAlignment.MiddleCenter };
            pnlPagination.Controls.Add(lblPage);

            var btnNext = new Button { Text = "›", Width = 40, Height = 30 };
            btnNext.Click += (s, e) => { _currentPage++; DisplayCurrentPage(); UpdatePaginationButtons(); };
            btnNext.Enabled = _currentPage < totalPages;
            pnlPagination.Controls.Add(btnNext);

            var btnLast = new Button { Text = "»", Width = 40, Height = 30 };
            btnLast.Click += (s, e) => { _currentPage = totalPages; DisplayCurrentPage(); UpdatePaginationButtons(); };
            btnLast.Enabled = _currentPage < totalPages;
            pnlPagination.Controls.Add(btnLast);
        }

        private async void DgvMachines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var machine = _filteredMachines[e.RowIndex];

            if (e.ColumnIndex == dgvMachines.Columns["Actions"].Index)
            {
                var result = MessageBox.Show($"Удалить аппарат '{machine.Name}'?", "Подтверждение", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    await _http.DeleteAsync($"api/Machines/{machine.MachineID}");
                    LoadMachines();
                }
            }
        }
    }
}