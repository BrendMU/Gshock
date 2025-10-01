using GShock.Controls;

namespace GShock
{
    partial class GShock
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            clockLayout = new TableLayoutPanel();
            label2 = new Label();
            timeModeControl1 = new TimeModeControl();
            label1 = new Label();
            clockLayout.SuspendLayout();
            SuspendLayout();
            // 
            // clockLayout
            // 
            clockLayout.ColumnCount = 3;
            clockLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            clockLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            clockLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            clockLayout.Controls.Add(label2, 0, 0);
            clockLayout.Controls.Add(timeModeControl1, 1, 0);
            clockLayout.Location = new Point(299, 202);
            clockLayout.Name = "clockLayout";
            clockLayout.RowCount = 3;
            clockLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            clockLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            clockLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            clockLayout.Size = new Size(200, 100);
            clockLayout.TabIndex = 0;
            clockLayout.Paint += clockLayout_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(30, 20);
            label2.TabIndex = 0;
            label2.Text = "label2";
            // 
            // timeModeControl1
            // 
            timeModeControl1.DisplayedHours = 0;
            timeModeControl1.DisplayedMinutes = 0;
            timeModeControl1.DisplayedSeconds = 30;
            timeModeControl1.Dock = DockStyle.Fill;
            timeModeControl1.Location = new Point(39, 3);
            timeModeControl1.Name = "timeModeControl1";
            timeModeControl1.Size = new Size(118, 14);
            timeModeControl1.TabIndex = 1;
            timeModeControl1.Load += timeModeControl1_Load;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(134, 287);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 1;
            // 
            // GShock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(clockLayout);
            Name = "GShock";
            Text = "GShock";
            clockLayout.ResumeLayout(false);
            clockLayout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel clockLayout;
        private Label label1;
        private Label label2;
        private TimeModeControl timeModeControl1;
    }
}
