namespace LaboratoryWork11;

public partial class Greetings : Form
{
    public Greetings()
    {
        InitializeComponent();
    }

    private void button_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Привіт світ!");
    }

    private void mouse_Hover(object sender, EventArgs e)
    {
        MessageBox.Show("Подія Hover!");
    }
}