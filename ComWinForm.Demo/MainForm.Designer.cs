namespace ComWinForm.Demo
{
    partial class MainForm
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
            btnOpenComWinForm = new Button();
            richTextBox1 = new RichTextBox();
            SuspendLayout();
            // 
            // btnOpenComWinForm
            // 
            btnOpenComWinForm.AutoSize = true;
            btnOpenComWinForm.Cursor = Cursors.Hand;
            btnOpenComWinForm.Location = new Point(24, 12);
            btnOpenComWinForm.Name = "btnOpenComWinForm";
            btnOpenComWinForm.Size = new Size(167, 25);
            btnOpenComWinForm.TabIndex = 0;
            btnOpenComWinForm.Text = "Open COM Communication";
            btnOpenComWinForm.UseVisualStyleBackColor = true;
            btnOpenComWinForm.Click += btnOpenComWinForm_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(24, 56);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(252, 362);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(986, 476);
            Controls.Add(richTextBox1);
            Controls.Add(btnOpenComWinForm);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main Application to Call ComPort";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnOpenComWinForm;
        private RichTextBox richTextBox1;
    }
}
