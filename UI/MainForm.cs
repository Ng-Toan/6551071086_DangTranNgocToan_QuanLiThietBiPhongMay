using System.Drawing;
using QuanLiThietBiPhongMay.Services;

namespace QuanLiThietBiPhongMay;

public partial class MainForm : Form
{
    private readonly OverviewPage _overviewPage = new();
    private readonly RoomEquipmentPage _equipmentPage = new();
    private readonly RepairPage _repairPage = new();
    private readonly SchedulePage _schedulePage = new();

    public MainForm()
    {
        InitializeComponent();
    }

    public MainForm(LabService service) : this()
    {
        _overviewPage.Service = service;
        _equipmentPage.Service = service;
        _repairPage.Service = service;
        _schedulePage.Service = service;
        _overviewPage.ShowSchedulesRequested += (_, _) => ShowPage(_schedulePage, schedulesButton);
        ShowPage(_overviewPage, overviewButton);
    }

    private void overviewButton_Click(object? sender, EventArgs e)
    {
        ShowPage(_overviewPage, overviewButton);
    }

    private void equipmentButton_Click(object? sender, EventArgs e)
    {
        ShowPage(_equipmentPage, equipmentButton);
    }

    private void repairsButton_Click(object? sender, EventArgs e)
    {
        ShowPage(_repairPage, repairsButton);
    }

    private void schedulesButton_Click(object? sender, EventArgs e)
    {
        ShowPage(_schedulePage, schedulesButton);
    }

    private void ShowPage(UserControl page, Button activeButton)
    {
        overviewButton.BackColor = Color.White;
        equipmentButton.BackColor = Color.White;
        repairsButton.BackColor = Color.White;
        schedulesButton.BackColor = Color.White;
        overviewButton.Font = new Font("Segoe UI", 9F);
        equipmentButton.Font = new Font("Segoe UI", 9F);
        repairsButton.Font = new Font("Segoe UI", 9F);
        schedulesButton.Font = new Font("Segoe UI", 9F);
        activeButton.BackColor = Color.FromArgb(232, 232, 232);
        activeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        contentPanel.Controls.Clear();
        page.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(page);
        if (page is ILabPage labPage)
            UiAction.Run(this, labPage.RefreshData);
    }

    private void contentPanel_Paint(object? sender, PaintEventArgs e)
    {

    }
}
