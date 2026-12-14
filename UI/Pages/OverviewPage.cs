using System.ComponentModel;
using System.Drawing;
using QuanLiThietBiPhongMay.Services;

namespace QuanLiThietBiPhongMay;

public partial class OverviewPage : UserControl, ILabPage
{
    private readonly Label _roomCount = CountLabel();
    private readonly Label _deviceCount = CountLabel();
    private readonly Label _faultCount = CountLabel();
    private readonly Label _repairCount = CountLabel();
    private readonly Label _attentionTop = AttentionLabel(12);
    private readonly Label _attentionBottom = AttentionLabel(64);

    public LabService? Service { get; set; }
    public event EventHandler? ShowSchedulesRequested;

    public OverviewPage()
    {
        InitializeComponent();
        roomCard.Controls.Add(_roomCount);
        equipmentCard.Controls.Add(_deviceCount);
        faultCard.Controls.Add(_faultCount);
        repairCard.Controls.Add(_repairCount);
        attentionPanel.Controls.Add(_attentionTop);
        attentionPanel.Controls.Add(_attentionBottom);
        allSchedulesButton.Enabled = true;
        allSchedulesButton.Click += (_, _) => ShowSchedulesRequested?.Invoke(this, EventArgs.Empty);
        UiTheme.StylePage(this, pageTitleLabel, titleLine);
        UiTheme.StyleCard(roomCard, UiTheme.Blue);
        UiTheme.StyleCard(equipmentCard, UiTheme.Teal);
        UiTheme.StyleCard(faultCard, UiTheme.Orange);
        UiTheme.StyleCard(repairCard, UiTheme.Violet);
        UiTheme.StyleCard(attentionPanel, UiTheme.Blue);
        UiTheme.StyleGrid(todayGrid);
        UiTheme.StyleButton(allSchedulesButton);
        UiTheme.StyleSectionTitle(todayLabel);
        UiTheme.StyleSectionTitle(attentionLabel);
        UiTheme.StyleInputs(this);
        _roomCount.ForeColor = UiTheme.Blue;
        _deviceCount.ForeColor = UiTheme.Teal;
        _faultCount.ForeColor = UiTheme.Orange;
        _repairCount.ForeColor = UiTheme.Violet;
        attentionDivider.BackColor = UiTheme.Border;
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            SizeChanged += (_, _) => ArrangeLayout();
            ArrangeLayout();
        }
    }

    public void RefreshData()
    {
        if (Service is null) return;
        var counts = Service.GetOverviewCounts();
        _roomCount.Text = counts.Rooms.ToString("00");
        _deviceCount.Text = counts.Devices.ToString("00");
        _faultCount.Text = counts.Faulty.ToString("00");
        _repairCount.Text = counts.Repairing.ToString("00");

        todayLabel.Text = $"Lịch sử dụng hôm nay ({DateTime.Today:dd/MM/yyyy})";
        string today = DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd");
        todayGrid.Rows.Clear();
        foreach (var schedule in Service.GetSchedules().Where(s => s.UsageDate == today && s.Status != "cancelled"))
            todayGrid.Rows.Add(schedule.RoomCode, UiFormat.Shift(schedule.Shift),
                schedule.UserName, schedule.Purpose, $"{schedule.DeviceCount} thiết bị");
        todayGrid.ClearSelection();

        var attention = Service.GetScheduleConflicts().Select(c =>
            $"Lịch {c.RoomCode} ngày {UiFormat.Date(c.UsageDate)}: {c.DeviceCode} cần điều chỉnh").ToList();
        attention.AddRange(Service.GetDevices()
            .Where(d => d.Status is "faulty" or "repairing")
            .Select(d => $"{d.Code} · {d.Name} ({d.RoomCode}): {UiFormat.DeviceStatus(d.Status)}"));
        _attentionTop.Text = attention.Count > 0 ? attention[0] : "Không có thiết bị cần chú ý.";
        _attentionBottom.Text = attention.Count > 1
            ? attention[1] + (attention.Count > 2 ? $"  (+{attention.Count - 2} mục khác)" : "")
            : string.Empty;
    }

    private static Label CountLabel() => new()
    {
        Location = new Point(18, 47), Size = new Size(190, 45),
        Font = new Font("Segoe UI", 23F, FontStyle.Bold),
        ForeColor = Color.FromArgb(40, 40, 40)
    };

    private static Label AttentionLabel(int y) => new()
    {
        Location = new Point(18, y), Size = new Size(960, 32),
        Font = new Font("Segoe UI", 10F), AutoEllipsis = true
    };

    private void ArrangeLayout()
    {
        int width = ClientSize.Width, height = ClientSize.Height;
        int margin = 28, gap = 16;
        int contentWidth = width - margin * 2;
        int cardWidth = (contentWidth - gap * 3) / 4;
        pageTitleLabel.Bounds = new Rectangle(margin, 24, contentWidth, 38);
        titleLine.Bounds = new Rectangle(margin, 76, contentWidth, 1);

        var cards = new[] { roomCard, equipmentCard, faultCard, repairCard };
        var titles = new[] { roomCardTitle, equipmentCardTitle, faultCardTitle, repairCardTitle };
        var counts = new[] { _roomCount, _deviceCount, _faultCount, _repairCount };
        for (int i = 0; i < cards.Length; i++)
        {
            int cardX = margin + i * (cardWidth + gap);
            int currentWidth = i == cards.Length - 1 ? width - margin - cardX : cardWidth;
            cards[i].Bounds = new Rectangle(cardX, 96, currentWidth, 116);
            titles[i].Bounds = new Rectangle(18, 18, currentWidth - 36, 26);
            counts[i].Bounds = new Rectangle(18, 48, currentWidth - 36, 50);
        }

        todayLabel.Bounds = new Rectangle(margin, 235, contentWidth - 170, 30);
        allSchedulesButton.Bounds = new Rectangle(width - margin - 154, 232, 154, 36);
        attentionPanel.Bounds = new Rectangle(margin, height - margin - 124, contentWidth, 124);
        attentionLabel.Bounds = new Rectangle(margin, attentionPanel.Top - 40, contentWidth, 30);
        todayGrid.Bounds = new Rectangle(margin, 278, contentWidth, attentionLabel.Top - 298);
        attentionDivider.Bounds = new Rectangle(18, 60, contentWidth - 36, 1);
        _attentionTop.Bounds = new Rectangle(18, 15, contentWidth - 36, 34);
        _attentionBottom.Bounds = new Rectangle(18, 72, contentWidth - 36, 34);
    }
}
