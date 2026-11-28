using System.ComponentModel;

namespace LaboratoryWork11;

partial class DatePicker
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
        dateTimePicker = new System.Windows.Forms.DateTimePicker();
        label = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // button
        // 
        button.Location = new System.Drawing.Point(65, 20);
        button.Name = "button";
        button.Size = new System.Drawing.Size(100, 25);
        button.TabIndex = 0;
        button.Text = "Вибрати дату:";
        button.UseVisualStyleBackColor = true;
        button.Click += button_Click;
        // 
        // dateTimePicker
        // 
        dateTimePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        dateTimePicker.Location = new System.Drawing.Point(16, 145);
        dateTimePicker.Name = "dateTimePicker";
        dateTimePicker.Size = new System.Drawing.Size(200, 23);
        dateTimePicker.TabIndex = 1;
        dateTimePicker.Format = DateTimePickerFormat.Custom;
        dateTimePicker.CustomFormat = "ddd, dd MMM, yyyy";
        dateTimePicker.ValueChanged += dateTimePicker_ValueChanged;
        // 
        // label
        // 
        label.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
        label.Location = new System.Drawing.Point(50, 75);
        label.Name = "label";
        label.Size = new System.Drawing.Size(130, 30);
        label.TabIndex = 2;
        label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // DatePicker
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(230, 180);
        Controls.Add(label);
        Controls.Add(dateTimePicker);
        Controls.Add(button);
        Text = "Засіб вибору дати";
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label;

    private System.Windows.Forms.DateTimePicker dateTimePicker;

    private System.Windows.Forms.Button button;

    #endregion
}