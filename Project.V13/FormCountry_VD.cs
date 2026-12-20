using Project.V13.Lib;

namespace Project.V13;

public class FormCountry_VD : Form
{
    private readonly TextBox textBoxName_VD = new();
    private readonly TextBox textBoxCapital_VD = new();
    private readonly NumericUpDown numericArea_VD = new();
    private readonly NumericUpDown numericPopulation_VD = new();
    private readonly CheckBox checkBoxDeveloped_VD = new();
    private readonly TextBox textBoxNationality_VD = new();
    private readonly TextBox textBoxNote_VD = new();

    public Country_VD? CountryResult { get; private set; }

    public FormCountry_VD(Country_VD? country = null)
    {
        Text = country == null ? "Добавление страны" : "Изменение страны";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Width = 430;
        Height = 440;

        numericArea_VD.Maximum = 100000000;
        numericArea_VD.DecimalPlaces = 2;
        numericArea_VD.ThousandsSeparator = true;
        numericPopulation_VD.Maximum = 10000000000;
        numericPopulation_VD.ThousandsSeparator = true;

        var table_VD = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 2,
            RowCount = 8,
            AutoSize = false
        };
        table_VD.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        table_VD.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(table_VD);

        AddRow(table_VD, 0, "Название страны:", textBoxName_VD);
        AddRow(table_VD, 1, "Столица:", textBoxCapital_VD);
        AddRow(table_VD, 2, "Площадь (км²):", numericArea_VD);
        AddRow(table_VD, 3, "Население:", numericPopulation_VD);
        AddRow(table_VD, 4, "Развитая страна:", checkBoxDeveloped_VD);
        AddRow(table_VD, 5, "Национальность:", textBoxNationality_VD);
        AddRow(table_VD, 6, "Примечание:", textBoxNote_VD);

        if (country != null)
        {
            textBoxName_VD.Text = country.Name;
            textBoxCapital_VD.Text = country.Capital;
            numericArea_VD.Value = Clamp(country.Area, numericArea_VD.Maximum);
            numericPopulation_VD.Value = Clamp(country.Population, numericPopulation_VD.Maximum);
            checkBoxDeveloped_VD.Checked = country.IsDeveloped;
            textBoxNationality_VD.Text = country.MainNationality;
            textBoxNote_VD.Text = country.Note;
        }

        var panelButtons_VD = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };
        var buttonSaveCountry_VD = new Button { Text = "Сохранить", AutoSize = true };
        var buttonCancelCountry_VD = new Button { Text = "Отмена", AutoSize = true, DialogResult = DialogResult.Cancel };
        buttonSaveCountry_VD.Click += (_, _) => SaveCountry();
        panelButtons_VD.Controls.Add(buttonSaveCountry_VD);
        panelButtons_VD.Controls.Add(buttonCancelCountry_VD);
        table_VD.Controls.Add(panelButtons_VD, 0, 7);
        table_VD.SetColumnSpan(panelButtons_VD, 2);
        AcceptButton = buttonSaveCountry_VD;
        CancelButton = buttonCancelCountry_VD;
    }

    private static decimal Clamp(double value, decimal maximum) =>
        (decimal)Math.Clamp(value, 0, (double)maximum);

    private static void AddRow(TableLayoutPanel table, int row, string caption, Control control)
    {
        control.Dock = DockStyle.Fill;
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        table.Controls.Add(new Label { Text = caption, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, row);
        table.Controls.Add(control, 1, row);
    }

    private void InitializeComponent()
    {

    }

    private void SaveCountry()
    {
        if (string.IsNullOrWhiteSpace(textBoxName_VD.Text) ||
            string.IsNullOrWhiteSpace(textBoxCapital_VD.Text))
        {
            MessageBox.Show("Заполните название страны и столицу.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        CountryResult = new Country_VD
        {
            Name = textBoxName_VD.Text.Trim(),
            Capital = textBoxCapital_VD.Text.Trim(),
            Area = (double)numericArea_VD.Value,
            Population = (long)numericPopulation_VD.Value,
            IsDeveloped = checkBoxDeveloped_VD.Checked,
            MainNationality = textBoxNationality_VD.Text.Trim(),
            Note = textBoxNote_VD.Text.Trim()
        };

        if (CountryResult.Area <= 0)
        {
            MessageBox.Show("Площадь должна быть больше нуля.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
