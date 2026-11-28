namespace LaboratoryWork11;

public partial class Password : Form
{
    public Password()
    {
        InitializeComponent();

        textBox.Clear();
        textBox.PasswordChar = '*';
        textBox.Font = new Font("Courier New", 10.0F);
        label.Text = string.Empty;
        label.Font = new Font("Courier New", 10.0F);

        textBox.TabIndex = 0;
        button.TabIndex = 1;
    }

    private void button_Click(object sender, EventArgs e)
    {
        label.Text = textBox.Text;
    }
}