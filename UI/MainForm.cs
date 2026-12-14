using System.Drawing;
using QuanLiThietBiPhongMay.Services;

namespace QuanLiThietBiPhongMay;

public partial class MainForm : Form
{
    private readonly OverviewPage _overviewPage = new();
    private readonly RoomEquipmentPage _equipmentPage = new();
    private readonly RepairPage _repairPage = new();
    private readonly SchedulePage _schedulePage = new();
    private readonly Panel _activeMarker = new();

    public MainForm()
    {
        InitializeComponent();
    }

    public MainForm(LabService service) : this()
    {
        ApplyShellTheme();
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
        foreach (var button in new[] { overviewButton, equipmentButton, repairsButton, schedulesButton })
        {
            button.BackColor = Color.White;
            button.ForeColor = UiTheme.Muted;
            button.Font = new Font("Segoe UI", 9.5F);
        }
        activeButton.BackColor = Color.FromArgb(231, 241, 254);
        activeButton.ForeColor = UiTheme.Blue;
        activeButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _activeMarker.Location = new Point(0, activeButton.Top);
        _activeMarker.Size = new Size(4, activeButton.Height);
        _activeMarker.BringToFront();

        contentPanel.Controls.Clear();
        page.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(page);
        if (page is ILabPage labPage)
            UiAction.Run(this, labPage.RefreshData);
    }

    private void ApplyShellTheme()
    {
        BackColor = UiTheme.Background;
        headerPanel.Height = 68;
        headerPanel.BackColor = Color.FromArgb(23, 43, 68);
        headerLine.BackColor = headerPanel.BackColor;
        sidebarPanel.Width = 220;
        sidebarPanel.BackColor = Color.White;
        sidebarLine.BackColor = UiTheme.Border;
        contentPanel.BackColor = UiTheme.Background;
        brandLabel.Location = new Point(42, 18);
        brandLabel.Size = new Size(260, 34);
        brandLabel.ForeColor = Color.White;
        brandLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold);

        var brandMark = new Panel
        {
            BackColor = Color.FromArgb(55, 167, 218),
            Location = new Point(22, 23),
            Size = new Size(9, 23)
        };
        headerPanel.Controls.Add(brandMark);

        var caption = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSize = false,
            ForeColor = Color.FromArgb(190, 207, 228),
            Font = new Font("Segoe UI", 9.5F),
            Text = "QUẢN LÝ THIẾT BỊ PHÒNG MÁY",
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(headerPanel.Width - 335, 20),
            Size = new Size(310, 30)
        };
        headerPanel.Controls.Add(caption);

        var navButtons = new[] { overviewButton, equipmentButton, repairsButton, schedulesButton };
        for (int i = 0; i < navButtons.Length; i++)
        {
            var button = navButtons[i];
            button.Location = new Point(12, 28 + i * 56);
            button.Size = new Size(196, 44);
            button.Padding = new Padding(14, 0, 0, 0);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 247, 254);
            button.Cursor = Cursors.Hand;
        }
        _activeMarker.BackColor = UiTheme.Blue;
        sidebarPanel.Controls.Add(_activeMarker);
        _activeMarker.BringToFront();
    }
}
