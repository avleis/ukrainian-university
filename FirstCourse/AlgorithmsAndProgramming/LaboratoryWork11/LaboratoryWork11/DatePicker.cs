using System.Globalization;

namespace LaboratoryWork11;

public partial class DatePicker : Form
{
    public DatePicker()
    {
        InitializeComponent();
        label.Text = string.Format("Сьогодні: {0}", dateTimePicker.Text);
    }

    private void button_Click(object sender, EventArgs e)
    {
        dateTimePicker.Focus();
        SendKeys.Send("{F4}");
    }

    private void dateTimePicker_ValueChanged(object sender, EventArgs e)
    {
        label.Text = string.Format("Обрана дата: {0}", dateTimePicker.Text);
    }
}