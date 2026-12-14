#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace QuanLiThietBiPhongMay;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel headerPanel = null!;
    private Label brandLabel = null!;
    private Panel headerLine = null!;
    private Panel sidebarPanel = null!;
    private Panel sidebarLine = null!;
    private Button overviewButton = null!;
    private Button equipmentButton = null!;
    private Button repairsButton = null!;
    private Button schedulesButton = null!;
    private Panel contentPanel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        headerPanel = new Panel();
        brandLabel = new Label();
        headerLine = new Panel();
        sidebarPanel = new Panel();
        overviewButton = new Button();
        equipmentButton = new Button();
        repairsButton = new Button();
        schedulesButton = new Button();
        sidebarLine = new Panel();
        contentPanel = new Panel();
        headerPanel.SuspendLayout();
        sidebarPanel.SuspendLayout();
        SuspendLayout();
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.White;
        headerPanel.Controls.Add(brandLabel);
        headerPanel.Controls.Add(headerLine);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(1280, 56);
        headerPanel.TabIndex = 0;
        // 
        // brandLabel
        // 
        brandLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        brandLabel.Location = new Point(22, 14);
        brandLabel.Name = "brandLabel";
        brandLabel.Size = new Size(250, 30);
        brandLabel.TabIndex = 0;
        brandLabel.Text = "LAB MANAGER";
        brandLabel.UseMnemonic = false;
        // 
        // headerLine
        // 
        headerLine.BackColor = Color.FromArgb(165, 165, 165);
        headerLine.Dock = DockStyle.Bottom;
        headerLine.Location = new Point(0, 55);
        headerLine.Name = "headerLine";
        headerLine.Size = new Size(1280, 1);
        headerLine.TabIndex = 1;
        // 
        // sidebarPanel
        // 
        sidebarPanel.BackColor = Color.White;
        sidebarPanel.Controls.Add(overviewButton);
        sidebarPanel.Controls.Add(equipmentButton);
        sidebarPanel.Controls.Add(repairsButton);
        sidebarPanel.Controls.Add(schedulesButton);
        sidebarPanel.Controls.Add(sidebarLine);
        sidebarPanel.Dock = DockStyle.Left;
        sidebarPanel.Location = new Point(0, 56);
        sidebarPanel.Name = "sidebarPanel";
        sidebarPanel.Size = new Size(208, 664);
        sidebarPanel.TabIndex = 1;
        // 
        // overviewButton
        // 
        overviewButton.BackColor = Color.FromArgb(232, 232, 232);
        overviewButton.FlatAppearance.BorderSize = 0;
        overviewButton.FlatStyle = FlatStyle.Flat;
        overviewButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        overviewButton.Location = new Point(12, 34);
        overviewButton.Name = "overviewButton";
        overviewButton.Padding = new Padding(12, 0, 0, 0);
        overviewButton.Size = new Size(184, 42);
        overviewButton.TabIndex = 0;
        overviewButton.Text = "Tổng quan";
        overviewButton.TextAlign = ContentAlignment.MiddleLeft;
        overviewButton.UseMnemonic = false;
        overviewButton.UseVisualStyleBackColor = false;
        overviewButton.Click += overviewButton_Click;
        // 
        // equipmentButton
        // 
        equipmentButton.BackColor = Color.White;
        equipmentButton.FlatAppearance.BorderSize = 0;
        equipmentButton.FlatStyle = FlatStyle.Flat;
        equipmentButton.Location = new Point(12, 89);
        equipmentButton.Name = "equipmentButton";
        equipmentButton.Padding = new Padding(12, 0, 0, 0);
        equipmentButton.Size = new Size(184, 42);
        equipmentButton.TabIndex = 1;
        equipmentButton.Text = "Phòng & thiết bị";
        equipmentButton.TextAlign = ContentAlignment.MiddleLeft;
        equipmentButton.UseMnemonic = false;
        equipmentButton.UseVisualStyleBackColor = false;
        equipmentButton.Click += equipmentButton_Click;
        // 
        // repairsButton
        // 
        repairsButton.BackColor = Color.White;
        repairsButton.FlatAppearance.BorderSize = 0;
        repairsButton.FlatStyle = FlatStyle.Flat;
        repairsButton.Location = new Point(12, 144);
        repairsButton.Name = "repairsButton";
        repairsButton.Padding = new Padding(12, 0, 0, 0);
        repairsButton.Size = new Size(184, 42);
        repairsButton.TabIndex = 2;
        repairsButton.Text = "Báo hỏng / Sửa chữa";
        repairsButton.TextAlign = ContentAlignment.MiddleLeft;
        repairsButton.UseMnemonic = false;
        repairsButton.UseVisualStyleBackColor = false;
        repairsButton.Click += repairsButton_Click;
        // 
        // schedulesButton
        // 
        schedulesButton.BackColor = Color.White;
        schedulesButton.FlatAppearance.BorderSize = 0;
        schedulesButton.FlatStyle = FlatStyle.Flat;
        schedulesButton.Location = new Point(12, 199);
        schedulesButton.Name = "schedulesButton";
        schedulesButton.Padding = new Padding(12, 0, 0, 0);
        schedulesButton.Size = new Size(184, 42);
        schedulesButton.TabIndex = 3;
        schedulesButton.Text = "Lịch sử dụng phòng";
        schedulesButton.TextAlign = ContentAlignment.MiddleLeft;
        schedulesButton.UseMnemonic = false;
        schedulesButton.UseVisualStyleBackColor = false;
        schedulesButton.Click += schedulesButton_Click;
        // 
        // sidebarLine
        // 
        sidebarLine.BackColor = Color.FromArgb(165, 165, 165);
        sidebarLine.Dock = DockStyle.Right;
        sidebarLine.Location = new Point(207, 0);
        sidebarLine.Name = "sidebarLine";
        sidebarLine.Size = new Size(1, 664);
        sidebarLine.TabIndex = 4;
        // 
        // contentPanel
        // 
        contentPanel.BackColor = Color.White;
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Location = new Point(208, 56);
        contentPanel.Name = "contentPanel";
        contentPanel.Size = new Size(1072, 664);
        contentPanel.TabIndex = 2;
        contentPanel.Paint += contentPanel_Paint;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1280, 720);
        Controls.Add(contentPanel);
        Controls.Add(sidebarPanel);
        Controls.Add(headerPanel);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Lab Manager - Quản lý thiết bị phòng máy";
        headerPanel.ResumeLayout(false);
        sidebarPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
