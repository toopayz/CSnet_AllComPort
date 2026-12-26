
namespace ComWinForm.Controls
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
            tlpMain = new TableLayoutPanel();
            pnlBasicSettings = new Panel();
            groupBox1 = new GroupBox();
            btnConnection = new Button();
            lblComPort = new Label();
            lblPortAvailability = new Label();
            chkDetailView = new CheckBox();
            cboComPort = new ComboBox();
            lblConnectionStatus = new Label();
            cboBaudRate = new ComboBox();
            lblBaudRate = new Label();
            btnApplySettings = new Button();
            pnlSettingsHost = new Panel();
            tlpMain.SuspendLayout();
            pnlBasicSettings.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.AutoSize = true;
            tlpMain.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlBasicSettings, 0, 0);
            tlpMain.Controls.Add(pnlSettingsHost, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(3);
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpMain.RowStyles.Add(new RowStyle());
            tlpMain.Size = new Size(476, 90);
            tlpMain.TabIndex = 0;
            // 
            // pnlBasicSettings
            // 
            pnlBasicSettings.Controls.Add(groupBox1);
            pnlBasicSettings.Dock = DockStyle.Fill;
            pnlBasicSettings.Location = new Point(3, 3);
            pnlBasicSettings.Margin = new Padding(0);
            pnlBasicSettings.Name = "pnlBasicSettings";
            pnlBasicSettings.Size = new Size(470, 84);
            pnlBasicSettings.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnConnection);
            groupBox1.Controls.Add(lblComPort);
            groupBox1.Controls.Add(lblPortAvailability);
            groupBox1.Controls.Add(chkDetailView);
            groupBox1.Controls.Add(cboComPort);
            groupBox1.Controls.Add(lblConnectionStatus);
            groupBox1.Controls.Add(cboBaudRate);
            groupBox1.Controls.Add(lblBaudRate);
            groupBox1.Controls.Add(btnApplySettings);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(470, 84);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "  Basic Settings  ";
            // 
            // btnConnection
            // 
            btnConnection.BackColor = Color.LightCoral;
            btnConnection.Cursor = Cursors.Hand;
            btnConnection.Location = new Point(349, 37);
            btnConnection.Name = "btnConnection";
            btnConnection.Size = new Size(105, 39);
            btnConnection.TabIndex = 10;
            btnConnection.Text = "is DisConnected";
            btnConnection.UseVisualStyleBackColor = false;
            // 
            // lblComPort
            // 
            lblComPort.AutoSize = true;
            lblComPort.Location = new Point(10, 19);
            lblComPort.Name = "lblComPort";
            lblComPort.Size = new Size(35, 15);
            lblComPort.TabIndex = 0;
            lblComPort.Text = "Port :";
            // 
            // lblPortAvailability
            // 
            lblPortAvailability.AutoSize = true;
            lblPortAvailability.BackColor = Color.Transparent;
            lblPortAvailability.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPortAvailability.ForeColor = Color.Firebrick;
            lblPortAvailability.Location = new Point(13, 65);
            lblPortAvailability.Name = "lblPortAvailability";
            lblPortAvailability.Size = new Size(22, 15);
            lblPortAvailability.TabIndex = 9;
            lblPortAvailability.Text = "---";
            // 
            // chkDetailView
            // 
            chkDetailView.CheckAlign = ContentAlignment.MiddleRight;
            chkDetailView.Cursor = Cursors.Hand;
            chkDetailView.Location = new Point(240, 18);
            chkDetailView.Name = "chkDetailView";
            chkDetailView.Size = new Size(100, 18);
            chkDetailView.TabIndex = 8;
            chkDetailView.Text = "Detail View";
            chkDetailView.UseVisualStyleBackColor = true;
            // 
            // cboComPort
            // 
            cboComPort.Cursor = Cursors.Hand;
            cboComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cboComPort.FormattingEnabled = true;
            cboComPort.Location = new Point(10, 38);
            cboComPort.Name = "cboComPort";
            cboComPort.Size = new Size(105, 23);
            cboComPort.TabIndex = 1;
            cboComPort.SelectedIndexChanged += CboComPort_SelectedIndexChanged;
            // 
            // lblConnectionStatus
            // 
            lblConnectionStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConnectionStatus.ForeColor = Color.DimGray;
            lblConnectionStatus.Location = new Point(351, 17);
            lblConnectionStatus.Name = "lblConnectionStatus";
            lblConnectionStatus.Size = new Size(100, 19);
            lblConnectionStatus.TabIndex = 4;
            lblConnectionStatus.Text = "Status : Closed";
            lblConnectionStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cboBaudRate
            // 
            cboBaudRate.Cursor = Cursors.Hand;
            cboBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBaudRate.FormattingEnabled = true;
            cboBaudRate.Location = new Point(127, 38);
            cboBaudRate.Name = "cboBaudRate";
            cboBaudRate.Size = new Size(105, 23);
            cboBaudRate.TabIndex = 3;
            cboBaudRate.SelectedIndexChanged += CboBaudRate_SelectedIndexChanged;
            // 
            // lblBaudRate
            // 
            lblBaudRate.AutoSize = true;
            lblBaudRate.Location = new Point(127, 19);
            lblBaudRate.Name = "lblBaudRate";
            lblBaudRate.Size = new Size(66, 15);
            lblBaudRate.TabIndex = 2;
            lblBaudRate.Text = "Baud Rate :";
            // 
            // btnApplySettings
            // 
            btnApplySettings.AutoSize = true;
            btnApplySettings.Cursor = Cursors.Hand;
            btnApplySettings.Location = new Point(238, 37);
            btnApplySettings.Name = "btnApplySettings";
            btnApplySettings.Size = new Size(105, 25);
            btnApplySettings.TabIndex = 7;
            btnApplySettings.Text = "Apply && Save";
            btnApplySettings.UseVisualStyleBackColor = true;
            // 
            // pnlSettingsHost
            // 
            pnlSettingsHost.AutoSize = true;
            pnlSettingsHost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSettingsHost.Dock = DockStyle.Top;
            pnlSettingsHost.Location = new Point(3, 87);
            pnlSettingsHost.Margin = new Padding(0);
            pnlSettingsHost.Name = "pnlSettingsHost";
            pnlSettingsHost.Size = new Size(470, 0);
            pnlSettingsHost.TabIndex = 1;
            pnlSettingsHost.Visible = false;
            // 
            // ComPortSettingsView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Controls.Add(tlpMain);
            Name = "ComPortSettingsView";
            Size = new Size(476, 90);
            tlpMain.ResumeLayout(false);
            tlpMain.PerformLayout();
            pnlBasicSettings.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TableLayoutPanel tlpMain;
        private Panel pnlBasicSettings;
        private Panel pnlSettingsHost;
        private Label lblComPort;
        private ComboBox cboComPort;
        private Label lblBaudRate;
        private ComboBox cboBaudRate;
        private Label lblConnectionStatus;
        private Button btnApplySettings;
        private CheckBox chkDetailView;
        private Label lblPortAvailability;
        private GroupBox groupBox1;
        private Button btnConnection;
    }
}
