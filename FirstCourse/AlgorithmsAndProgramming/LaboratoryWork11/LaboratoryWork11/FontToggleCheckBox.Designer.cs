using System.ComponentModel;

namespace LaboratoryWork11;

partial class FontToggleCheckBox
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
        checkBox = new System.Windows.Forms.CheckBox();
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
        label.Font = new Font("Segoe UI", 10.0F, FontStyle.Regular);
        // 
        // checkBox
        // 
        checkBox.Location = new System.Drawing.Point(46, 57);
        checkBox.Name = "checkBox";
        checkBox.Size = new System.Drawing.Size(104, 24);
        checkBox.TabIndex = 1;
        checkBox.Text = "Напівжирний";
        checkBox.UseVisualStyleBackColor = true;
        checkBox.CheckedChanged += checkBox_CheckedChanged;
        // 
        // FontToggleCheckBox
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(200, 150);
        Controls.Add(checkBox);
        Controls.Add(label);
        Text = "Прапорець CheckBox";
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label;
    private System.Windows.Forms.CheckBox checkBox;

    #endregion
}