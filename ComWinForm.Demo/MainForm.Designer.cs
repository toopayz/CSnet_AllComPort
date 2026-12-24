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
            rtbComAAA = new RichTextBox();
            rtbComBBB = new RichTextBox();
            rtbComCCC = new RichTextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // btnOpenComWinForm
            // 
            tableLayoutPanel1.SetColumnSpan(btnOpenComWinForm, 2);
            btnOpenComWinForm.Cursor = Cursors.Hand;
            btnOpenComWinForm.Location = new Point(9, 9);
            btnOpenComWinForm.Name = "btnOpenComWinForm";
            btnOpenComWinForm.Size = new Size(197, 35);
            btnOpenComWinForm.TabIndex = 0;
            btnOpenComWinForm.Text = "Open COM Communication";
            btnOpenComWinForm.UseVisualStyleBackColor = true;
            btnOpenComWinForm.Click += BtnOpenComWinForm_Click;
            // 
            // rtbComAAA
            // 
            rtbComAAA.Dock = DockStyle.Fill;
            rtbComAAA.Location = new Point(6, 6);
            rtbComAAA.Name = "rtbComAAA";
            rtbComAAA.Size = new Size(252, 319);
            rtbComAAA.TabIndex = 1;
            rtbComAAA.Text = "";
            // 
            // rtbComBBB
            // 
            rtbComBBB.Dock = DockStyle.Fill;
            rtbComBBB.Location = new Point(6, 6);
            rtbComBBB.Name = "rtbComBBB";
            rtbComBBB.Size = new Size(252, 319);
            rtbComBBB.TabIndex = 2;
            rtbComBBB.Text = "";
            // 
            // rtbComCCC
            // 
            rtbComCCC.Dock = DockStyle.Fill;
            rtbComCCC.Location = new Point(6, 6);
            rtbComCCC.Name = "rtbComCCC";
            rtbComCCC.Size = new Size(263, 319);
            rtbComCCC.TabIndex = 3;
            rtbComCCC.Text = "";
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
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(rtbComAAA);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(9, 59);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(6);
            panel1.Size = new Size(264, 331);
            panel1.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(rtbComBBB);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(279, 59);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(6);
            panel2.Size = new Size(264, 331);
            panel2.TabIndex = 6;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Control;
            panel3.Controls.Add(rtbComCCC);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(549, 59);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(6);
            panel3.Size = new Size(275, 331);
            panel3.TabIndex = 7;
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
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnOpenComWinForm;
        private RichTextBox rtbComAAA;
        private RichTextBox rtbComBBB;
        private RichTextBox rtbComCCC;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel3;
        private Panel panel1;
        private Panel panel2;
    }
}
