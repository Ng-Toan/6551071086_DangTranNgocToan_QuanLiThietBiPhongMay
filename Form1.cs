using System.Drawing;
using System.ComponentModel;

namespace QuanLiThietBiPhongMay;

public partial class Form1 : Form
{
    private readonly OverviewPage _overviewPage = new();
    private readonly RoomEquipmentPage _equipmentPage = new();

    public Form1()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            ShowPage(_overviewPage, overviewButton);
        }
    }

    private void overviewButton_Click(object? sender, EventArgs e)
    {
        ShowPage(_overviewPage, overviewButton);
    }

    private void equipmentButton_Click(object? sender, EventArgs e)
    {
        ShowPage(_equipmentPage, equipmentButton);
    }

    private void ShowPage(UserControl page, Button activeButton)
    {
        overviewButton.BackColor = Color.White;
        equipmentButton.BackColor = Color.White;
        overviewButton.Font = new Font("Segoe UI", 9F);
        equipmentButton.Font = new Font("Segoe UI", 9F);
        activeButton.BackColor = Color.FromArgb(232, 232, 232);
        activeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        contentPanel.Controls.Clear();
        page.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(page);
    }

    private void contentPanel_Paint(object sender, PaintEventArgs e)
    {

    }
}
