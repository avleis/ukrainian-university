namespace LaboratoryWork11;

public partial class MyFirstForm : Form
{
    public MyFirstForm()
    {
        InitializeComponent();
    }

    private void button_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Привіт світ!");
    }
}