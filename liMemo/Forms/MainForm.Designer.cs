namespace liMemo.Forms
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox = new Controls.CustomTextBox();
            SuspendLayout();
            // 
            // textBox
            // 
            textBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox.BorderStyle = BorderStyle.None;
            textBox.Font = new Font("Yu Gothic UI", 11F);
            textBox.Location = new Point(10, 6);
            textBox.Name = "textBox";
            textBox.Size = new Size(760, 30);
            textBox.TabIndex = 0;
            textBox.KeyDown += textBox_KeyDown;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.Window;
            ClientSize = new Size(778, 44);
            Controls.Add(textBox);
            MaximizeBox = false;
            MaximumSize = new Size(8000, 100);
            MinimizeBox = false;
            MinimumSize = new Size(400, 100);
            Name = "MainForm";
            ShowIcon = false;
            Text = "liMemo";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controls.CustomTextBox textBox;
    }
}