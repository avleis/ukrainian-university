using System.ComponentModel;

namespace LaboratoryWork11;

partial class BitwiseOperator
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
        label = new System.Windows.Forms.Label();
        checkBox1 = new System.Windows.Forms.CheckBox();
        checkBox2 = new System.Windows.Forms.CheckBox();
        SuspendLayout();
        // 
        // label
        // 
        label.Dock = System.Windows.Forms.DockStyle.Top;
        label.Font = new System.Drawing.Font("Segoe UI", 10F);
        label.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
        label.Location = new System.Drawing.Point(0, 0);
        label.Name = "label";
        label.Size = new System.Drawing.Size(200, 44);
        label.TabIndex = 0;
        label.Text = "Вибери стиль шрифту";
        label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // checkBox1
        // 
        checkBox1.Location = new System.Drawing.Point(46, 57);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new System.Drawing.Size(104, 24);
        checkBox1.TabIndex = 1;
        checkBox1.Text = "Напівжирний";
        checkBox1.UseVisualStyleBackColor = true;
        checkBox1.CheckedChanged += checkBox1_CheckedChanged;
        // 
        // checkBox2
        // 
        checkBox2.Location = new System.Drawing.Point(46, 87);
        checkBox2.Name = "checkBox2";
        checkBox2.Size = new System.Drawing.Size(104, 24);
        checkBox2.TabIndex = 2;
        checkBox2.Text = "Похилий";
        checkBox2.UseVisualStyleBackColor = true;
        checkBox2.CheckedChanged += checkBox2_CheckedChanged;
        // 
        // BitwiseOperator
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(200, 150);
        Controls.Add(checkBox2);
        Controls.Add(checkBox1);
        Controls.Add(label);
        Text = "Побітовий оператор";
        ResumeLayout(false);
    }

    private System.Windows.Forms.CheckBox checkBox2;
    private System.Windows.Forms.CheckBox checkBox1;

    private System.Windows.Forms.Label label;

    #endregion
}