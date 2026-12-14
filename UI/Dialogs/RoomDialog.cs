using QuanLiThietBiPhongMay.Models;

namespace QuanLiThietBiPhongMay;

public partial class RoomDialog : Form
{
    private readonly int _roomId;
    public Room? ResultRoom { get; private set; }

    public RoomDialog()
    {
        InitializeComponent();
        Text = "Thêm phòng";
        BackColor = UiTheme.Background;
        UiTheme.StyleInputs(this);
        UiTheme.StyleButton(saveButton, ButtonTone.Primary);
        UiTheme.StyleButton(cancelButton);
        saveButton.Click += SaveButton_Click;
        cancelButton.Click += (_, _) => DialogResult = DialogResult.Cancel;
    }

    public RoomDialog(Room? room) : this()
    {
        _roomId = room?.Id ?? 0;
        if (room is not null)
        {
            Text = "Sửa phòng";
            codeTextBox.Text = room.Code;
            nameTextBox.Text = room.Name;
            capacityInput.Value = room.Capacity;
            locationTextBox.Text = room.Location ?? string.Empty;
            notesTextBox.Text = room.Notes ?? string.Empty;
        }
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(codeTextBox.Text) || string.IsNullOrWhiteSpace(nameTextBox.Text))
        {
            MessageBox.Show(this, "Hãy nhập mã và tên phòng.", "Thiếu thông tin");
            return;
        }
        ResultRoom = new Room(_roomId, codeTextBox.Text, nameTextBox.Text,
            (int)capacityInput.Value, locationTextBox.Text.Trim(), notesTextBox.Text.Trim());
        DialogResult = DialogResult.OK;
    }
}
