using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.GurinchukAV.Sprint7.Lib;

namespace Tyuiu.GurinchukAV.Sprint7.WinForms
{
    public class MainForm : Form
    {
        private readonly DataService _service = new DataService();
        private readonly List<Product> _products = new List<Product>();
        private readonly string _dataFile = "inventory.csv";

        private DataGridView dgv;
        private TextBox txtCode, txtName, txtQty, txtPrice, txtSup, txtSearch, txtFilter;
        private Label lblTotal;
        private Button btnAdd, btnSearch, btnSort, btnFilter, btnLoad, btnSave, btnClear, btnAbout, btnChart, btnDelete;

        public MainForm()
        {
            InitializeComponents();
            LoadData();
            RefreshGrid();
            UpdateTotal();
        }

        private void InitializeComponents()
        {
            this.Text = "Учёт товаров | Вариант 5";
            this.Size = new Size(1050, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            // Таблица
            dgv = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 320,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "Код" },
                new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Наименование" },
                new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Кол-во" },
                new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Цена" },
                new DataGridViewTextBoxColumn { Name = "Supplier", HeaderText = "Поставщик" }
            );

            // Панель ввода
            var panelInput = new Panel { Height = 200, Dock = DockStyle.Top, Padding = new Padding(10) };
            int y = 10;
            AddLabelAndTextBox(panelInput, "Код товара:", out txtCode, y);
            AddLabelAndTextBox(panelInput, "Наименование:", out txtName, y += 32);
            AddLabelAndTextBox(panelInput, "Количество:", out txtQty, y += 32);
            AddLabelAndTextBox(panelInput, "Цена (руб):", out txtPrice, y += 32);
            AddLabelAndTextBox(panelInput, "Поставщик:", out txtSup, y += 32);

            btnAdd = new Button { Text = "Добавить / Обновить", Location = new Point(110, y += 32), Width = 160 };
            btnAdd.Click += (s, e) => AddOrUpdate();
            panelInput.Controls.Add(btnAdd);

            // Панель поиска/фильтра
            var panelSearch = new Panel { Height = 90, Dock = DockStyle.Top, Padding = new Padding(10) };
            AddLabelAndTextBox(panelSearch, "Поиск по коду:", out txtSearch, 10);
            btnSearch = new Button { Text = "Найти", Location = new Point(410, 7), Width = 80 };
            btnSearch.Click += (s, e) => Search();
            btnDelete = new Button { Text = "Удалить", Location = new Point(520, 7), Width = 80 };
            btnDelete.Click += (s, e) => DeleteByCode();

            AddLabelAndTextBox(panelSearch, "ПоПоставщику:", out txtFilter, 45);
            btnFilter = new Button { Text = "Применить", Location = new Point(410, 42), Width = 100 };
            btnFilter.Click += (s, e) => ApplyFilter();

            btnClear = new Button { Text = "Сбросить", Location = new Point(520, 42), Width = 80 };
            btnClear.Click += (s, e) => ClearFilter();

            panelSearch.Controls.AddRange(new Control[] { btnSearch, btnDelete, btnFilter, btnClear });

            // Кнопки действий
            var panelButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10, 5, 10, 5)
            };
            btnSort = new Button { Text = "Сортировать по наименованию", Width = 210 };
            btnSave = new Button { Text = "Сохранить в файл", Width = 160 };
            btnLoad = new Button { Text = "Загрузить из файла", Width = 160 };
            btnAbout = new Button { Text = "О программе", Width = 120 };
            btnChart = new Button { Text = "Диаграмма", Width = 120 };

            btnSort.Click += (s, e) => Sort();
            btnSave.Click += (s, e) => Save();
            btnLoad.Click += (s, e) => LoadDataFromFile();
            btnAbout.Click += (s, e) => ShowAbout();
            btnChart.Click += (s, e) => ShowChart();

            panelButtons.Controls.AddRange(new Control[] { btnSort, btnSave, btnLoad, btnAbout, btnChart });

            // Итог
            lblTotal = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 35,
                Padding = new Padding(15, 5, 0, 0),
                BackColor = Color.LightGreen,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            // Порядок: сначала dgv (будет под всеми), потом кнопки, потом панели сверху
            this.Controls.Add(lblTotal); // Bottom — без изменений
            this.Controls.Add(dgv);      // будет под всеми Top-панелями
            this.Controls.Add(panelButtons);
            this.Controls.Add(panelSearch);
            this.Controls.Add(panelInput);
        }

        private void AddLabelAndTextBox(Panel p, string text, out TextBox tb, int y)
        {
            var lbl = new Label { Text = text, Location = new Point(10, y), Width = 100, TextAlign = ContentAlignment.MiddleRight };
            tb = new TextBox { Location = new Point(120, y - 2), Width = 280 };
            p.Controls.Add(lbl);
            p.Controls.Add(tb);
        }

        private void AddOrUpdate()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtSup.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Количество должно быть целым положительным числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Replace('.', ','), out decimal price) || price <= 0)
            {
                MessageBox.Show("Цена должна быть положительным числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var p = new Product
            {
                Code = txtCode.Text.Trim(),
                Name = txtName.Text.Trim(),
                Quantity = qty,
                Price = price,
                Supplier = txtSup.Text.Trim()
            };

            _service.UpsertProduct(_products, p);
            RefreshGrid();
            UpdateTotal();
            ClearInputs();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1104, 501);
            this.Name = "MainForm";
            this.ResumeLayout(false);

        }

        private void Search()
        {
            var code = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(code)) return;

            var p = _service.FindByCode(_products, code);
            if (p != null)
            {
                LoadToInputs(p);
                txtCode.Focus(); // фокус на поле кода
                                 // Уберите MessageBox, если мешает, или оставьте
                MessageBox.Show($"Найден: {p.Name}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Товар не найден.", "Не найдено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public bool RemoveByCode(List<Product> products, string code)
        {
            var product = _service.FindByCode(products, code);
            if (product != null)
            {
                return products.Remove(product);
            }
            return false;
        }

        private void DeleteByCode()
        {
            var code = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Введите код товара для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Подтверждение
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить товар с кодом '{code}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                bool removed = RemoveByCode(_products, code);
                if (removed)
                {
                    // Обновляем всё
                    RefreshGrid();
                    UpdateTotal();
                    ClearInputs();
                    txtSearch.Clear(); // очищаем поле поиска
                    MessageBox.Show("Товар удалён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Товар с таким кодом не найден.", "Не найдено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ApplyFilter()
        {
            var filtered = _service.FilterBySupplier(_products, txtFilter.Text);
            RefreshGrid(filtered);
        }

        private void ClearFilter()
        {
            txtFilter.Clear();
            RefreshGrid();
        }

        private void Sort()
        {
            var sorted = _service.SortByName(_products);
            _products.Clear();
            _products.AddRange(sorted);
            RefreshGrid();
        }

        private void Save()
        {
            _service.SaveToCsv(_products, _dataFile);
            MessageBox.Show($"Сохранено в: {Path.GetFullPath(_dataFile)}", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadDataFromFile()
        {
            _products.Clear();
            _products.AddRange(_service.LoadFromCsv(_dataFile));
            RefreshGrid();
            UpdateTotal();
            MessageBox.Show("Данные загружены.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowAbout()
        {
            new AboutForm().ShowDialog();
        }

        private void ShowChart()
        {
            new ChartForm(_products).Show();
        }

        private void RefreshGrid(List<Product> list = null)
        {
            dgv.Rows.Clear();
            var data = list ?? _products;
            foreach (var p in data)
            {
                dgv.Rows.Add(p.Code, p.Name, p.Quantity, p.Price.ToString("F2"), p.Supplier);
            }
        }

        private void UpdateTotal()
        {
            lblTotal.Text = $"Общая стоимость: {_service.CalculateTotalValue(_products):C}";
        }

        private void ClearInputs()
        {
            txtCode.Clear();
            txtName.Clear();
            txtQty.Clear();
            txtPrice.Clear();
            txtSup.Clear();
            txtCode.Focus();
        }

        private void LoadToInputs(Product p)
        {
            txtCode.Text = p.Code;
            txtName.Text = p.Name;
            txtQty.Text = p.Quantity.ToString();
            txtPrice.Text = p.Price.ToString();
            txtSup.Text = p.Supplier;
        }

        private void LoadData()
        {
            if (File.Exists(_dataFile))
            {
                _products.AddRange(_service.LoadFromCsv(_dataFile));
            }
        }
    }
}
