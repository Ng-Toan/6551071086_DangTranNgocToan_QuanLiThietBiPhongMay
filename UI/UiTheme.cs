using System.Drawing;

namespace QuanLiThietBiPhongMay;

internal static class UiTheme
{
    public static readonly Color Background = Color.FromArgb(244, 247, 251);
    public static readonly Color Surface = Color.White;
    public static readonly Color Ink = Color.FromArgb(28, 47, 72);
    public static readonly Color Muted = Color.FromArgb(98, 116, 139);
    public static readonly Color Border = Color.FromArgb(213, 223, 235);
    public static readonly Color Blue = Color.FromArgb(38, 104, 191);
    public static readonly Color Teal = Color.FromArgb(18, 151, 142);
    public static readonly Color Orange = Color.FromArgb(218, 129, 44);
    public static readonly Color Violet = Color.FromArgb(120, 91, 187);
    public static readonly Color Red = Color.FromArgb(181, 74, 80);

    public static void StylePage(UserControl page, Label title, Panel line)
    {
        page.BackColor = Background;
        title.ForeColor = Ink;
        title.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        line.BackColor = Border;
        foreach (Control control in page.Controls)
            if (control is Label label && label != title)
                label.ForeColor = Ink;
    }

    public static void StyleCard(Panel panel, Color accent)
    {
        panel.BorderStyle = BorderStyle.None;
        panel.BackColor = Surface;
        panel.Paint += (_, e) =>
        {
            using var borderPen = new Pen(Border);
            e.Graphics.DrawRectangle(borderPen, 0, 0, panel.Width - 1, panel.Height - 1);
            using var accentBrush = new SolidBrush(accent);
            e.Graphics.FillRectangle(accentBrush, 1, 1, panel.Width - 2, 3);
        };
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Color.FromArgb(229, 235, 243);
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 243, 250);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(237, 243, 250);
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Ink;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(218, 233, 252);
        grid.DefaultCellStyle.SelectionForeColor = Ink;
        grid.DefaultCellStyle.Padding = new Padding(5, 0, 2, 0);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 255);
        grid.AlternatingRowsDefaultCellStyle.ForeColor = Ink;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(218, 233, 252);
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Ink;
        grid.RowTemplate.Height = 42;
        grid.ScrollBars = ScrollBars.Vertical;
    }

    public static void StyleButton(Button button, ButtonTone tone = ButtonTone.Outline)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.Cursor = Cursors.Hand;
        button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        button.UseVisualStyleBackColor = false;
        button.FlatAppearance.BorderSize = tone == ButtonTone.Primary ? 0 : 1;
        button.FlatAppearance.BorderColor = tone == ButtonTone.Danger
            ? Color.FromArgb(235, 203, 205) : Border;
        button.BackColor = tone == ButtonTone.Primary ? Blue : Surface;
        button.ForeColor = tone switch
        {
            ButtonTone.Primary => Color.White,
            ButtonTone.Danger => Red,
            _ => Ink
        };
        button.FlatAppearance.MouseOverBackColor = tone == ButtonTone.Primary
            ? Color.FromArgb(28, 84, 162)
            : tone == ButtonTone.Danger ? Color.FromArgb(255, 242, 243)
            : Color.FromArgb(237, 245, 255);
        button.EnabledChanged += (_, _) => UpdateButtonState(button, tone);
        UpdateButtonState(button, tone);
    }

    private static void UpdateButtonState(Button button, ButtonTone tone)
    {
        if (tone != ButtonTone.Primary) return;
        button.BackColor = button.Enabled ? Blue : Color.FromArgb(225, 233, 243);
        button.ForeColor = button.Enabled ? Color.White : Muted;
    }

    public static void StyleSectionTitle(Label label)
    {
        label.ForeColor = Ink;
        label.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        label.AutoEllipsis = true;
    }

    public static void StyleInputs(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is TextBox textBox)
            {
                textBox.ForeColor = Ink;
                textBox.BackColor = Surface;
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.ForeColor = Ink;
                comboBox.BackColor = Surface;
            }
            else if (control is Label label)
                label.ForeColor = Ink;
            if (control.HasChildren) StyleInputs(control);
        }
    }
}

internal enum ButtonTone { Outline, Primary, Danger }
