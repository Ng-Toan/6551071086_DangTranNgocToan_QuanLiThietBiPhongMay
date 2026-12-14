#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace QuanLiThietBiPhongMay;

partial class RoomDialog
{
    private System.ComponentModel.IContainer? components = null;
    private Label codeLabel = null!;
    private Label nameLabel = null!;
    private Label capacityLabel = null!;
    private Label locationLabel = null!;
    private Label notesLabel = null!;
    private TextBox codeTextBox = null!;
    private TextBox nameTextBox = null!;
    private NumericUpDown capacityInput = null!;
    private TextBox locationTextBox = null!;
    private TextBox notesTextBox = null!;
    private Button saveButton = null!;
    private Button cancelButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        codeLabel = new Label();
        nameLabel = new Label();
        capacityLabel = new Label();
        locationLabel = new Label();
        notesLabel = new Label();
        codeTextBox = new TextBox();
        nameTextBox = new TextBox();
        capacityInput = new NumericUpDown();
        locationTextBox = new TextBox();
        notesTextBox = new TextBox();
        saveButton = new Button();
        cancelButton = new Button();
        ((System.ComponentModel.ISupportInitialize)capacityInput).BeginInit();
        SuspendLayout();
        codeLabel.Text = "Mã phòng";
        codeLabel.Name = "codeLabel";
        codeLabel.Location = new Point(18, 18);
        codeLabel.Size = new Size(110, 26);
        nameLabel.Text = "Tên phòng";
        nameLabel.Name = "nameLabel";
        nameLabel.Location = new Point(18, 70);
        nameLabel.Size = new Size(110, 26);
        capacityLabel.Text = "Sức chứa";
        capacityLabel.Name = "capacityLabel";
        capacityLabel.Location = new Point(18, 122);
        capacityLabel.Size = new Size(110, 26);
        locationLabel.Text = "Vị trí";
        locationLabel.Name = "locationLabel";
        locationLabel.Location = new Point(18, 174);
        locationLabel.Size = new Size(110, 26);
        notesLabel.Text = "Ghi chú";
        notesLabel.Name = "notesLabel";
        notesLabel.Location = new Point(18, 226);
        notesLabel.Size = new Size(110, 26);
        codeTextBox.Location = new Point(132, 18);
        codeTextBox.Name = "codeTextBox";
        codeTextBox.Size = new Size(256, 30);
        nameTextBox.Location = new Point(132, 70);
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new Size(256, 30);
        capacityInput.Location = new Point(132, 122);
        capacityInput.Name = "capacityInput";
        capacityInput.Size = new Size(256, 30);
        capacityInput.Minimum = 1;
        capacityInput.Maximum = 100000;
        capacityInput.Value = 40;
        locationTextBox.Location = new Point(132, 174);
        locationTextBox.Name = "locationTextBox";
        locationTextBox.Size = new Size(256, 30);
        notesTextBox.Location = new Point(132, 226);
        notesTextBox.Name = "notesTextBox";
        notesTextBox.Size = new Size(256, 30);
        saveButton.Location = new Point(218, 282);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(80, 32);
        saveButton.Text = "Lưu";
        cancelButton.Location = new Point(308, 282);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(80, 32);
        cancelButton.Text = "Hủy";
        Controls.Add(codeLabel);
        Controls.Add(nameLabel);
        Controls.Add(capacityLabel);
        Controls.Add(locationLabel);
        Controls.Add(notesLabel);
        Controls.Add(codeTextBox);
        Controls.Add(nameTextBox);
        Controls.Add(capacityInput);
        Controls.Add(locationTextBox);
        Controls.Add(notesTextBox);
        Controls.Add(saveButton);
        Controls.Add(cancelButton);
        AcceptButton = saveButton;
        CancelButton = cancelButton;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(405, 332);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RoomDialog";
        StartPosition = FormStartPosition.CenterParent;
        ((System.ComponentModel.ISupportInitialize)capacityInput).EndInit();
        ResumeLayout(false);
    }

}
