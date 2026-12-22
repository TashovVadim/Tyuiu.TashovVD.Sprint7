
using Project.V13.Lib;
using System.Drawing.Drawing2D;

namespace Project.V13;

public partial class FormMain_VD : Form
{
    private readonly BindingSource bindingSourceCountries_VD = new();
    private readonly DataGridView dataGridViewCountries_VD = new();
    private readonly Panel panelChart_VD = new();
    private readonly ToolTip toolTipControls_VD = new();

    private readonly List<Country_VD> countries_VD = new();
    private readonly List<Country_VD> displayedCountries_VD = new();

    private readonly CountryService_VD countryService_VD = new();
    private readonly CsvRepository_VD csvRepository_VD = new();
    private readonly StatisticsService_VD statisticsService_VD = new();

    private readonly TextBox textBoxSearch_VD = new();
    private readonly ComboBox comboBoxFilter_VD = new();

    private string currentFilePath_VD =
        Path.Combine(AppContext.BaseDirectory, "countries.csv");

    public FormMain_VD()
    {
        Text = "Географический справочник стран мира";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(850, 600);
        Size = new Size(1100, 720);

        BuildMenu();
        BuildInterface();
        LoadInitialData();
        RefreshTable();
    }

    private void BuildMenu()
    {
        var menuStrip_VD = new MenuStrip();

        var menuFile_VD = new ToolStripMenuItem("Файл");
        var menuOpen_VD = new ToolStripMenuItem(
            "Открыть CSV", null, (_, _) => OpenCsv());

        var menuSave_VD = new ToolStripMenuItem(
            "Сохранить", null, (_, _) => SaveCsv());

        var menuSaveAs_VD = new ToolStripMenuItem(
            "Сохранить как...", null, (_, _) => SaveCsvAs());

        var menuExit_VD = new ToolStripMenuItem(
            "Выход", null, (_, _) => Close());

        menuFile_VD.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuOpen_VD,
            menuSave_VD,
            menuSaveAs_VD,
            new ToolStripSeparator(),
            menuExit_VD
        });

        var menuHelp_VD = new ToolStripMenuItem("Справка");

        menuHelp_VD.DropDownItems.Add(
            new ToolStripMenuItem("Руководство", null, (_, _) => ShowGuide()));

        menuHelp_VD.DropDownItems.Add(
            new ToolStripMenuItem("О программе", null, (_, _) => ShowAbout()));

        menuStrip_VD.Items.AddRange(new ToolStripItem[]
        {
            menuFile_VD,
            menuHelp_VD
        });

        MainMenuStrip = menuStrip_VD;
        Controls.Add(menuStrip_VD);
    }

    private void BuildInterface()
    {
        var rootLayout_VD = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(8)
        };

        rootLayout_VD.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 48));

        rootLayout_VD.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 42));

        rootLayout_VD.RowStyles.Add(
            new RowStyle(SizeType.Percent, 58));

        rootLayout_VD.RowStyles.Add(
            new RowStyle(SizeType.Percent, 42));

        Controls.Add(rootLayout_VD);
        rootLayout_VD.BringToFront();

        // Панель кнопок
        var toolPanel_VD = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            AutoScroll = true,
            FlowDirection = FlowDirection.LeftToRight
        };

        AddToolButton(toolPanel_VD, "Добавить",
            "Добавить новую страну", (_, _) => AddCountry());

        AddToolButton(toolPanel_VD, "Изменить",
            "Изменить выбранную страну", (_, _) => EditCountry());

        AddToolButton(toolPanel_VD, "Удалить",
            "Удалить выбранную страну", (_, _) => DeleteCountry());

        AddToolButton(toolPanel_VD, "Сохранить",
            "Сохранить данные в CSV", (_, _) => SaveCsv());

        AddToolButton(toolPanel_VD, "Статистика",
            "Показать основные показатели", (_, _) => ShowStatistics());

        AddToolButton(toolPanel_VD, "О программе",
            "Сведения о приложении", (_, _) => ShowAbout());

        rootLayout_VD.Controls.Add(toolPanel_VD, 0, 0);

        // Панель поиска и фильтрации
        var searchPanel_VD = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            AutoScroll = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(3)
        };

        searchPanel_VD.Controls.Add(new Label
        {
            Text = "Поиск:",
            AutoSize = true,
            Margin = new Padding(3, 8, 3, 3)
        });

        textBoxSearch_VD.Width = 230;
        textBoxSearch_VD.PlaceholderText =
            "Страна, столица или национальность";

        textBoxSearch_VD.TextChanged +=
            (_, _) => RefreshTable();

        searchPanel_VD.Controls.Add(textBoxSearch_VD);

        searchPanel_VD.Controls.Add(new Label
        {
            Text = "Фильтр:",
            AutoSize = true,
            Margin = new Padding(12, 8, 3, 3)
        });

        comboBoxFilter_VD.DropDownStyle =
            ComboBoxStyle.DropDownList;

        comboBoxFilter_VD.Width = 170;

        comboBoxFilter_VD.Items.AddRange(new object[]
        {
            "Все страны",
            "Развитые",
            "Развивающиеся"
        });

        comboBoxFilter_VD.SelectedIndex = 0;

        comboBoxFilter_VD.SelectedIndexChanged +=
            (_, _) => RefreshTable();

        searchPanel_VD.Controls.Add(comboBoxFilter_VD);

        var buttonReset_VD = new Button
        {
            Text = "Сбросить",
            AutoSize = true,
            Height = 28
        };

        buttonReset_VD.Click += (_, _) =>
        {
            textBoxSearch_VD.Clear();
            comboBoxFilter_VD.SelectedIndex = 0;
        };

        searchPanel_VD.Controls.Add(buttonReset_VD);

        rootLayout_VD.Controls.Add(searchPanel_VD, 0, 1);

        // Таблица
        dataGridViewCountries_VD.Dock = DockStyle.Fill;
        dataGridViewCountries_VD.AutoGenerateColumns = false;
        dataGridViewCountries_VD.AllowUserToAddRows = false;
        dataGridViewCountries_VD.AllowUserToDeleteRows = false;
        dataGridViewCountries_VD.ReadOnly = true;

        dataGridViewCountries_VD.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        dataGridViewCountries_VD.MultiSelect = false;

        dataGridViewCountries_VD.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        dataGridViewCountries_VD.RowHeadersVisible = false;

        AddColumn("Name", "Страна");
        AddColumn("Capital", "Столица");
        AddColumn("Area", "Площадь, км²", "N0");
        AddColumn("Population", "Население", "N0");
        AddColumn("IsDeveloped", "Развитая", null, true);
        AddColumn("MainNationality", "Национальность");
        AddColumn("Note", "Примечание");

        dataGridViewCountries_VD.DataSource =
            bindingSourceCountries_VD;

        rootLayout_VD.Controls.Add(dataGridViewCountries_VD, 0, 2);

        // Диаграмма
        panelChart_VD.Dock = DockStyle.Fill;
        panelChart_VD.BackColor = Color.White;
        panelChart_VD.BorderStyle = BorderStyle.FixedSingle;
        panelChart_VD.Paint += DrawPopulationChart;

        rootLayout_VD.Controls.Add(panelChart_VD, 0, 3);

        toolTipControls_VD.SetToolTip(
            dataGridViewCountries_VD,
            "Выберите строку для изменения или удаления.");
    }

    private void AddColumn(
        string property,
        string header,
        string? format = null,
        bool isBoolean = false)
    {
        DataGridViewColumn column = isBoolean
            ? new DataGridViewCheckBoxColumn()
            : new DataGridViewTextBoxColumn();

        column.DataPropertyName = property;
        column.HeaderText = header;

        if (format != null)
            column.DefaultCellStyle.Format = format;

        dataGridViewCountries_VD.Columns.Add(column);
    }

    private void AddToolButton(
        FlowLayoutPanel panel,
        string text,
        string hint,
        EventHandler handler)
    {
        var button_VD = new Button
        {
            Text = text,
            AutoSize = true,
            Height = 34,
            Margin = new Padding(3, 5, 3, 3)
        };

        button_VD.Click += handler;
        toolTipControls_VD.SetToolTip(button_VD, hint);
        panel.Controls.Add(button_VD);
    }

    private void LoadInitialData()
    {
        try
        {
            if (File.Exists(currentFilePath_VD))
            {
                countries_VD.AddRange(
                    csvRepository_VD.Load(currentFilePath_VD));
            }
            else
            {
                countries_VD.AddRange(new[]
                {
                    new Country_VD
                    {
                        Name = "Россия",
                        Capital = "Москва",
                        Area = 17098246,
                        Population = 146000000,
                        IsDeveloped = false,
                        MainNationality = "Русские",
                        Note = "Крупнейшая страна мира по площади"
                    },
                    new Country_VD
                    {
                        Name = "Германия",
                        Capital = "Берлин",
                        Area = 357022,
                        Population = 84000000,
                        IsDeveloped = true,
                        MainNationality = "Немцы",
                        Note = ""
                    },
                    new Country_VD
                    {
                        Name = "Бразилия",
                        Capital = "Бразилиа",
                        Area = 8515767,
                        Population = 203000000,
                        IsDeveloped = false,
                        MainNationality = "Бразильцы",
                        Note = ""
                    },
                    new Country_VD
                    {
                        Name = "Япония",
                        Capital = "Токио",
                        Area = 377975,
                        Population = 124000000,
                        IsDeveloped = true,
                        MainNationality = "Японцы",
                        Note = ""
                    }
                });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось загрузить CSV: " + ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Поиск и фильтрация
    private void RefreshTable()
    {
        string search_VD = textBoxSearch_VD.Text.Trim();

        IEnumerable<Country_VD> filtered_VD = countries_VD;

        if (!string.IsNullOrWhiteSpace(search_VD))
        {
            filtered_VD = filtered_VD.Where(country =>
                (country.Name ?? "").Contains(
                    search_VD,
                    StringComparison.OrdinalIgnoreCase) ||

                (country.Capital ?? "").Contains(
                    search_VD,
                    StringComparison.OrdinalIgnoreCase) ||

                (country.MainNationality ?? "").Contains(
                    search_VD,
                    StringComparison.OrdinalIgnoreCase));
        }

        if (comboBoxFilter_VD.SelectedIndex == 1)
        {
            filtered_VD = filtered_VD.Where(c => c.IsDeveloped);
        }
        else if (comboBoxFilter_VD.SelectedIndex == 2)
        {
            filtered_VD = filtered_VD.Where(c => !c.IsDeveloped);
        }

        displayedCountries_VD.Clear();
        displayedCountries_VD.AddRange(filtered_VD);

        bindingSourceCountries_VD.DataSource = null;
        bindingSourceCountries_VD.DataSource =
            displayedCountries_VD.ToList();

        panelChart_VD.Invalidate();
    }

    // Получение индекса выбранной страны в исходном списке
    private int SelectedIndex
    {
        get
        {
            int rowIndex =
                dataGridViewCountries_VD.CurrentRow?.Index ?? -1;

            if (rowIndex < 0 ||
                rowIndex >= displayedCountries_VD.Count)
                return -1;

            return countries_VD.IndexOf(
                displayedCountries_VD[rowIndex]);
        }
    }

    private void AddCountry()
    {
        using var form_VD = new FormCountry_VD();

        if (form_VD.ShowDialog(this) == DialogResult.OK &&
            form_VD.CountryResult != null)
        {
            try
            {
                countryService_VD.Add(
                    countries_VD,
                    form_VD.CountryResult);

                RefreshTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }

    private void EditCountry()
    {
        int index = SelectedIndex;

        if (index < 0)
        {
            MessageBox.Show("Выберите страну.");
            return;
        }

        using var form_VD =
            new FormCountry_VD(countries_VD[index]);

        if (form_VD.ShowDialog(this) == DialogResult.OK &&
            form_VD.CountryResult != null)
        {
            try
            {
                countryService_VD.Update(
                    countries_VD,
                    index,
                    form_VD.CountryResult);

                RefreshTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }

    private void DeleteCountry()
    {
        int index = SelectedIndex;

        if (index < 0)
        {
            MessageBox.Show("Выберите страну.");
            return;
        }

        if (MessageBox.Show(
            "Удалить выбранную страну?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes)
        {
            countryService_VD.Delete(countries_VD, index);
            RefreshTable();
        }
    }

    private void OpenCsv()
    {
        using var dialog_VD = new OpenFileDialog
        {
            Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*"
        };

        if (dialog_VD.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var loaded_VD =
                csvRepository_VD.Load(dialog_VD.FileName);

            countries_VD.Clear();
            countries_VD.AddRange(loaded_VD);

            currentFilePath_VD = dialog_VD.FileName;

            RefreshTable();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Ошибка чтения файла: " + ex.Message);
        }
    }

    private void SaveCsv()
    {
        try
        {
            csvRepository_VD.Save(
                currentFilePath_VD,
                countries_VD);

            MessageBox.Show(
                "Данные сохранены.",
                "Сохранение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Ошибка сохранения: " + ex.Message);
        }
    }

    private void SaveCsvAs()
    {
        using var dialog_VD = new SaveFileDialog
        {
            Filter = "CSV-файлы (*.csv)|*.csv",
            FileName = "countries.csv"
        };

        if (dialog_VD.ShowDialog() == DialogResult.OK)
        {
            currentFilePath_VD = dialog_VD.FileName;
            SaveCsv();
        }
    }

    private void ShowStatistics()
    {
        if (displayedCountries_VD.Count == 0)
        {
            MessageBox.Show(
                "Нет стран для расчёта статистики.",
                "Статистика");

            return;
        }

        var stats_VD =
            statisticsService_VD.Calculate(displayedCountries_VD);

        MessageBox.Show(
            $"Количество стран: {stats_VD.CountryCount}\n" +
            $"Общая площадь: {stats_VD.TotalArea:N0} км²\n" +
            $"Среднее население: {stats_VD.AveragePopulation:N0}\n" +
            $"Минимальная площадь: {stats_VD.MinArea:N0} км²\n" +
            $"Максимальная площадь: {stats_VD.MaxArea:N0} км²",
            "Статистика стран",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void DrawPopulationChart(
        object? sender,
        PaintEventArgs e)
    {
        var g = e.Graphics;

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);

        using var titleFont =
            new Font("Segoe UI", 11, FontStyle.Bold);

        using var labelFont =
            new Font("Segoe UI", 8);

        using var axisPen =
            new Pen(Color.DimGray, 1);

        using var barBrush =
            new SolidBrush(Color.SteelBlue);

        g.DrawString(
            "Население стран",
            titleFont,
            Brushes.Black,
            15,
            10);

        if (displayedCountries_VD.Count == 0)
        {
            g.DrawString(
                "Нет стран для отображения.",
                labelFont,
                Brushes.Gray,
                15,
                40);

            return;
        }

        int left = 55;
        int top = 42;
        int bottom = panelChart_VD.Height - 38;
        int right = panelChart_VD.Width - 20;

        int chartHeight = Math.Max(20, bottom - top);
        int chartWidth = Math.Max(20, right - left);

        long max = Math.Max(
            1,
            displayedCountries_VD.Max(c => c.Population));

        g.DrawLine(axisPen, left, top, left, bottom);
        g.DrawLine(axisPen, left, bottom, right, bottom);

        int slot = Math.Max(
            1,
            chartWidth / displayedCountries_VD.Count);

        int barWidth = Math.Max(
            5,
            Math.Min(45, slot - 12));

        for (int i = 0;
             i < displayedCountries_VD.Count;
             i++)
        {
            var country = displayedCountries_VD[i];

            int barHeight = (int)(
                chartHeight *
                (country.Population / (double)max));

            int x = left + i * slot +
                    (slot - barWidth) / 2;

            int y = bottom - barHeight;

            g.FillRectangle(
                barBrush,
                x,
                y,
                barWidth,
                barHeight);

            g.DrawString(
                country.Name,
                labelFont,
                Brushes.Black,
                x - 10,
                bottom + 5);
        }
    }

    private void ShowGuide() =>
        MessageBox.Show(
            "1. Нажмите «Добавить», чтобы внести страну.\n" +
            "2. Выберите строку и нажмите «Изменить» или «Удалить».\n" +
            "3. Используйте «Сохранить» для записи данных в CSV.\n" +
            "4. Используйте поиск и фильтр для выбора стран.\n" +
            "5. Диаграмма показывает население отображаемых стран.",
            "Краткое руководство",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

    private void ShowAbout() =>
        MessageBox.Show(
            "Географический справочник стран мира\n" +
            "Вариант 13\n" +
            "Разработано на C# Windows Forms (.NET 8).",
            "О программе",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
}
