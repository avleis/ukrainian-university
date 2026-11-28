namespace LaboratoryWork11;

public partial class Radical : Form
{
    public Radical()
    {
        InitializeComponent();
        textBox.Clear();
        textBox.TabIndex = 0;
    }

    private void button_Click(object sender, EventArgs e)
    {
        if (!double.TryParse(textBox.Text, out double x))
        {
            if (x < 0)
            {
                label.ForeColor = Color.Red;
                label.Text = "Слід вводити числа";
                return;
            }
        }

        var y = Math.Sqrt(x);
        label.ForeColor = Color.Black;
        label.Text = $"Корінь із {x} дорівнює {y:F3}";
    }
}