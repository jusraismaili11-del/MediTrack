using MediTrack.Models;
using MediTrack.Pages;
using MediTrack.Services;
using MediTrack.UI;

namespace MediTrack.Forms;

/// <summary>The main window: a menu on the left and the open page on the right.</summary>
public partial class MainForm : Form
{
    private readonly MedicineService _service;
    private readonly DashboardPage _dashboardPage = new();
    private readonly MedicinesPage _medicinesPage = new();
    private readonly HistoryPage _historyPage = new();
    private readonly ReportsPage _reportsPage = new();
    private readonly HelpPage _helpPage = new();
    private PageControl? _currentPage;

    public MainForm(MedicineService service)
    {
        InitializeComponent();
        _service = service;

        foreach (PageControl page in new PageControl[]
                     { _dashboardPage, _medicinesPage, _historyPage, _reportsPage, _helpPage })
        {
            page.Attach(service);
            page.Dock = DockStyle.Fill;
            page.Visible = false;
            contentPanel.Controls.Add(page);
        }

        _dashboardPage.FilterRequested += DashboardPage_FilterRequested;
        _service.DataChanged += Service_DataChanged;
    }

    private async void MainForm_Load(object sender, EventArgs e)
    {
        menuPanel.Enabled = false;
        string? warning = null;
        while (true)
        {
            try
            {
                warning = await _service.LoadAsync();
                break;
            }
            catch (Exception error)
            {
                // Never continue with an empty list here: saving it would replace the real data.
                DialogResult answer = MessageBox.Show(
                    "Your data could not be opened.\n\n" + Dialogs.Describe(error), "MediTrack",
                    MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (answer == DialogResult.Retry) continue;
                Close();
                return;
            }
        }

        menuPanel.Enabled = true;
        ApplyTheme();
        ShowPage(_dashboardPage, dashboardButton);
        if (warning != null) Dialogs.ShowWarning(warning);
    }

    private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!_service.IsSaving) return;

        // Wait for a running save, then close.
        e.Cancel = true;
        while (_service.IsSaving) await Task.Delay(50);
        Close();
    }

    private void Service_DataChanged(object? sender, EventArgs e)
    {
        _currentPage?.RefreshPage();
        MedicineSummary summary = _service.GetSummary();
        statusLabel.Text = $"Medicines: {summary.Total}     Changes are saved automatically.";
    }

    private void DashboardPage_FilterRequested(object? sender, StatusFilter filter)
    {
        _medicinesPage.ShowStatus(filter);
        ShowPage(_medicinesPage, medicinesButton);
    }

    private void ShowPage(PageControl page, Button menuButton)
    {
        foreach (Button button in new[] { dashboardButton, medicinesButton, historyButton, reportsButton, helpButton })
            button.BackColor = button == menuButton ? Theme.Current.Accent : menuPanel.BackColor;

        if (_currentPage != null) _currentPage.Visible = false;
        _currentPage = page;
        page.Visible = true;
        page.RefreshPage();
    }

    private void ApplyTheme()
    {
        Theme.Use(_service.DarkMode);
        Theme.Current.Apply(contentPanel);
        statusStrip.BackColor = Theme.Current.Surface;
        statusLabel.ForeColor = Theme.Current.MutedText;
        themeButton.Text = _service.DarkMode ? "Light theme" : "Dark theme";
    }

    private void dashboardButton_Click(object sender, EventArgs e) => ShowPage(_dashboardPage, dashboardButton);

    private void medicinesButton_Click(object sender, EventArgs e) => ShowPage(_medicinesPage, medicinesButton);

    private void historyButton_Click(object sender, EventArgs e) => ShowPage(_historyPage, historyButton);

    private void reportsButton_Click(object sender, EventArgs e) => ShowPage(_reportsPage, reportsButton);

    private void helpButton_Click(object sender, EventArgs e) => ShowPage(_helpPage, helpButton);

    private async void themeButton_Click(object sender, EventArgs e)
    {
        themeButton.Enabled = false;
        try
        {
            await _service.SetDarkModeAsync(!_service.DarkMode);
            ApplyTheme();
            _currentPage?.RefreshPage();
        }
        catch (Exception error)
        {
            Dialogs.ShowError(error);
        }
        finally
        {
            themeButton.Enabled = true;
        }
    }
}
