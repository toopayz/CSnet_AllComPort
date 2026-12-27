namespace ComWinForm.Controls
{
    partial class DataReceivingView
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
            grpDataReceiving = new GroupBox();
            rtbReceivedData = new RichTextBox();
            tlpDataReceive = new TableLayoutPanel();
            chkShowTimeStamp = new CheckBox();
            btnClearReceived = new Button();
            lblActivityStatus = new Label();
            cboReceiveMode = new ComboBox();
            btnCopyFilename = new Button();
            btnNewLog = new Button();
            lblLogFile = new Label();
            lblFilename = new Label();
            chkEnableLog = new CheckBox();
            grpDataLogging = new GroupBox();
            tlpDataLogging = new TableLayoutPanel();
            grpDataReceiving.SuspendLayout();
            tlpDataReceive.SuspendLayout();
            grpDataLogging.SuspendLayout();
            tlpDataLogging.SuspendLayout();
            SuspendLayout();
            // 
            // grpDataReceiving
            // 
            grpDataReceiving.Controls.Add(rtbReceivedData);
            grpDataReceiving.Controls.Add(tlpDataReceive);
            grpDataReceiving.Dock = DockStyle.Fill;
            grpDataReceiving.Location = new Point(3, 3);
            grpDataReceiving.Name = "grpDataReceiving";
            grpDataReceiving.Padding = new Padding(5);
            grpDataReceiving.Size = new Size(554, 238);
            grpDataReceiving.TabIndex = 18;
            grpDataReceiving.TabStop = false;
            grpDataReceiving.Text = " Data Receiving ";
            // 
            // rtbReceivedData
            // 
            rtbReceivedData.BackColor = Color.White;
            rtbReceivedData.BorderStyle = BorderStyle.FixedSingle;
            rtbReceivedData.DetectUrls = false;
            rtbReceivedData.Dock = DockStyle.Fill;
            rtbReceivedData.Font = new Font("Consolas", 10F);
            rtbReceivedData.ForeColor = Color.DarkSlateGray;
            rtbReceivedData.Location = new Point(5, 58);
            rtbReceivedData.Name = "rtbReceivedData";
            rtbReceivedData.ReadOnly = true;
            rtbReceivedData.Size = new Size(544, 175);
            rtbReceivedData.TabIndex = 0;
            rtbReceivedData.Text = "Data Received here...";
            rtbReceivedData.WordWrap = false;
            // 
            // tlpDataReceive
            // 
            tlpDataReceive.ColumnCount = 4;
            tlpDataReceive.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDataReceive.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tlpDataReceive.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tlpDataReceive.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            tlpDataReceive.Controls.Add(chkShowTimeStamp, 3, 0);
            tlpDataReceive.Controls.Add(btnClearReceived, 2, 0);
            tlpDataReceive.Controls.Add(lblActivityStatus, 0, 0);
            tlpDataReceive.Controls.Add(cboReceiveMode, 1, 0);
            tlpDataReceive.Dock = DockStyle.Top;
            tlpDataReceive.Location = new Point(5, 21);
            tlpDataReceive.Name = "tlpDataReceive";
            tlpDataReceive.RowCount = 1;
            tlpDataReceive.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDataReceive.Size = new Size(544, 37);
            tlpDataReceive.TabIndex = 23;
            // 
            // chkShowTimeStamp
            // 
            chkShowTimeStamp.AutoSize = true;
            chkShowTimeStamp.Checked = true;
            chkShowTimeStamp.CheckState = CheckState.Checked;
            chkShowTimeStamp.Cursor = Cursors.Hand;
            chkShowTimeStamp.Dock = DockStyle.Fill;
            chkShowTimeStamp.Location = new Point(443, 3);
            chkShowTimeStamp.Name = "chkShowTimeStamp";
            chkShowTimeStamp.Padding = new Padding(5, 0, 0, 0);
            chkShowTimeStamp.Size = new Size(98, 31);
            chkShowTimeStamp.TabIndex = 18;
            chkShowTimeStamp.Text = "Time Stamp";
            chkShowTimeStamp.UseVisualStyleBackColor = true;
            chkShowTimeStamp.CheckedChanged += ChkShowTimeStamp_CheckedChanged;
            // 
            // btnClearReceived
            // 
            btnClearReceived.BackColor = Color.Gold;
            btnClearReceived.Cursor = Cursors.Hand;
            btnClearReceived.Dock = DockStyle.Fill;
            btnClearReceived.Location = new Point(353, 3);
            btnClearReceived.Name = "btnClearReceived";
            btnClearReceived.Size = new Size(84, 31);
            btnClearReceived.TabIndex = 4;
            btnClearReceived.Text = "Clear";
            btnClearReceived.UseVisualStyleBackColor = false;
            btnClearReceived.Click += BtnClearReceived_Click;
            // 
            // lblActivityStatus
            // 
            lblActivityStatus.Dock = DockStyle.Fill;
            lblActivityStatus.ForeColor = Color.DimGray;
            lblActivityStatus.Location = new Point(3, 0);
            lblActivityStatus.Name = "lblActivityStatus";
            lblActivityStatus.Size = new Size(254, 37);
            lblActivityStatus.TabIndex = 16;
            lblActivityStatus.Text = "Ready";
            lblActivityStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboReceiveMode
            // 
            cboReceiveMode.Cursor = Cursors.Hand;
            cboReceiveMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReceiveMode.FormattingEnabled = true;
            cboReceiveMode.Items.AddRange(new object[] { "ASCII", "Hex" });
            cboReceiveMode.Location = new Point(263, 7);
            cboReceiveMode.Margin = new Padding(3, 7, 3, 3);
            cboReceiveMode.Name = "cboReceiveMode";
            cboReceiveMode.Size = new Size(84, 23);
            cboReceiveMode.TabIndex = 17;
            cboReceiveMode.SelectedIndexChanged += CboReceiveMode_SelectedIndexChanged;
            // 
            // btnCopyFilename
            // 
            btnCopyFilename.BackColor = Color.RoyalBlue;
            btnCopyFilename.Cursor = Cursors.Hand;
            btnCopyFilename.Dock = DockStyle.Fill;
            btnCopyFilename.ForeColor = Color.White;
            btnCopyFilename.Location = new Point(273, 3);
            btnCopyFilename.Name = "btnCopyFilename";
            btnCopyFilename.Size = new Size(84, 28);
            btnCopyFilename.TabIndex = 5;
            btnCopyFilename.Text = "Copy";
            btnCopyFilename.UseVisualStyleBackColor = false;
            btnCopyFilename.Click += BtnCopyFilename_Click;
            // 
            // btnNewLog
            // 
            btnNewLog.BackColor = Color.RoyalBlue;
            btnNewLog.Cursor = Cursors.Hand;
            btnNewLog.Dock = DockStyle.Fill;
            btnNewLog.ForeColor = Color.White;
            btnNewLog.Location = new Point(363, 3);
            btnNewLog.Name = "btnNewLog";
            btnNewLog.Size = new Size(84, 28);
            btnNewLog.TabIndex = 6;
            btnNewLog.Text = "New Log";
            btnNewLog.UseVisualStyleBackColor = false;
            btnNewLog.Click += BtnNewLog_Click;
            // 
            // lblLogFile
            // 
            lblLogFile.Dock = DockStyle.Fill;
            lblLogFile.Location = new Point(3, 0);
            lblLogFile.Name = "lblLogFile";
            lblLogFile.Size = new Size(54, 34);
            lblLogFile.TabIndex = 7;
            lblLogFile.Text = "Log file :";
            lblLogFile.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFilename
            // 
            lblFilename.Dock = DockStyle.Fill;
            lblFilename.Location = new Point(63, 0);
            lblFilename.Name = "lblFilename";
            lblFilename.Size = new Size(204, 34);
            lblFilename.TabIndex = 8;
            lblFilename.Text = "...\\LogFile\\Filename.txt";
            lblFilename.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chkEnableLog
            // 
            chkEnableLog.AutoSize = true;
            chkEnableLog.Checked = true;
            chkEnableLog.CheckState = CheckState.Checked;
            chkEnableLog.Cursor = Cursors.Hand;
            chkEnableLog.Dock = DockStyle.Fill;
            chkEnableLog.Location = new Point(453, 3);
            chkEnableLog.Name = "chkEnableLog";
            chkEnableLog.Padding = new Padding(5, 0, 0, 0);
            chkEnableLog.Size = new Size(98, 28);
            chkEnableLog.TabIndex = 19;
            chkEnableLog.Text = "Enable Log";
            chkEnableLog.UseVisualStyleBackColor = true;
            chkEnableLog.CheckedChanged += ChkEnableLog_CheckedChanged;
            // 
            // grpDataLogging
            // 
            grpDataLogging.Controls.Add(tlpDataLogging);
            grpDataLogging.Dock = DockStyle.Bottom;
            grpDataLogging.Location = new Point(3, 241);
            grpDataLogging.Name = "grpDataLogging";
            grpDataLogging.Padding = new Padding(0);
            grpDataLogging.Size = new Size(554, 50);
            grpDataLogging.TabIndex = 24;
            grpDataLogging.TabStop = false;
            grpDataLogging.Text = "  Data Logging  ";
            // 
            // tlpDataLogging
            // 
            tlpDataLogging.ColumnCount = 5;
            tlpDataLogging.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tlpDataLogging.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDataLogging.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tlpDataLogging.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tlpDataLogging.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            tlpDataLogging.Controls.Add(lblLogFile, 0, 0);
            tlpDataLogging.Controls.Add(chkEnableLog, 4, 0);
            tlpDataLogging.Controls.Add(btnNewLog, 3, 0);
            tlpDataLogging.Controls.Add(lblFilename, 1, 0);
            tlpDataLogging.Controls.Add(btnCopyFilename, 2, 0);
            tlpDataLogging.Dock = DockStyle.Fill;
            tlpDataLogging.Location = new Point(0, 16);
            tlpDataLogging.Name = "tlpDataLogging";
            tlpDataLogging.RowCount = 1;
            tlpDataLogging.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDataLogging.Size = new Size(554, 34);
            tlpDataLogging.TabIndex = 20;
            // 
            // DataReceivingView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpDataReceiving);
            Controls.Add(grpDataLogging);
            Name = "DataReceivingView";
            Padding = new Padding(3);
            Size = new Size(560, 294);
            grpDataReceiving.ResumeLayout(false);
            tlpDataReceive.ResumeLayout(false);
            tlpDataReceive.PerformLayout();
            grpDataLogging.ResumeLayout(false);
            tlpDataLogging.ResumeLayout(false);
            tlpDataLogging.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDataReceiving;
        private RichTextBox rtbReceivedData;
        private Button btnClearReceived;
        private Label lblActivityStatus;
        private ComboBox cboReceiveMode;
        private CheckBox chkShowTimeStamp;
        private Label lblFilename;
        private Label lblLogFile;
        private Button btnCopyFilename;
        private Button btnNewLog;
        private CheckBox chkEnableLog;
        private GroupBox grpDataLogging;
        private TableLayoutPanel tlpDataLogging;
        private TableLayoutPanel tlpDataReceive;
    }
}


