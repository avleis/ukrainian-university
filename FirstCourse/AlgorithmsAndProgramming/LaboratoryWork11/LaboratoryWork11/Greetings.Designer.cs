namespace LaboratoryWork11;

partial class Greetings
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
        label = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // button
        // 
        button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        button.Location = new System.Drawing.Point(50, 60);
        button.Name = "button";
        button.Size = new System.Drawing.Size(100, 25);
        button.TabIndex = 1;
        button.Text = "Натисни мене";
        button.UseVisualStyleBackColor = true;
        button.Click += button_Click;
        // 
        // label
        // 
        label.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        label.Location = new System.Drawing.Point(35, 25);
        label.Name = "label";
        label.Size = new System.Drawing.Size(130, 20);
        label.TabIndex = 2;
        label.Text = "Microsoft Visual C# 11";
        label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        button.MouseHover += mouse_Hover;
        // 
        // Greetings
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(200, 150);
        Controls.Add(label);
        Controls.Add(button);
        Text = "Привітання";
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label;

    private System.Windows.Forms.Button button;

    #endregion
}