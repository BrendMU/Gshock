namespace GShock.Controls
{
    partial class TimeModeControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timeLabel = new Label();
            timer = new System.Windows.Forms.Timer(components);
            dateTimePicker1 = new DateTimePicker();
            SuspendLayout();
            // 
            // timeLabel
            // 
            timeLabel.AutoSize = true;
            timeLabel.Location = new Point(3, 0);
            timeLabel.Name = "timeLabel";
            timeLabel.Size = new Size(54, 15);
            timeLabel.TabIndex = 0;
            timeLabel.Text = "fgdfgdfg";
            timeLabel.Click += timeLabel_Click;
            // 
            // timer
            // 
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(127, 118);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(8, 23);
            dateTimePicker1.TabIndex = 1;
            // 
            // TimeModeControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dateTimePicker1);
            Controls.Add(timeLabel);
            Name = "TimeModeControl";
            Size = new Size(57, 18);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label timeLabel;
        private System.Windows.Forms.Timer timer;
        private DateTimePicker dateTimePicker1;
    }
}
