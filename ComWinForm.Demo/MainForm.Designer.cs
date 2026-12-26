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
            rtbCom11 = new RichTextBox();
            rtbCom22 = new RichTextBox();
            rtbCom33 = new RichTextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel3 = new Panel();
            btnClear33 = new Button();
            labDevice33 = new Label();
            panel1 = new Panel();
            btnClear11 = new Button();
            labDevice11 = new Label();
            panel2 = new Panel();
            btnClear22 = new Button();
            labDevice22 = new Label();
            tableLayoutPanel1.SuspendLayout();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnOpenComWinForm
            // 
            tableLayoutPanel1.SetColumnSpan(btnOpenComWinForm, 2);
            btnOpenComWinForm.Cursor = Cursors.Hand;
            btnOpenComWinForm.Location = new Point(9, 9);
            btnOpenComWinForm.Name = "btnOpenComWinForm";
            btnOpenComWinForm.Size = new Size(186, 35);
            btnOpenComWinForm.TabIndex = 0;
            btnOpenComWinForm.Text = "Open COM Communication";
            btnOpenComWinForm.UseVisualStyleBackColor = true;
            btnOpenComWinForm.Click += BtnOpenComWinForm_Click;
            // 
            // rtbCom11
            // 
            rtbCom11.BackColor = Color.FromArgb(255, 255, 192);
            rtbCom11.DetectUrls = false;
            rtbCom11.Dock = DockStyle.Fill;
            rtbCom11.Location = new Point(6, 31);
            rtbCom11.Name = "rtbCom11";
            rtbCom11.Size = new Size(252, 294);
            rtbCom11.TabIndex = 1;
            rtbCom11.Text = "";
            // 
            // rtbCom22
            // 
            rtbCom22.BackColor = Color.FromArgb(192, 255, 255);
            rtbCom22.DetectUrls = false;
            rtbCom22.Dock = DockStyle.Fill;
            rtbCom22.Location = new Point(6, 31);
            rtbCom22.Name = "rtbCom22";
            rtbCom22.Size = new Size(252, 294);
            rtbCom22.TabIndex = 2;
            rtbCom22.Text = "";
            // 
            // rtbCom33
            // 
            rtbCom33.BackColor = Color.FromArgb(192, 192, 255);
            rtbCom33.DetectUrls = false;
            rtbCom33.Dock = DockStyle.Fill;
            rtbCom33.Location = new Point(6, 31);
            rtbCom33.Name = "rtbCom33";
            rtbCom33.Size = new Size(263, 294);
            rtbCom33.TabIndex = 3;
            rtbCom33.Text = "";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tableLayoutPanel1.Controls.Add(panel3, 2, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 1);
            tableLayoutPanel1.Controls.Add(panel2, 1, 1);
            tableLayoutPanel1.Controls.Add(btnOpenComWinForm, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(6);
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(833, 399);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Control;
            panel3.Controls.Add(rtbCom33);
            panel3.Controls.Add(btnClear33);
            panel3.Controls.Add(labDevice33);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(549, 59);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(6);
            panel3.Size = new Size(275, 331);
            panel3.TabIndex = 7;
            // 
            // btnClear33
            // 
            btnClear33.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear33.Cursor = Cursors.Hand;
            btnClear33.Location = new Point(208, 4);
            btnClear33.Name = "btnClear33";
            btnClear33.Size = new Size(61, 26);
            btnClear33.TabIndex = 4;
            btnClear33.Text = "Clear";
            btnClear33.UseVisualStyleBackColor = true;
            btnClear33.Click += BtnClear11_Click;
            // 
            // labDevice33
            // 
            labDevice33.Dock = DockStyle.Top;
            labDevice33.Location = new Point(6, 6);
            labDevice33.Name = "labDevice33";
            labDevice33.Padding = new Padding(6, 0, 0, 0);
            labDevice33.Size = new Size(263, 25);
            labDevice33.TabIndex = 6;
            labDevice33.Text = "label3";
            labDevice33.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(rtbCom11);
            panel1.Controls.Add(btnClear11);
            panel1.Controls.Add(labDevice11);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(9, 59);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(6);
            panel1.Size = new Size(264, 331);
            panel1.TabIndex = 5;
            // 
            // btnClear11
            // 
            btnClear11.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear11.Cursor = Cursors.Hand;
            btnClear11.Location = new Point(196, 4);
            btnClear11.Name = "btnClear11";
            btnClear11.Size = new Size(61, 26);
            btnClear11.TabIndex = 3;
            btnClear11.Text = "Clear";
            btnClear11.UseVisualStyleBackColor = true;
            btnClear11.Click += BtnClear11_Click;
            // 
            // labDevice11
            // 
            labDevice11.Dock = DockStyle.Top;
            labDevice11.Location = new Point(6, 6);
            labDevice11.Name = "labDevice11";
            labDevice11.Padding = new Padding(6, 0, 0, 0);
            labDevice11.Size = new Size(252, 25);
            labDevice11.TabIndex = 5;
            labDevice11.Text = "label1";
            labDevice11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(rtbCom22);
            panel2.Controls.Add(btnClear22);
            panel2.Controls.Add(labDevice22);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(279, 59);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(6);
            panel2.Size = new Size(264, 331);
            panel2.TabIndex = 6;
            // 
            // btnClear22
            // 
            btnClear22.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear22.Cursor = Cursors.Hand;
            btnClear22.Location = new Point(196, 4);
            btnClear22.Name = "btnClear22";
            btnClear22.Size = new Size(61, 26);
            btnClear22.TabIndex = 4;
            btnClear22.Text = "Clear";
            btnClear22.UseVisualStyleBackColor = true;
            btnClear22.Click += BtnClear11_Click;
            // 
            // labDevice22
            // 
            labDevice22.Dock = DockStyle.Top;
            labDevice22.Location = new Point(6, 6);
            labDevice22.Name = "labDevice22";
            labDevice22.Padding = new Padding(6, 0, 0, 0);
            labDevice22.Size = new Size(252, 25);
            labDevice22.TabIndex = 6;
            labDevice22.Text = "label2";
            labDevice22.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(833, 399);
            Controls.Add(tableLayoutPanel1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main Application to Call ComPort";
            tableLayoutPanel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnOpenComWinForm;
        private RichTextBox rtbCom11;
        private RichTextBox rtbCom22;
        private RichTextBox rtbCom33;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel3;
        private Panel panel1;
        private Panel panel2;
        private Button btnClear33;
        private Button btnClear11;
        private Button btnClear22;
        private Label labDevice33;
        private Label labDevice11;
        private Label labDevice22;
    }
}
