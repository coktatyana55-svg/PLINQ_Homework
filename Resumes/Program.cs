internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new ResumeForm());
    }
}

internal sealed class ResumeForm : Form
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly Label status = new() { Dock = DockStyle.Fill, AutoEllipsis = true };
    private readonly ComboBox reports = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 245 };
    private readonly FlowLayoutPanel controls = new() { Dock = DockStyle.Fill, AutoSize = true, Padding = new(6) };
    private Resume[] resumes = [];

    internal ResumeForm()
    {
        Text = "Аналіз резюме — PLINQ";
        ClientSize = new Size(810, 460);
        MinimumSize = new Size(530, 320);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.Controls.Add(controls, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        layout.Controls.Add(status, 0, 2);
        Controls.Add(layout);

        AddButton("Відкрити JSON", ChooseFilesAsync);
        AddButton("Відкрити папку", ChooseFolderAsync);
        reports.Items.AddRange(["Найбільший досвід", "Найменший досвід", "Кандидати з одного міста",
            "Найнижча зарплата", "Найвища зарплата"]);
        reports.SelectedIndex = 0;
        controls.Controls.Add(reports);
        AddButton("Показати звіт", ShowReportAsync);
        status.Text = "Виберіть файли резюме.";
    }

    private async Task ChooseFilesAsync()
    {
        using var dialog = new OpenFileDialog { Filter = "Резюме JSON (*.json)|*.json", Multiselect = true };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            var paths = dialog.FileNames;
            await LoadAsync(() => paths);
        }
    }

    private async Task ChooseFolderAsync()
    {
        using var dialog = new FolderBrowserDialog();
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            var path = dialog.SelectedPath;
            await LoadAsync(() => Directory.GetFiles(path, "*.json"));
        }
    }

    private async Task LoadAsync(Func<string[]> selectFiles)
    {
        var data = await Task.Run(() => ResumeReports.Load(selectFiles()));
        resumes = data.Resumes;
        Display(resumes);
        status.Text = $"Завантажено {resumes.Length}. Пропущено файлів: {data.Errors.Length}.";
        if (data.Errors.Length > 0)
            MessageBox.Show(this, string.Join(Environment.NewLine, data.Errors), "Помилки завантаження");
    }

    private async Task ShowReportAsync()
    {
        var selection = (Report)reports.SelectedIndex;
        var result = await Task.Run(() => ResumeReports.Create(resumes, selection));
        Display(result);
        status.Text = $"Кандидатів у звіті: {result.Length} із {resumes.Length}.";
    }

    private void Display(Resume[] rows)
    {
        grid.DataSource = rows.Select(r => new { Імя = r.Name, Місто = r.City,
            Досвід = r.Experience, Зарплата = r.Salary }).ToArray();
        grid.Columns[0].HeaderText = "Ім’я";
        grid.Columns[2].HeaderText = "Досвід (років)";
    }

    private void AddButton(string label, Func<Task> action)
    {
        var button = new Button { Text = label, AutoSize = true };
        button.Click += async (_, _) =>
        {
            controls.Enabled = false;
            try
            {
                await action();
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                status.Text = error.Message;
            }
            finally
            {
                if (!IsDisposed)
                    controls.Enabled = true;
            }
        };
        controls.Controls.Add(button);
    }
}
