namespace GShock
{
    partial class btnClickThis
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
            testLabel = new Label();
            SuspendLayout();
            // 
            // testLabel
            // 
            testLabel.AutoSize = true;
            testLabel.Location = new Point(385, 182);
            testLabel.Name = "testLabel";
            testLabel.Size = new Size(38, 15);
            testLabel.TabIndex = 0;
            testLabel.Text = "label1";
            // 
            // btnClickThis
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(testLabel);
            Name = "btnClickThis";
            Text = "GShock";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label testLabel;
    }
}
