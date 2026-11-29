namespace LaboratoryWork11;

public partial class FontToggleCheckBox : Form
{
    public FontToggleCheckBox()
    {
        InitializeComponent();
    }

    private void checkBox_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBox.Checked)
        {
            label.Font = new Font("Segoe UI", 10.0F, FontStyle.Bold);
        }
        else
        {
            label.Font = new Font("Segoe UI", 10.0F,FontStyle.Regular);
        }
    }
}