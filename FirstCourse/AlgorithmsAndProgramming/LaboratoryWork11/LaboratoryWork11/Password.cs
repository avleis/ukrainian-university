namespace LaboratoryWork11;

public partial class Password : Form
{
    public Password()
    {
        InitializeComponent();
    }

    private void button_Click(object sender, EventArgs e)
    {
        label.Text = textBox.Text;
    }
}