using System.ComponentModel;
using System.Drawing;
using QuanLiThietBiPhongMay.Models;
using QuanLiThietBiPhongMay.Services;

namespace QuanLiThietBiPhongMay;

public partial class RoomEquipmentPage : UserControl, ILabPage
{
    private List<Room> _rooms = [];
    private List<Device> _devices = [];
    private int? _selectedRoomId;
    private int? _selectedDeviceId;
    private int _editingDeviceId;
    private bool _editingDevice;
    private bool _binding;

    public LabService? Service { get; set; }

    public RoomEquipmentPage()
    {
        InitializeComponent();
        roomsGrid.ScrollBars = ScrollBars.Vertical;
        equipmentGrid.ScrollBars = ScrollBars.Vertical;
        filterStatusComboBox.Items.AddRange([
            new ComboItem<string>("", "Tất cả"),
            new ComboItem<string>("available", "Sẵn sàng"),
            new ComboItem<string>("faulty", "Báo hỏng"),
            new ComboItem<string>("repairing", "Đang sửa"),
            new ComboItem<string>("retired", "Ngừng sử dụng")
        ]);
        filterStatusComboBox.SelectedIndex = 0;
        equipmentStatusComboBox.Items.AddRange([
            new ComboItem<string>("available", "Sẵn sàng"),
            new ComboItem<string>("faulty", "Báo hỏng"),
            new ComboItem<string>("repairing", "Đang sửa"),
            new ComboItem<string>("retired", "Ngừng sử dụng")
        ]);
        addRoomButton.Enabled = true;
        addEquipmentButton.Enabled = true;
        roomsGrid.SelectionChanged += (_, _) => RoomSelectionChanged();
        equipmentGrid.SelectionChanged += (_, _) => DeviceSelectionChanged();
        findRoomTextBox.TextChanged += (_, _) => FillRooms();
        findEquipmentTextBox.TextChanged += (_, _) => FillDevices();
        filterStatusComboBox.SelectedIndexChanged += (_, _) => FillDevices();
        addRoomButton.Click += (_, _) => EditRoom(null);
        editRoomButton.Click += (_, _) => EditRoom(SelectedRoom());
        deleteRoomButton.Click += (_, _) => DeleteRoom();
        addEquipmentButton.Click += (_, _) => BeginDeviceEdit(null);
        editEquipmentButton.Click += (_, _) => BeginDeviceEdit(SelectedDevice());
        deleteEquipmentButton.Click += (_, _) => DeleteDevice();
        saveEquipmentButton.Click += (_, _) => SaveDevice();
        cancelEquipmentButton.Click += (_, _) => EndDeviceEdit();
        SetDetailEditing(false);
        UiTheme.StylePage(this, pageTitleLabel, titleLine);
        UiTheme.StyleCard(roomsPanel, UiTheme.Blue);
        UiTheme.StyleCard(equipmentPanel, UiTheme.Teal);
        UiTheme.StyleCard(detailsPanel, UiTheme.Violet);
        UiTheme.StyleSectionTitle(roomsTitleLabel);
        UiTheme.StyleSectionTitle(equipmentTitleLabel);
        UiTheme.StyleSectionTitle(detailsTitleLabel);
        UiTheme.StyleGrid(roomsGrid);
        UiTheme.StyleGrid(equipmentGrid);
        UiTheme.StyleButton(addRoomButton, ButtonTone.Primary);
        UiTheme.StyleButton(addEquipmentButton, ButtonTone.Primary);
        UiTheme.StyleButton(editRoomButton);
        UiTheme.StyleButton(editEquipmentButton);
        UiTheme.StyleButton(deleteRoomButton, ButtonTone.Danger);
        UiTheme.StyleButton(deleteEquipmentButton, ButtonTone.Danger);
        UiTheme.StyleButton(saveEquipmentButton, ButtonTone.Primary);
        UiTheme.StyleButton(cancelEquipmentButton);
        UiTheme.StyleInputs(this);
        roomsGridColumn1.FillWeight = 76;
        roomsGridColumn2.FillWeight = 138;
        roomsGridColumn3.FillWeight = 106;
        equipmentNoteTextBox.Multiline = true;
        equipmentNoteTextBox.ScrollBars = ScrollBars.None;
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            SizeChanged += (_, _) => ArrangeLayout();
            ArrangeLayout();
        }
    }

    public void RefreshData()
    {
        if (Service is null) return;
        _editingDevice = false;
        _editingDeviceId = 0;
        SetDetailEditing(false);
        _rooms = Service.GetRooms();
        _devices = Service.GetDevices();
        int? roomId = (equipmentRoomComboBox.SelectedItem as ComboItem<int>)?.Value;
        equipmentRoomComboBox.Items.Clear();
        foreach (var room in _rooms)
            equipmentRoomComboBox.Items.Add(new ComboItem<int>(room.Id, $"{room.Code} · {room.Name}"));
        if (roomId.HasValue) SelectRoomCombo(roomId.Value);
        FillRooms();
    }

    private void FillRooms()
    {
        if (Service is null || _binding) return;
        _binding = true;
        try
        {
            roomsGrid.Rows.Clear();
            string term = findRoomTextBox.Text.Trim();
            foreach (var room in _rooms.Where(r => r.Code.Contains(term, StringComparison.OrdinalIgnoreCase)
                || r.Name.Contains(term, StringComparison.OrdinalIgnoreCase)))
            {
                int index = roomsGrid.Rows.Add(room.Code, room.Name, room.Capacity);
                roomsGrid.Rows[index].Tag = room;
            }
            int selected = -1;
            for (int i = 0; i < roomsGrid.Rows.Count; i++)
                if ((roomsGrid.Rows[i].Tag as Room)?.Id == _selectedRoomId) selected = i;
            if (selected < 0 && roomsGrid.Rows.Count > 0) selected = 0;
            _selectedRoomId = selected >= 0 ? (roomsGrid.Rows[selected].Tag as Room)?.Id : null;
            if (selected >= 0) roomsGrid.CurrentCell = roomsGrid.Rows[selected].Cells[0];
            else roomsGrid.ClearSelection();
            editRoomButton.Enabled = _selectedRoomId.HasValue;
            deleteRoomButton.Enabled = _selectedRoomId.HasValue;
        }
        finally { _binding = false; }
        FillDevices();
    }

    private void RoomSelectionChanged()
    {
        if (_binding) return;
        _selectedRoomId = SelectedRoom()?.Id;
        _selectedDeviceId = null;
        editRoomButton.Enabled = _selectedRoomId.HasValue;
        deleteRoomButton.Enabled = _selectedRoomId.HasValue;
        FillDevices();
    }

    private void FillDevices()
    {
        if (Service is null || _binding) return;
        _binding = true;
        try
        {
            equipmentGrid.Rows.Clear();
            string term = findEquipmentTextBox.Text.Trim();
            string status = (filterStatusComboBox.SelectedItem as ComboItem<string>)?.Value ?? "";
            foreach (var device in _devices.Where(d => (!_selectedRoomId.HasValue || d.RoomId == _selectedRoomId)
                && (status.Length == 0 || d.Status == status)
                && (d.Code.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || d.Name.Contains(term, StringComparison.OrdinalIgnoreCase))))
            {
                int index = equipmentGrid.Rows.Add(device.Code, device.Name, UiFormat.DeviceStatus(device.Status));
                equipmentGrid.Rows[index].Tag = device;
            }
            int selected = -1;
            for (int i = 0; i < equipmentGrid.Rows.Count; i++)
                if ((equipmentGrid.Rows[i].Tag as Device)?.Id == _selectedDeviceId) selected = i;
            if (selected < 0 && equipmentGrid.Rows.Count > 0) selected = 0;
            _selectedDeviceId = selected >= 0 ? (equipmentGrid.Rows[selected].Tag as Device)?.Id : null;
            if (selected >= 0) equipmentGrid.CurrentCell = equipmentGrid.Rows[selected].Cells[0];
            else equipmentGrid.ClearSelection();
            editEquipmentButton.Enabled = _selectedDeviceId.HasValue;
            deleteEquipmentButton.Enabled = _selectedDeviceId.HasValue;
        }
        finally { _binding = false; }
        if (!_editingDevice) DisplayDevice(SelectedDevice());
    }

    private void DeviceSelectionChanged()
    {
        if (_binding) return;
        _selectedDeviceId = SelectedDevice()?.Id;
        editEquipmentButton.Enabled = _selectedDeviceId.HasValue;
        deleteEquipmentButton.Enabled = _selectedDeviceId.HasValue;
        if (!_editingDevice) DisplayDevice(SelectedDevice());
    }

    private Room? SelectedRoom() => roomsGrid.CurrentRow?.Tag as Room;
    private Device? SelectedDevice() => equipmentGrid.CurrentRow?.Tag as Device;

    private void EditRoom(Room? room)
    {
        if (Service is null) return;
        using var dialog = new RoomDialog(room);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultRoom is null) return;
        UiAction.Run(this, () =>
        {
            _selectedRoomId = Service.SaveRoom(dialog.ResultRoom);
            RefreshData();
        });
    }

    private void DeleteRoom()
    {
        if (Service is null || SelectedRoom() is not { } room) return;
        if (MessageBox.Show(this, $"Xóa phòng {room.Code}?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        UiAction.Run(this, () =>
        {
            Service.DeleteRoom(room.Id);
            _selectedRoomId = null;
            RefreshData();
        });
    }

    private void BeginDeviceEdit(Device? device)
    {
        _editingDevice = true;
        _editingDeviceId = device?.Id ?? 0;
        DisplayDevice(device);
        if (device is null)
        {
            if (_selectedRoomId.HasValue) SelectRoomCombo(_selectedRoomId.Value);
            SelectStatus("available");
        }
        SetDetailEditing(true);
        equipmentIdTextBox.Focus();
    }

    private void EndDeviceEdit()
    {
        _editingDevice = false;
        _editingDeviceId = 0;
        SetDetailEditing(false);
        DisplayDevice(SelectedDevice());
    }

    private void SaveDevice()
    {
        if (Service is null) return;
        UiAction.Run(this, () =>
        {
            int roomId = (equipmentRoomComboBox.SelectedItem as ComboItem<int>)?.Value ?? 0;
            string status = (equipmentStatusComboBox.SelectedItem as ComboItem<string>)?.Value ?? "";
            var device = new Device(_editingDeviceId, equipmentIdTextBox.Text,
                equipmentNameTextBox.Text, equipmentTypeTextBox.Text, roomId, "", status,
                equipmentNoteTextBox.Text.Trim());
            int savedId = Service.SaveDevice(device);
            _selectedDeviceId = savedId;
            _selectedRoomId = roomId;
            _editingDevice = false;
            SetDetailEditing(false);
            RefreshData();
            ShowScheduleConflicts(savedId);
        });
    }

    private void DeleteDevice()
    {
        if (Service is null || SelectedDevice() is not { } device) return;
        if (MessageBox.Show(this, $"Xóa thiết bị {device.Code}?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        UiAction.Run(this, () =>
        {
            Service.DeleteDevice(device.Id);
            _selectedDeviceId = null;
            RefreshData();
        });
    }

    private void DisplayDevice(Device? device)
    {
        equipmentIdTextBox.Text = device?.Code ?? "";
        equipmentNameTextBox.Text = device?.Name ?? "";
        equipmentTypeTextBox.Text = device?.Category ?? "";
        equipmentNoteTextBox.Text = device?.Notes ?? "";
        equipmentRoomComboBox.SelectedIndex = -1;
        equipmentStatusComboBox.SelectedIndex = -1;
        if (device is not null)
        {
            SelectRoomCombo(device.RoomId);
            SelectStatus(device.Status);
        }
    }

    private void SelectRoomCombo(int id)
    {
        for (int i = 0; i < equipmentRoomComboBox.Items.Count; i++)
            if (equipmentRoomComboBox.Items[i] is ComboItem<int> item && item.Value == id)
                equipmentRoomComboBox.SelectedIndex = i;
    }

    private void SelectStatus(string status)
    {
        for (int i = 0; i < equipmentStatusComboBox.Items.Count; i++)
            if (equipmentStatusComboBox.Items[i] is ComboItem<string> item && item.Value == status)
                equipmentStatusComboBox.SelectedIndex = i;
    }

    private void SetDetailEditing(bool editing)
    {
        equipmentIdTextBox.ReadOnly = !editing;
        equipmentNameTextBox.ReadOnly = !editing;
        equipmentTypeTextBox.ReadOnly = !editing;
        equipmentNoteTextBox.ReadOnly = !editing;
        equipmentRoomComboBox.Enabled = editing;
        equipmentStatusComboBox.Enabled = editing;
        equipmentNoteTextBox.ScrollBars = editing ? ScrollBars.Vertical : ScrollBars.None;
        saveEquipmentButton.Enabled = editing;
        cancelEquipmentButton.Enabled = editing;
    }

    private void ShowScheduleConflicts(int deviceId)
    {
        if (Service is null) return;
        string? code = Service.GetDevices().FirstOrDefault(d => d.Id == deviceId)?.Code;
        int count = Service.GetScheduleConflicts().Count(c => c.DeviceCode == code);
        if (count > 0)
            MessageBox.Show(this, $"Thiết bị này có {count} lịch cần điều chỉnh. " +
                "Mở màn hình Lịch sử dụng phòng để cập nhật.", "Lịch liên quan");
    }

    private void ArrangeLayout()
    {
        int width = ClientSize.Width;
        int height = ClientSize.Height;
        int margin = 28, gap = 16, top = 96;
        int roomWidth = 320, detailsWidth = 246;
        int equipmentWidth = Math.Max(380, width - margin * 2 - gap * 2 - roomWidth - detailsWidth);
        int panelHeight = Math.Max(540, height - top - margin);

        pageTitleLabel.Bounds = new Rectangle(margin, 24, width - margin * 2, 38);
        titleLine.Bounds = new Rectangle(margin, 76, width - margin * 2, 1);
        roomsPanel.Bounds = new Rectangle(margin, top, roomWidth, panelHeight);
        equipmentPanel.Bounds = new Rectangle(margin + roomWidth + gap, top, equipmentWidth, panelHeight);
        detailsPanel.Bounds = new Rectangle(equipmentPanel.Right + gap, top, detailsWidth, panelHeight);

        roomsTitleLabel.Bounds = new Rectangle(16, 16, 172, 30);
        addRoomButton.Bounds = new Rectangle(roomWidth - 126, 14, 110, 34);
        findRoomLabel.Bounds = new Rectangle(16, 59, roomWidth - 32, 20);
        findRoomTextBox.Bounds = new Rectangle(16, 83, roomWidth - 32, 32);
        roomsGrid.Bounds = new Rectangle(16, 128, roomWidth - 32, panelHeight - 128 - 76);
        editRoomButton.Bounds = new Rectangle(16, panelHeight - 54, 102, 36);
        deleteRoomButton.Bounds = new Rectangle(130, panelHeight - 54, 102, 36);

        int equipmentInnerWidth = equipmentWidth - 32;
        int filterWidth = 150;
        int searchWidth = equipmentInnerWidth - filterWidth - 12;
        equipmentTitleLabel.Bounds = new Rectangle(16, 16, equipmentWidth - 160, 30);
        addEquipmentButton.Bounds = new Rectangle(equipmentWidth - 142, 14, 126, 34);
        findEquipmentLabel.Bounds = new Rectangle(16, 59, searchWidth, 20);
        findEquipmentTextBox.Bounds = new Rectangle(16, 83, searchWidth, 32);
        filterStatusLabel.Bounds = new Rectangle(28 + searchWidth, 59, filterWidth, 20);
        filterStatusComboBox.Bounds = new Rectangle(28 + searchWidth, 83, filterWidth, 32);
        equipmentGrid.Bounds = new Rectangle(16, 128, equipmentInnerWidth, panelHeight - 128 - 76);
        editEquipmentButton.Bounds = new Rectangle(16, panelHeight - 54, 102, 36);
        deleteEquipmentButton.Bounds = new Rectangle(130, panelHeight - 54, 102, 36);

        int fieldWidth = detailsWidth - 32;
        detailsTitleLabel.Bounds = new Rectangle(16, 16, fieldWidth, 30);
        int rowGap = 62 + Math.Max(0, panelHeight - 540) / 7;
        var detailLabels = new[] { equipmentIdLabel, equipmentNameLabel, equipmentTypeLabel,
            equipmentRoomLabel, equipmentStatusLabel, equipmentNoteLabel };
        var detailInputs = new Control[] { equipmentIdTextBox, equipmentNameTextBox,
            equipmentTypeTextBox, equipmentRoomComboBox, equipmentStatusComboBox, equipmentNoteTextBox };
        for (int i = 0; i < detailLabels.Length; i++)
        {
            int labelTop = 56 + i * rowGap;
            detailLabels[i].Bounds = new Rectangle(16, labelTop, fieldWidth, 20);
            if (i < detailInputs.Length - 1)
                detailInputs[i].Bounds = new Rectangle(16, labelTop + 21, fieldWidth, 32);
        }
        int noteTop = detailLabels[^1].Top + 21;
        equipmentNoteTextBox.Bounds = new Rectangle(16, noteTop, fieldWidth,
            Math.Min(130, panelHeight - noteTop - 90));
        int buttonWidth = (fieldWidth - 10) / 2;
        saveEquipmentButton.Bounds = new Rectangle(16, panelHeight - 54, buttonWidth, 36);
        cancelEquipmentButton.Bounds = new Rectangle(26 + buttonWidth, panelHeight - 54, buttonWidth, 36);
    }
}
