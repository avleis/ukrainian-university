namespace LaboratoryWork11;

partial class MyFirstForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        button = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // button
        // 
        button.Location = new System.Drawing.Point(331, 178);
        button.Name = "button";
        button.Size = new System.Drawing.Size(104, 23);
        button.TabIndex = 1;
        button.Text = "Натисни мене";
        button.UseVisualStyleBackColor = true;
        button.Click += button_Click;
        // 
        // MyFirstForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(button);
        Text = "Label";
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button button;

    #endregion
}