using System.ComponentModel;
using System.Drawing;
using QuanLiThietBiPhongMay.Models;
using QuanLiThietBiPhongMay.Services;

namespace QuanLiThietBiPhongMay;

public partial class SchedulePage : UserControl, ILabPage
{
    private List<Room> _rooms = [];
    private List<Device> _devices = [];
    private List<UsageSchedule> _schedules = [];
    private int? _selectedScheduleId;
    private int _editingScheduleId;
    private bool _editing;
    private bool _binding;

    public LabService? Service { get; set; }

    public SchedulePage()
    {
        InitializeComponent();
        schedulesGrid.ScrollBars = ScrollBars.Vertical;
        filterDateTextBox.PlaceholderText = "dd/MM/yyyy";
        dateTextBox.PlaceholderText = "dd/MM/yyyy";
        filterShiftComboBox.Items.AddRange([
            new ComboItem<string>("", "Tất cả"),
            new ComboItem<string>("morning", "Sáng"),
            new ComboItem<string>("afternoon", "Chiều"),
            new ComboItem<string>("evening", "Tối")
        ]);
        shiftComboBox.Items.AddRange([
            new ComboItem<string>("morning", "Sáng"),
            new ComboItem<string>("afternoon", "Chiều"),
            new ComboItem<string>("evening", "Tối")
        ]);
        filterShiftComboBox.SelectedIndex = 0;
        newScheduleButton.Enabled = true;
        filterDateTextBox.TextChanged += (_, _) => FillSchedules();
        filterRoomComboBox.SelectedIndexChanged += (_, _) => FillSchedules();
        filterShiftComboBox.SelectedIndexChanged += (_, _) => FillSchedules();
        schedulesGrid.SelectionChanged += (_, _) => ScheduleSelectionChanged();
        roomComboBox.SelectedIndexChanged += (_, _) => RoomChanged();
        newScheduleButton.Click += (_, _) => BeginNew();
        editScheduleButton.Click += (_, _) => BeginEdit();
        cancelScheduleButton.Click += (_, _) => CancelSchedule();
        discardButton.Click += (_, _) => EndEdit();
        saveScheduleButton.Click += (_, _) => SaveSchedule();
        SetEditorEnabled(false);
        UiTheme.StylePage(this, pageTitleLabel, titleLine);
        UiTheme.StyleCard(editorPanel, UiTheme.Blue);
        UiTheme.StyleGrid(schedulesGrid);
        UiTheme.StyleButton(newScheduleButton, ButtonTone.Primary);
        UiTheme.StyleButton(editScheduleButton);
        UiTheme.StyleButton(cancelScheduleButton, ButtonTone.Danger);
        UiTheme.StyleButton(discardButton);
        UiTheme.StyleButton(saveScheduleButton, ButtonTone.Primary);
        UiTheme.StyleSectionTitle(scheduleListTitleLabel);
        UiTheme.StyleSectionTitle(editorTitleLabel);
        UiTheme.StyleInputs(this);
        devicesCheckedListBox.BackColor = Color.FromArgb(250, 252, 255);
        devicesCheckedListBox.ForeColor = UiTheme.Ink;
        schedulesGridColumn6.FillWeight = 115;
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            SizeChanged += (_, _) => ArrangeLayout();
            ArrangeLayout();
        }
    }

    public void RefreshData()
    {
        if (Service is null) return;
        _rooms = Service.GetRooms();
        _devices = Service.GetDevices();
        _schedules = Service.GetSchedules();
        int filterRoom = (filterRoomComboBox.SelectedItem as ComboItem<int>)?.Value ?? 0;
        _binding = true;
        try
        {
            filterRoomComboBox.Items.Clear();
            filterRoomComboBox.Items.Add(new ComboItem<int>(0, "Tất cả"));
            roomComboBox.Items.Clear();
            foreach (var room in _rooms)
            {
                filterRoomComboBox.Items.Add(new ComboItem<int>(room.Id, room.Code));
                roomComboBox.Items.Add(new ComboItem<int>(room.Id, $"{room.Code} · {room.Name}"));
            }
            SelectInt(filterRoomComboBox, filterRoom);
            if (filterRoomComboBox.SelectedIndex < 0) filterRoomComboBox.SelectedIndex = 0;
        }
        finally { _binding = false; }
        _editing = false;
        _editingScheduleId = 0;
        SetEditorEnabled(false);
        FillSchedules();
    }

    private void FillSchedules()
    {
        if (Service is null || _binding) return;
        _binding = true;
        try
        {
            schedulesGrid.Rows.Clear();
            int roomId = (filterRoomComboBox.SelectedItem as ComboItem<int>)?.Value ?? 0;
            string shift = (filterShiftComboBox.SelectedItem as ComboItem<string>)?.Value ?? "";
            string dateText = filterDateTextBox.Text.Trim();
            bool hasDate = dateText.Length > 0;
            bool validDate = !hasDate || UiFormat.TryParseDate(dateText, out _);
            string date = validDate && hasDate ? UiFormat.ParseDate(dateText).ToString("yyyy-MM-dd") : "";
            foreach (var schedule in _schedules.Where(s => (roomId == 0 || s.RoomId == roomId)
                && (shift.Length == 0 || s.Shift == shift)
                && validDate && (!hasDate || s.UsageDate == date)))
            {
                int index = schedulesGrid.Rows.Add(schedule.RoomCode, UiFormat.Date(schedule.UsageDate),
                    UiFormat.Shift(schedule.Shift), schedule.UserName, $"{schedule.DeviceCount} thiết bị",
                    UiFormat.ScheduleStatus(schedule.Status));
                schedulesGrid.Rows[index].Tag = schedule;
            }
            int selected = -1;
            for (int i = 0; i < schedulesGrid.Rows.Count; i++)
                if ((schedulesGrid.Rows[i].Tag as UsageSchedule)?.Id == _selectedScheduleId) selected = i;
            if (selected < 0 && schedulesGrid.Rows.Count > 0) selected = 0;
            _selectedScheduleId = selected >= 0 ? (schedulesGrid.Rows[selected].Tag as UsageSchedule)?.Id : null;
            if (selected >= 0) schedulesGrid.CurrentCell = schedulesGrid.Rows[selected].Cells[0];
            else schedulesGrid.ClearSelection();
        }
        finally { _binding = false; }
        if (!_editing) DisplaySchedule(SelectedSchedule());
        UpdateButtons();
    }

    private void ScheduleSelectionChanged()
    {
        if (_binding) return;
        _selectedScheduleId = SelectedSchedule()?.Id;
        if (!_editing) DisplaySchedule(SelectedSchedule());
        UpdateButtons();
    }

    private UsageSchedule? SelectedSchedule() => schedulesGrid.CurrentRow?.Tag as UsageSchedule;

    private void DisplaySchedule(UsageSchedule? schedule)
    {
        _binding = true;
        try
        {
            SelectInt(roomComboBox, schedule?.RoomId ?? 0);
            dateTextBox.Text = schedule is null ? "" : UiFormat.Date(schedule.UsageDate);
            SelectString(shiftComboBox, schedule?.Shift ?? "");
            userTextBox.Text = schedule?.UserName ?? "";
            purposeTextBox.Text = schedule?.Purpose ?? "";
            PopulateDevices(schedule?.RoomId ?? 0,
                schedule is null || Service is null ? [] : Service.GetScheduleDeviceIds(schedule.Id));
        }
        finally { _binding = false; }
    }

    private void PopulateDevices(int roomId, IReadOnlyCollection<int> selectedIds)
    {
        devicesCheckedListBox.Items.Clear();
        foreach (var device in _devices.Where(d => d.RoomId == roomId
            && (d.Status == "available" || selectedIds.Contains(d.Id))))
        {
            string label = $"{device.Code} · {device.Name}";
            if (device.Status != "available") label += $" ({UiFormat.DeviceStatus(device.Status)})";
            int index = devicesCheckedListBox.Items.Add(new ComboItem<int>(device.Id, label));
            devicesCheckedListBox.SetItemChecked(index, selectedIds.Contains(device.Id));
        }
    }

    private void RoomChanged()
    {
        if (!_editing || _binding) return;
        int roomId = (roomComboBox.SelectedItem as ComboItem<int>)?.Value ?? 0;
        PopulateDevices(roomId, []);
    }

    private void BeginNew()
    {
        _editing = true;
        _editingScheduleId = 0;
        DisplaySchedule(null);
        editorTitleLabel.Text = "Tạo lịch mới";
        if (roomComboBox.Items.Count > 0) roomComboBox.SelectedIndex = 0;
        dateTextBox.Text = DateTime.Today.ToString("dd/MM/yyyy");
        SelectString(shiftComboBox, "morning");
        SetEditorEnabled(true);
        UpdateButtons();
        userTextBox.Focus();
    }

    private void BeginEdit()
    {
        if (SelectedSchedule() is not { Status: "booked" } schedule) return;
        _editing = true;
        _editingScheduleId = schedule.Id;
        DisplaySchedule(schedule);
        editorTitleLabel.Text = $"Sửa lịch {schedule.RoomCode}";
        SetEditorEnabled(true);
        UpdateButtons();
        if (Service?.GetScheduleConflicts().Any(c => c.ScheduleId == schedule.Id) == true)
            MessageBox.Show(this, "Lịch này có thiết bị không còn sẵn sàng hoặc đã chuyển phòng. " +
                "Hãy bỏ chọn thiết bị đó trước khi lưu.", "Lịch cần điều chỉnh");
    }

    private void EndEdit()
    {
        _editing = false;
        _editingScheduleId = 0;
        editorTitleLabel.Text = "Tạo / sửa lịch";
        SetEditorEnabled(false);
        DisplaySchedule(SelectedSchedule());
        UpdateButtons();
    }

    private void SaveSchedule()
    {
        if (Service is null) return;
        UiAction.Run(this, () =>
        {
            int roomId = (roomComboBox.SelectedItem as ComboItem<int>)?.Value ?? 0;
            string shift = (shiftComboBox.SelectedItem as ComboItem<string>)?.Value ?? "";
            var devices = devicesCheckedListBox.CheckedItems.Cast<ComboItem<int>>()
                .Select(item => item.Value).ToList();
            var input = new ScheduleInput(_editingScheduleId, roomId,
                UiFormat.ParseDate(dateTextBox.Text).ToString("yyyy-MM-dd"),
                shift, userTextBox.Text, purposeTextBox.Text, devices);
            _selectedScheduleId = Service.SaveSchedule(input);
            RefreshData();
        });
    }

    private void CancelSchedule()
    {
        if (Service is null || SelectedSchedule() is not { Status: "booked" } schedule) return;
        if (MessageBox.Show(this, $"Hủy lịch {schedule.RoomCode} ngày {UiFormat.Date(schedule.UsageDate)} " +
            $"ca {UiFormat.Shift(schedule.Shift)}?", "Xác nhận", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) != DialogResult.Yes) return;
        UiAction.Run(this, () =>
        {
            Service.CancelSchedule(schedule.Id);
            _selectedScheduleId = schedule.Id;
            RefreshData();
        });
    }

    private void SetEditorEnabled(bool enabled)
    {
        roomComboBox.Enabled = enabled;
        dateTextBox.ReadOnly = !enabled;
        shiftComboBox.Enabled = enabled;
        userTextBox.ReadOnly = !enabled;
        purposeTextBox.ReadOnly = !enabled;
        devicesCheckedListBox.Enabled = enabled;
        saveScheduleButton.Enabled = enabled;
        discardButton.Enabled = enabled;
    }

    private void UpdateButtons()
    {
        bool canChange = !_editing && SelectedSchedule()?.Status == "booked";
        editScheduleButton.Enabled = canChange;
        cancelScheduleButton.Enabled = canChange;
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

    private void ArrangeLayout()
    {
        int width = ClientSize.Width, height = ClientSize.Height;
        int margin = 28, gap = 18, editorWidth = 400, top = 96;
        int leftWidth = Math.Max(560, width - margin * 2 - gap - editorWidth);
        int editorHeight = Math.Max(540, height - top - margin);

        pageTitleLabel.Bounds = new Rectangle(margin, 24, leftWidth, 38);
        newScheduleButton.Bounds = new Rectangle(width - margin - 154, 26, 154, 36);
        titleLine.Bounds = new Rectangle(margin, 76, width - margin * 2, 1);

        int filterGap = 14;
        int filterWidth = (leftWidth - filterGap * 2) / 3;
        var labels = new[] { filterDateLabel, filterRoomLabel, filterShiftLabel };
        var inputs = new Control[] { filterDateTextBox, filterRoomComboBox, filterShiftComboBox };
        for (int i = 0; i < labels.Length; i++)
        {
            int x = margin + i * (filterWidth + filterGap);
            int currentWidth = i == 2 ? margin + leftWidth - x : filterWidth;
            labels[i].Bounds = new Rectangle(x, 111, currentWidth, 20);
            inputs[i].Bounds = new Rectangle(x, 135, currentWidth, 32);
        }

        scheduleListTitleLabel.Bounds = new Rectangle(margin, 182, leftWidth, 30);
        schedulesGrid.Bounds = new Rectangle(margin, 220, leftWidth, height - 220 - 94);
        editScheduleButton.Bounds = new Rectangle(margin, height - 66, 106, 36);
        cancelScheduleButton.Bounds = new Rectangle(margin + 118, height - 66, 106, 36);

        editorPanel.Bounds = new Rectangle(margin + leftWidth + gap, top, editorWidth, editorHeight);
        int innerWidth = editorWidth - 32;
        int pairWidth = (innerWidth - 16) / 2;
        int rightX = 16 + pairWidth + 16;
        editorTitleLabel.Bounds = new Rectangle(16, 16, innerWidth, 30);
        foreach (var control in new Control[] { roomLabel, roomComboBox, shiftLabel, shiftComboBox })
            control.Width = pairWidth;
        foreach (var control in new Control[] { dateLabel, dateTextBox, userLabel, userTextBox })
        {
            control.Left = rightX;
            control.Width = pairWidth;
        }
        purposeLabel.Width = innerWidth;
        purposeTextBox.Width = innerWidth;
        devicesLabel.Width = innerWidth;
        devicesCheckedListBox.Bounds = new Rectangle(16, 282, innerWidth, editorHeight - 282 - 82);
        discardButton.Bounds = new Rectangle(16, editorHeight - 54, pairWidth, 36);
        saveScheduleButton.Bounds = new Rectangle(rightX, editorHeight - 54, pairWidth, 36);
    }
}
