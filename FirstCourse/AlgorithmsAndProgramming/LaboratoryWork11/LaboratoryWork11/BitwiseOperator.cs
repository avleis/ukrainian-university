namespace LaboratoryWork11;

public partial class BitwiseOperator : Form
{
    public BitwiseOperator()
    {
        InitializeComponent();
    }
    
    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {
       label.Font = new Font("Segoe UI", 10.0F, label.Font.Style ^ FontStyle.Bold);
    }
    
    private void checkBox2_CheckedChanged(object sender, EventArgs e)
    {
        label.Font = new Font("Segoe UI", 10.0F, label.Font.Style ^ FontStyle.Italic);
    }
}