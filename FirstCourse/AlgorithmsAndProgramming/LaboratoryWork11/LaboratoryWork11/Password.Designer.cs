using System.ComponentModel;

namespace LaboratoryWork11;

partial class Password
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
        label = new System.Windows.Forms.Label();
        textBox = new System.Windows.Forms.TextBox();
        SuspendLayout();
        // 
        // button
        // 
        button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        button.Location = new System.Drawing.Point(50, 41);
        button.Name = "button";
        button.Size = new System.Drawing.Size(100, 23);
        button.TabIndex = 0;
        button.Text = "Покажи паспорт";
        button.UseVisualStyleBackColor = true;
        button.Click += button_Click;
        // 
        // label
        // 
        label.Dock = System.Windows.Forms.DockStyle.Bottom;
        label.Location = new System.Drawing.Point(0, 77);
        label.Name = "label";
        label.Size = new System.Drawing.Size(200, 73);
        label.TabIndex = 1;
        label.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        // 
        // textBox
        // 
        textBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        textBox.Location = new System.Drawing.Point(50, 12);
        textBox.Name = "textBox";
        textBox.Size = new System.Drawing.Size(100, 23);
        
        textBox.Text = null; 
        textBox.TabIndex = 0;
        textBox.PasswordChar = '*';
        textBox.Font = new Font("Courier New", 10.0F);
        // 
        // Password
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(200, 150);
        Controls.Add(textBox);
        Controls.Add(label);
        Controls.Add(button);
        Text = "Введи пароль";
        ResumeLayout(false);
        PerformLayout();
    }
    
    private System.Windows.Forms.TextBox textBox;

    private System.Windows.Forms.Button button;
    private System.Windows.Forms.Label label;

    #endregion
}