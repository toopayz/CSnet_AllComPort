namespace CoreCOM.WinForm.Controls
{
    partial class ComPortSettingsView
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
            chkSimpleView = new CheckBox();
            pnlSettingsHost = new Panel();
            tlpMain = new TableLayoutPanel();
            tlpMain.SuspendLayout();
            SuspendLayout();
            // 
            // chkSimpleView
            // 
            chkSimpleView.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkSimpleView.AutoSize = true;
            chkSimpleView.CheckAlign = ContentAlignment.MiddleRight;
            chkSimpleView.Checked = true;
            chkSimpleView.CheckState = CheckState.Checked;
            chkSimpleView.Cursor = Cursors.Hand;
            chkSimpleView.Location = new Point(522, 8);
            chkSimpleView.Name = "chkSimpleView";
            chkSimpleView.Size = new Size(90, 19);
            chkSimpleView.TabIndex = 18;
            chkSimpleView.Text = "Simple View";
            chkSimpleView.TextAlign = ContentAlignment.MiddleRight;
            chkSimpleView.UseVisualStyleBackColor = true;
            // 
            // pnlSettingsHost
            // 
            pnlSettingsHost.Dock = DockStyle.Fill;
            pnlSettingsHost.Location = new Point(8, 38);
            pnlSettingsHost.Name = "pnlSettingsHost";
            pnlSettingsHost.Size = new Size(604, 426);
            pnlSettingsHost.TabIndex = 19;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlSettingsHost, 0, 1);
            tlpMain.Controls.Add(chkSimpleView, 0, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(5);
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(620, 472);
            tlpMain.TabIndex = 20;
            // 
            // ComPortSettingsView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(tlpMain);
            Name = "ComPortSettingsView";
            Size = new Size(620, 472);
            tlpMain.ResumeLayout(false);
            tlpMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private CheckBox chkSimpleView;
        private Panel pnlSettingsHost;
        private TableLayoutPanel tlpMain;
    }
}
