namespace ComWinForm.Controls
{
    partial class ComPortSimpleView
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
            btnConnect = new Button();
            btnDisconnect = new Button();
            lblConnectionStatus = new Label();
            cboBaudRate = new ComboBox();
            lblBaudRate = new Label();
            cboComPort = new ComboBox();
            lblComPort = new Label();
            lblPortAvailability = new Label();
            SuspendLayout();
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.LightGreen;
            btnConnect.Cursor = Cursors.Hand;
            btnConnect.Location = new Point(11, 71);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(111, 30);
            btnConnect.TabIndex = 3;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            // 
            // btnDisconnect
            // 
            btnDisconnect.BackColor = Color.LightCoral;
            btnDisconnect.Cursor = Cursors.Hand;
            btnDisconnect.Enabled = false;
            btnDisconnect.Location = new Point(145, 71);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(111, 30);
            btnDisconnect.TabIndex = 4;
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.UseVisualStyleBackColor = false;
            // 
            // lblConnectionStatus
            // 
            lblConnectionStatus.AutoSize = true;
            lblConnectionStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConnectionStatus.ForeColor = Color.DimGray;
            lblConnectionStatus.Location = new Point(11, 55);
            lblConnectionStatus.Name = "lblConnectionStatus";
            lblConnectionStatus.Size = new Size(87, 15);
            lblConnectionStatus.TabIndex = 15;
            lblConnectionStatus.Text = "Status : Closed";
            // 
            // cboBaudRate
            // 
            cboBaudRate.Cursor = Cursors.Hand;
            cboBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBaudRate.FormattingEnabled = true;
            cboBaudRate.Location = new Point(145, 29);
            cboBaudRate.Name = "cboBaudRate";
            cboBaudRate.Size = new Size(111, 23);
            cboBaudRate.TabIndex = 6;
            cboBaudRate.SelectedIndexChanged += CboBaudRate_SelectedIndexChanged;
            // 
            // lblBaudRate
            // 
            lblBaudRate.AutoSize = true;
            lblBaudRate.Location = new Point(145, 11);
            lblBaudRate.Name = "lblBaudRate";
            lblBaudRate.Size = new Size(69, 15);
            lblBaudRate.TabIndex = 5;
            lblBaudRate.Text = "Baud Rate  :";
            // 
            // cboComPort
            // 
            cboComPort.Cursor = Cursors.Hand;
            cboComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cboComPort.FormattingEnabled = true;
            cboComPort.Location = new Point(11, 29);
            cboComPort.Name = "cboComPort";
            cboComPort.Size = new Size(111, 23);
            cboComPort.TabIndex = 1;
            cboComPort.SelectedIndexChanged += CboComPort_SelectedIndexChanged;
            // 
            // lblComPort
            // 
            lblComPort.AutoSize = true;
            lblComPort.Location = new Point(11, 11);
            lblComPort.Name = "lblComPort";
            lblComPort.Size = new Size(69, 15);
            lblComPort.TabIndex = 0;
            lblComPort.Text = "COM Port  :";
            // 
            // lblPortAvailability
            // 
            lblPortAvailability.BackColor = Color.Transparent;
            lblPortAvailability.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPortAvailability.ForeColor = Color.Firebrick;
            lblPortAvailability.Location = new Point(11, 104);
            lblPortAvailability.Name = "lblPortAvailability";
            lblPortAvailability.Size = new Size(245, 52);
            lblPortAvailability.TabIndex = 16;
            lblPortAvailability.Text = "---";
            // 
            // ComPortSimpleView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblPortAvailability);
            Controls.Add(btnConnect);
            Controls.Add(btnDisconnect);
            Controls.Add(lblConnectionStatus);
            Controls.Add(lblComPort);
            Controls.Add(cboBaudRate);
            Controls.Add(cboComPort);
            Controls.Add(lblBaudRate);
            Name = "ComPortSimpleView";
            Size = new Size(606, 237);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnConnect;
        private Button btnDisconnect;
        private Label lblConnectionStatus;
        private ComboBox cboBaudRate;
        private Label lblBaudRate;
        private ComboBox cboComPort;
        private Label lblComPort;
        private Label lblPortAvailability;
    }
}


