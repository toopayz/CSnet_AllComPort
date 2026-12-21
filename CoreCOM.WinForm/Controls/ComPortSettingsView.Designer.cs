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
            btnApplySettings = new Button();
            panel1 = new Panel();
            tlpMain.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // chkSimpleView
            // 
            chkSimpleView.AutoSize = true;
            chkSimpleView.CheckAlign = ContentAlignment.MiddleRight;
            chkSimpleView.Checked = true;
            chkSimpleView.CheckState = CheckState.Checked;
            chkSimpleView.Cursor = Cursors.Hand;
            chkSimpleView.Dock = DockStyle.Right;
            chkSimpleView.Location = new Point(514, 6);
            chkSimpleView.Name = "chkSimpleView";
            chkSimpleView.Size = new Size(90, 28);
            chkSimpleView.TabIndex = 18;
            chkSimpleView.Text = "Simple View";
            chkSimpleView.TextAlign = ContentAlignment.MiddleRight;
            chkSimpleView.UseVisualStyleBackColor = true;
            // 
            // pnlSettingsHost
            // 
            pnlSettingsHost.Dock = DockStyle.Fill;
            pnlSettingsHost.Location = new Point(8, 48);
            pnlSettingsHost.Name = "pnlSettingsHost";
            pnlSettingsHost.Size = new Size(604, 416);
            pnlSettingsHost.TabIndex = 19;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(panel1, 0, 0);
            tlpMain.Controls.Add(pnlSettingsHost, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(5);
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(620, 472);
            tlpMain.TabIndex = 20;
            // 
            // btnApplySettings
            // 
            btnApplySettings.AutoSize = true;
            btnApplySettings.Cursor = Cursors.Hand;
            btnApplySettings.Dock = DockStyle.Left;
            btnApplySettings.Location = new Point(6, 6);
            btnApplySettings.Name = "btnApplySettings";
            btnApplySettings.Size = new Size(93, 28);
            btnApplySettings.TabIndex = 0;
            btnApplySettings.Text = "Apply Settings";
            btnApplySettings.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnApplySettings);
            panel1.Controls.Add(chkSimpleView);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(5, 5);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(6);
            panel1.Size = new Size(610, 40);
            panel1.TabIndex = 1;
            // 
            // ComPortSettingsView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tlpMain);
            Name = "ComPortSettingsView";
            Size = new Size(620, 472);
            tlpMain.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private CheckBox chkSimpleView;
        private Panel pnlSettingsHost;
        private TableLayoutPanel tlpMain;
        private Button btnApplySettings;
        private Panel panel1;
    }
}
