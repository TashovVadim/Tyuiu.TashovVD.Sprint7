using Project.V13.Lib;
using System.Drawing.Drawing2D;

namespace Project.V13
{
    public partial class FormMain_VD : Form
    {
        private readonly BindingSource bindingSourceCountries_VD = new();
        private readonly DataGridView dataGridViewCountries_VD = new();
        private readonly Panel panelChart_VD = new();
        private readonly ToolTip toolTipControls_VD = new();
        private readonly List<Country_VD> countries_VD = new();
        private readonly CountryService_VD countryService_VD = new();
        private readonly CsvRepository_VD csvRepository_VD = new();
        private readonly StatisticsService_VD statisticsService_VD = new();
        private string currentFilePath_VD = Path.Combine(AppContext.BaseDirectory, "countries.csv");

        public FormMain_VD()
        {
            Text = "Географический справочник стран мира";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(850, 600);
            Size = new Size(1100, 720);

            BuildMenu();
            BuildInterface();
            RefreshTable();
        }

        private void BuildMenu()
        {
            var menuStrip_VD = new MenuStrip();
            var menuFile_VD = new ToolStripMenuItem("Файл");
            var menuExit_VD = new ToolStripMenuItem("Выход", null, (_, _) => Close());

            var menuHelp_VD = new ToolStripMenuItem("Справка");
            menuHelp_VD.DropDownItems.Add(new ToolStripMenuItem("Руководство", null, (_, _) => ShowGuide()));
            menuHelp_VD.DropDownItems.Add(new ToolStripMenuItem("О программе", null, (_, _) => ShowAbout()));
            menuStrip_VD.Items.AddRange(new ToolStripItem[] { menuFile_VD, menuHelp_VD });
            MainMenuStrip = menuStrip_VD;
            Controls.Add(menuStrip_VD);
        }

        private void BuildInterface()
        {
            var rootLayout_VD = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(8)
            };
            rootLayout_VD.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            rootLayout_VD.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
            rootLayout_VD.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
            Controls.Add(rootLayout_VD);
            rootLayout_VD.BringToFront();

            var toolPanel_VD = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight
            };
            AddToolButton(toolPanel_VD, "Добавить", "Добавить новую страну", (_, _) => AddCountry());
            AddToolButton(toolPanel_VD, "Изменить", "Изменить выбранную страну", (_, _) => EditCountry());
            AddToolButton(toolPanel_VD, "Удалить", "Удалить выбранную страну", (_, _) => DeleteCountry());
            AddToolButton(toolPanel_VD, "О программе", "Сведения о приложении", (_, _) => ShowAbout());
            rootLayout_VD.Controls.Add(toolPanel_VD, 0, 0);

            dataGridViewCountries_VD.Dock = DockStyle.Fill;
            dataGridViewCountries_VD.AutoGenerateColumns = false;
            dataGridViewCountries_VD.AllowUserToAddRows = false;
            dataGridViewCountries_VD.AllowUserToDeleteRows = false;
            dataGridViewCountries_VD.ReadOnly = true;
            dataGridViewCountries_VD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCountries_VD.MultiSelect = false;
            dataGridViewCountries_VD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCountries_VD.RowHeadersVisible = false;
            AddColumn("Name", "Страна");
            AddColumn("Capital", "Столица");
            AddColumn("Area", "Площадь, км²", "N0");
            AddColumn("Population", "Население", "N0");
            AddColumn("IsDeveloped", "Развитая", null, true);
            AddColumn("MainNationality", "Национальность");
            AddColumn("Note", "Примечание");
            dataGridViewCountries_VD.DataSource = bindingSourceCountries_VD;
            rootLayout_VD.Controls.Add(dataGridViewCountries_VD, 0, 1);

            panelChart_VD.Dock = DockStyle.Fill;
            panelChart_VD.BackColor = Color.White;
            panelChart_VD.BorderStyle = BorderStyle.FixedSingle;
            panelChart_VD.Paint += DrawPopulationChart;
            rootLayout_VD.Controls.Add(panelChart_VD, 0, 2);
            toolTipControls_VD.SetToolTip(dataGridViewCountries_VD, "Список стран. Выберите строку для изменения или удаления.");
        }

        private void AddColumn(string property, string header, string? format = null, bool isBoolean = false)
        {
            DataGridViewColumn column = isBoolean
                ? new DataGridViewCheckBoxColumn()
                : new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            if (format != null) column.DefaultCellStyle.Format = format;
            dataGridViewCountries_VD.Columns.Add(column);
        }

        private void AddToolButton(FlowLayoutPanel panel, string text, string hint, EventHandler handler)
        {
            var button_VD = new Button { Text = text, AutoSize = true, Height = 34, Margin = new Padding(3, 5, 3, 3) };
            button_VD.Click += handler;
            toolTipControls_VD.SetToolTip(button_VD, hint);
            panel.Controls.Add(button_VD);
        }


        private void RefreshTable()
        {
            bindingSourceCountries_VD.DataSource = null;
            bindingSourceCountries_VD.DataSource = countries_VD.ToList();
            panelChart_VD.Invalidate();
        }

        private int SelectedIndex => dataGridViewCountries_VD.CurrentRow?.Index ?? -1;

        private void AddCountry()
        {
            using var form_VD = new FormCountry_VD();
            if (form_VD.ShowDialog(this) == DialogResult.OK && form_VD.CountryResult != null)
            {
                try { countryService_VD.Add(countries_VD, form_VD.CountryResult); RefreshTable(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
            }
        }

        private void EditCountry()
        {
            int index = SelectedIndex;
            if (index < 0 || index >= countries_VD.Count) { MessageBox.Show("Выберите страну."); return; }
            using var form_VD = new FormCountry_VD(countries_VD[index]);
            if (form_VD.ShowDialog(this) == DialogResult.OK && form_VD.CountryResult != null)
            {
                try { countryService_VD.Update(countries_VD, index, form_VD.CountryResult); RefreshTable(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
            }
        }

        private void DeleteCountry()
        {
            int index = SelectedIndex;
            if (index < 0 || index >= countries_VD.Count) { MessageBox.Show("Выберите страну."); return; }
            if (MessageBox.Show("Удалить выбранную страну?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                countryService_VD.Delete(countries_VD, index);
                RefreshTable();
            }
        }



        private void DrawPopulationChart(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            using var titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
            using var labelFont = new Font("Segoe UI", 8);
            using var axisPen = new Pen(Color.DimGray, 1);
            using var barBrush = new SolidBrush(Color.SteelBlue);
            g.DrawString("Население стран", titleFont, Brushes.Black, 12, 8);

            if (countries_VD.Count == 0)
            {
                g.DrawString("Добавьте страны, чтобы построить диаграмму.", labelFont, Brushes.Gray, 15, 40);
                return;
            }

            int left = 55, top = 42, bottom = panelChart_VD.Height - 38, right = panelChart_VD.Width - 20;
            int chartHeight = Math.Max(20, bottom - top);
            int chartWidth = Math.Max(20, right - left);
            long max = Math.Max(1, countries_VD.Max(c => c.Population));
            g.DrawLine(axisPen, left, top, left, bottom);
            g.DrawLine(axisPen, left, bottom, right, bottom);

            int slot = Math.Max(1, chartWidth / countries_VD.Count);
            int barWidth = Math.Max(5, Math.Min(45, slot - 12));
            for (int i = 0; i < countries_VD.Count; i++)
            {
                var country = countries_VD[i];
                int barHeight = (int)(chartHeight * (country.Population / (double)max));
                int x = left + i * slot + (slot - barWidth) / 2;
                int y = bottom - barHeight;
                g.FillRectangle(barBrush, x, y, barWidth, barHeight);
                g.DrawString(country.Name, labelFont, Brushes.Black, x - 10, bottom + 5);
            }
            g.DrawString("Численность населения (человек)", labelFont, Brushes.DimGray, left, top - 18);
        }

        private void ShowGuide() =>
            MessageBox.Show("1. Нажмите «Добавить», чтобы внести страну.\n" +
                            "2. Выберите строку и нажмите «Изменить» или «Удалить».\n" +
                            "3. Используйте «Сохранить» для записи данных в CSV.\n" +
                            "4. Диаграмма показывает население стран.",
                "Краткое руководство", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void ShowAbout() =>
            MessageBox.Show("Географический справочник стран мира\nВариант 13\nРазработано на C# Windows Forms (.NET 8).",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
