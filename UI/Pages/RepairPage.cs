using System.ComponentModel;
using System.Drawing;
using QuanLiThietBiPhongMay.Models;
using QuanLiThietBiPhongMay.Services;

namespace QuanLiThietBiPhongMay;

public partial class RepairPage : UserControl, ILabPage
{
    private List<RepairTicket> _tickets = [];
    private List<Device> _devices = [];
    private int? _selectedTicketId;
    private bool _newReport;
    private bool _binding;
    private readonly TextBox _historyBox = new()
    {
        Location = new Point(8, 8), Size = new Size(580, 84),
        BorderStyle = BorderStyle.None, Multiline = true, ReadOnly = true,
        ScrollBars = ScrollBars.Vertical, Font = new Font("Segoe UI", 9F),
        BackColor = Color.White
    };

    public LabService? Service { get; set; }

    public RepairPage()
    {
        InitializeComponent();
        reportsGrid.ScrollBars = ScrollBars.Vertical;
        historyPanel.Controls.Add(_historyBox);
        filterFromDateTextBox.PlaceholderText = "dd/MM/yyyy";
        reportedDateTextBox.PlaceholderText = "dd/MM/yyyy";
        filterStatusComboBox.Items.AddRange([
            new ComboItem<string>("", "Tất cả"),
            new ComboItem<string>("reported", "Đã báo"),
            new ComboItem<string>("repairing", "Đang sửa"),
            new ComboItem<string>("completed", "Đã sửa")
        ]);
        statusComboBox.Items.AddRange([
            new ComboItem<string>("reported", "Đã báo"),
            new ComboItem<string>("repairing", "Đang sửa"),
            new ComboItem<string>("completed", "Đã sửa")
        ]);
        filterStatusComboBox.SelectedIndex = 0;
        roomComboBox.Enabled = false;
        statusComboBox.Enabled = false;
        repairStartTextBox.ReadOnly = true;
        repairEndTextBox.ReadOnly = true;
        newReportButton.Enabled = true;
        filterEquipmentComboBox.SelectedIndexChanged += (_, _) => FillReports();
        filterStatusComboBox.SelectedIndexChanged += (_, _) => FillReports();
        filterFromDateTextBox.TextChanged += (_, _) => FillReports();
        reportsGrid.SelectionChanged += (_, _) => TicketSelectionChanged();
        newReportButton.Click += (_, _) => BeginNewReport();
        deviceComboBox.SelectedIndexChanged += (_, _) => DeviceSelectionChanged();
        startRepairButton.Click += (_, _) => SaveOrStart();
        completeRepairButton.Click += (_, _) => CompleteRepair();
        DisplayTicket(null);
        UiTheme.StylePage(this, pageTitleLabel, titleLine);
        UiTheme.StyleCard(historyPanel, UiTheme.Blue);
        UiTheme.StyleCard(detailsPanel, UiTheme.Orange);
        UiTheme.StyleGrid(reportsGrid);
        UiTheme.StyleButton(newReportButton, ButtonTone.Primary);
        UiTheme.StyleButton(startRepairButton);
        UiTheme.StyleButton(completeRepairButton, ButtonTone.Primary);
        UiTheme.StyleSectionTitle(reportListTitleLabel);
        UiTheme.StyleSectionTitle(historyTitleLabel);
        UiTheme.StyleSectionTitle(detailsTitleLabel);
        UiTheme.StyleInputs(this);
        _historyBox.ForeColor = UiTheme.Ink;
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            SizeChanged += (_, _) => ArrangeLayout();
            ArrangeLayout();
        }
    }

    public void RefreshData()
    {
        if (Service is null) return;
        _tickets = Service.GetTickets();
        _devices = Service.GetDevices();
        _binding = true;
        try
        {
            filterEquipmentComboBox.Items.Clear();
            filterEquipmentComboBox.Items.Add(new ComboItem<int>(0, "Tất cả"));
            deviceComboBox.Items.Clear();
            foreach (var device in _devices)
            {
                var item = new ComboItem<int>(device.Id, $"{device.Code} · {device.Name}");
                filterEquipmentComboBox.Items.Add(item);
                deviceComboBox.Items.Add(item);
            }
            filterEquipmentComboBox.SelectedIndex = 0;
            roomComboBox.Items.Clear();
            foreach (var room in Service.GetRooms())
                roomComboBox.Items.Add(new ComboItem<int>(room.Id, room.Code));
        }
        finally { _binding = false; }
        _newReport = false;
        FillReports();
    }

    private void FillReports()
    {
        if (Service is null || _binding) return;
        _binding = true;
        try
        {
            reportsGrid.Rows.Clear();
            int deviceId = (filterEquipmentComboBox.SelectedItem as ComboItem<int>)?.Value ?? 0;
            string status = (filterStatusComboBox.SelectedItem as ComboItem<string>)?.Value ?? "";
            string fromText = filterFromDateTextBox.Text.Trim();
            bool hasDate = fromText.Length > 0;
            bool validDate = !hasDate || UiFormat.TryParseDate(fromText, out _);
            string from = validDate && hasDate
                ? UiFormat.ParseDate(fromText).ToString("yyyy-MM-dd") : "";
            foreach (var ticket in _tickets.Where(t => (deviceId == 0 || t.DeviceId == deviceId)
                && (status.Length == 0 || t.Status == status)
                && validDate && (!hasDate || string.CompareOrdinal(t.ReportedOn, from) >= 0)))
            {
                int index = reportsGrid.Rows.Add(ticket.Code, ticket.DeviceCode,
                    UiFormat.Date(ticket.ReportedOn), UiFormat.TicketStatus(ticket.Status), ticket.FaultDescription);
                reportsGrid.Rows[index].Tag = ticket;
            }
            int selected = -1;
            for (int i = 0; i < reportsGrid.Rows.Count; i++)
                if ((reportsGrid.Rows[i].Tag as RepairTicket)?.Id == _selectedTicketId) selected = i;
            if (selected < 0 && reportsGrid.Rows.Count > 0) selected = 0;
            _selectedTicketId = selected >= 0 ? (reportsGrid.Rows[selected].Tag as RepairTicket)?.Id : null;
            if (selected >= 0) reportsGrid.CurrentCell = reportsGrid.Rows[selected].Cells[0];
            else reportsGrid.ClearSelection();
        }
        finally { _binding = false; }
        if (!_newReport) DisplayTicket(SelectedTicket());
    }

    private void TicketSelectionChanged()
    {
        if (_binding) return;
        _newReport = false;
        _selectedTicketId = SelectedTicket()?.Id;
        DisplayTicket(SelectedTicket());
    }

    private RepairTicket? SelectedTicket() => reportsGrid.CurrentRow?.Tag as RepairTicket;

    private void DisplayTicket(RepairTicket? ticket)
    {
        detailsTitleLabel.Text = ticket is null ? "Chi tiết phiếu" : $"Chi tiết phiếu {ticket.Code}";
        SelectInt(deviceComboBox, ticket?.DeviceId ?? 0);
        SelectInt(roomComboBox, ticket is null ? 0 : _devices.FirstOrDefault(d => d.Id == ticket.DeviceId)?.RoomId ?? 0);
        faultDescriptionTextBox.Text = ticket?.FaultDescription ?? "";
        reportedDateTextBox.Text = ticket is null ? "" : UiFormat.Date(ticket.ReportedOn);
        SelectString(statusComboBox, ticket?.Status ?? "");
        repairStartTextBox.Text = ticket?.StartedOn is null ? "" : UiFormat.Date(ticket.StartedOn);
        repairEndTextBox.Text = ticket?.CompletedOn is null ? "" : UiFormat.Date(ticket.CompletedOn);
        repairResultTextBox.Text = ticket?.Result ?? "";
        deviceComboBox.Enabled = false;
        faultDescriptionTextBox.ReadOnly = true;
        reportedDateTextBox.ReadOnly = true;
        repairResultTextBox.ReadOnly = ticket?.Status != "repairing";
        startRepairButton.Text = "Bắt đầu sửa";
        startRepairButton.Enabled = ticket?.Status == "reported";
        completeRepairButton.Enabled = ticket?.Status == "repairing";
        var events = ticket is null || Service is null ? [] : Service.GetRepairEvents(ticket.Id);
        _historyBox.ScrollBars = events.Count > 3 ? ScrollBars.Vertical : ScrollBars.None;
        _historyBox.Text = string.Join(Environment.NewLine,
            events.Select(e => $"{e.OccurredAt} · {e.Details}"));
    }

    private void BeginNewReport()
    {
        _newReport = true;
        _selectedTicketId = null;
        DisplayTicket(null);
        detailsTitleLabel.Text = "Báo hỏng mới";
        deviceComboBox.Enabled = true;
        faultDescriptionTextBox.ReadOnly = false;
        reportedDateTextBox.ReadOnly = false;
        reportedDateTextBox.Text = DateTime.Today.ToString("dd/MM/yyyy");
        SelectString(statusComboBox, "reported");
        startRepairButton.Text = "Lưu báo hỏng";
        startRepairButton.Enabled = true;
        if (deviceComboBox.Items.Count > 0) deviceComboBox.SelectedIndex = 0;
        faultDescriptionTextBox.Focus();
    }

    private void DeviceSelectionChanged()
    {
        if (!_newReport) return;
        int id = (deviceComboBox.SelectedItem as ComboItem<int>)?.Value ?? 0;
        SelectInt(roomComboBox, _devices.FirstOrDefault(d => d.Id == id)?.RoomId ?? 0);
    }

    private void SaveOrStart()
    {
        if (Service is null) return;
        UiAction.Run(this, () =>
        {
            int affectedDeviceId;
            if (_newReport)
            {
                int deviceId = (deviceComboBox.SelectedItem as ComboItem<int>)?.Value ?? 0;
                affectedDeviceId = deviceId;
                _selectedTicketId = Service.CreateTicket(deviceId,
                    UiFormat.ParseDate(reportedDateTextBox.Text), faultDescriptionTextBox.Text);
            }
            else if (SelectedTicket() is { } ticket)
            {
                affectedDeviceId = ticket.DeviceId;
                Service.StartRepair(ticket.Id, DateOnly.FromDateTime(DateTime.Today));
                _selectedTicketId = ticket.Id;
            }
            else return;
            RefreshData();
            ShowScheduleConflicts(affectedDeviceId);
        });
    }

    private void CompleteRepair()
    {
        if (Service is null || SelectedTicket() is not { } ticket) return;
        UiAction.Run(this, () =>
        {
            Service.CompleteRepair(ticket.Id, DateOnly.FromDateTime(DateTime.Today),
                repairResultTextBox.Text);
            _selectedTicketId = ticket.Id;
            RefreshData();
        });
    }

    private static void SelectInt(ComboBox comboBox, int value)
    {
        comboBox.SelectedIndex = -1;
        for (int i = 0; i < comboBox.Items.Count; i++)
            if (comboBox.Items[i] is ComboItem<int> item && item.Value == value)
                comboBox.SelectedIndex = i;
    }

    private static void SelectString(ComboBox comboBox, string value)
    {
        comboBox.SelectedIndex = -1;
        for (int i = 0; i < comboBox.Items.Count; i++)
            if (comboBox.Items[i] is ComboItem<string> item && item.Value == value)
                comboBox.SelectedIndex = i;
    }

    private void ShowScheduleConflicts(int deviceId)
    {
        if (Service is null) return;
        string? code = _devices.FirstOrDefault(d => d.Id == deviceId)?.Code;
        int count = Service.GetScheduleConflicts().Count(c => c.DeviceCode == code);
        if (count > 0)
            MessageBox.Show(this, $"Thiết bị này có {count} lịch cần điều chỉnh. " +
                "Mở màn hình Lịch sử dụng phòng để cập nhật.", "Lịch liên quan");
    }

    private void ArrangeLayout()
    {
        int width = ClientSize.Width, height = ClientSize.Height;
        int margin = 28, gap = 18, detailsWidth = 400, top = 96;
        int leftWidth = Math.Max(560, width - margin * 2 - gap - detailsWidth);
        int panelHeight = Math.Max(540, height - top - margin);

        pageTitleLabel.Bounds = new Rectangle(margin, 24, leftWidth, 38);
        newReportButton.Bounds = new Rectangle(width - margin - 154, 26, 154, 36);
        titleLine.Bounds = new Rectangle(margin, 76, width - margin * 2, 1);

        int filterGap = 14;
        int filterWidth = (leftWidth - filterGap * 2) / 3;
        var labels = new[] { filterEquipmentLabel, filterStatusLabel, filterFromDateLabel };
        var inputs = new Control[] { filterEquipmentComboBox, filterStatusComboBox, filterFromDateTextBox };
        for (int i = 0; i < labels.Length; i++)
        {
            int x = margin + i * (filterWidth + filterGap);
            int currentWidth = i == 2 ? margin + leftWidth - x : filterWidth;
            labels[i].Bounds = new Rectangle(x, 111, currentWidth, 20);
            inputs[i].Bounds = new Rectangle(x, 135, currentWidth, 32);
        }

        reportListTitleLabel.Bounds = new Rectangle(margin, 182, leftWidth, 30);
        historyPanel.Bounds = new Rectangle(margin, height - margin - 126, leftWidth, 126);
        historyTitleLabel.Bounds = new Rectangle(margin, historyPanel.Top - 40, leftWidth, 30);
        reportsGrid.Bounds = new Rectangle(margin, 220, leftWidth, historyTitleLabel.Top - 238);
        _historyBox.Bounds = new Rectangle(16, 12, leftWidth - 32, 102);

        detailsPanel.Bounds = new Rectangle(margin + leftWidth + gap, top, detailsWidth, panelHeight);
        int innerWidth = detailsWidth - 32;
        int pairWidth = (innerWidth - 16) / 2;
        int rightX = 16 + pairWidth + 16;
        detailsTitleLabel.Bounds = new Rectangle(16, 16, innerWidth, 30);
        foreach (var control in new Control[] { deviceLabel, deviceComboBox, reportedDateLabel,
            reportedDateTextBox, repairStartLabel, repairStartTextBox })
            control.Width = pairWidth;
        foreach (var control in new Control[] { roomLabel, roomComboBox, statusLabel,
            statusComboBox, repairEndLabel, repairEndTextBox })
        {
            control.Left = rightX;
            control.Width = pairWidth;
        }
        int spread = Math.Max(0, panelHeight - 540) / 5;
        faultDescriptionLabel.Bounds = new Rectangle(16, 116 + spread, innerWidth, 20);
        faultDescriptionTextBox.Bounds = new Rectangle(16, 139 + spread, innerWidth, 52);
        reportedDateLabel.Top = statusLabel.Top = 203 + spread * 2;
        reportedDateTextBox.Top = statusComboBox.Top = 226 + spread * 2;
        repairStartLabel.Top = repairEndLabel.Top = 265 + spread * 3;
        repairStartTextBox.Top = repairEndTextBox.Top = 288 + spread * 3;
        repairResultLabel.Bounds = new Rectangle(16, 327 + spread * 4, innerWidth, 20);
        int resultTop = 350 + spread * 4;
        repairResultTextBox.Bounds = new Rectangle(16, resultTop, innerWidth,
            Math.Min(135, panelHeight - resultTop - 90));
        startRepairButton.Bounds = new Rectangle(16, panelHeight - 54, pairWidth, 36);
        completeRepairButton.Bounds = new Rectangle(rightX, panelHeight - 54, pairWidth, 36);
    }
}
