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
            panel1 = new Panel();
            chkShowTimeStamp = new CheckBox();
            lblActivityStatus = new Label();
            cboReceiveMode = new ComboBox();
            btnClearReceived = new Button();
            grpDataReceiving.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // grpDataReceiving
            // 
            grpDataReceiving.Controls.Add(rtbReceivedData);
            grpDataReceiving.Controls.Add(panel1);
            grpDataReceiving.Dock = DockStyle.Fill;
            grpDataReceiving.Location = new Point(3, 3);
            grpDataReceiving.Name = "grpDataReceiving";
            grpDataReceiving.Padding = new Padding(5);
            grpDataReceiving.Size = new Size(454, 258);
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
            rtbReceivedData.Location = new Point(5, 21);
            rtbReceivedData.Name = "rtbReceivedData";
            rtbReceivedData.ReadOnly = true;
            rtbReceivedData.Size = new Size(444, 202);
            rtbReceivedData.TabIndex = 0;
            rtbReceivedData.Text = "Data Received here...";
            rtbReceivedData.WordWrap = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(chkShowTimeStamp);
            panel1.Controls.Add(lblActivityStatus);
            panel1.Controls.Add(cboReceiveMode);
            panel1.Controls.Add(btnClearReceived);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(5, 223);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(3);
            panel1.Size = new Size(444, 30);
            panel1.TabIndex = 22;
            // 
            // chkShowTimeStamp
            // 
            chkShowTimeStamp.AutoSize = true;
            chkShowTimeStamp.CheckAlign = ContentAlignment.MiddleRight;
            chkShowTimeStamp.Checked = true;
            chkShowTimeStamp.CheckState = CheckState.Checked;
            chkShowTimeStamp.Cursor = Cursors.Hand;
            chkShowTimeStamp.Dock = DockStyle.Right;
            chkShowTimeStamp.Location = new Point(175, 3);
            chkShowTimeStamp.Name = "chkShowTimeStamp";
            chkShowTimeStamp.Padding = new Padding(0, 0, 5, 0);
            chkShowTimeStamp.Size = new Size(95, 24);
            chkShowTimeStamp.TabIndex = 18;
            chkShowTimeStamp.Text = "Time Stamp";
            chkShowTimeStamp.TextAlign = ContentAlignment.MiddleRight;
            chkShowTimeStamp.UseVisualStyleBackColor = true;
            // 
            // lblActivityStatus
            // 
            lblActivityStatus.ForeColor = Color.DimGray;
            lblActivityStatus.Location = new Point(3, 3);
            lblActivityStatus.Name = "lblActivityStatus";
            lblActivityStatus.Size = new Size(90, 24);
            lblActivityStatus.TabIndex = 16;
            lblActivityStatus.Text = "Ready";
            lblActivityStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboReceiveMode
            // 
            cboReceiveMode.Cursor = Cursors.Hand;
            cboReceiveMode.Dock = DockStyle.Right;
            cboReceiveMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReceiveMode.FormattingEnabled = true;
            cboReceiveMode.Items.AddRange(new object[] { "ASCII", "Hex" });
            cboReceiveMode.Location = new Point(270, 3);
            cboReceiveMode.Name = "cboReceiveMode";
            cboReceiveMode.Size = new Size(96, 23);
            cboReceiveMode.TabIndex = 17;
            // 
            // btnClearReceived
            // 
            btnClearReceived.BackColor = Color.Gold;
            btnClearReceived.Cursor = Cursors.Hand;
            btnClearReceived.Dock = DockStyle.Right;
            btnClearReceived.Location = new Point(366, 3);
            btnClearReceived.Name = "btnClearReceived";
            btnClearReceived.Size = new Size(75, 24);
            btnClearReceived.TabIndex = 4;
            btnClearReceived.Text = "Clear";
            btnClearReceived.UseVisualStyleBackColor = false;
            btnClearReceived.Click += BtnClearReceived_Click;
            // 
            // DataReceivingView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpDataReceiving);
            Name = "DataReceivingView";
            Padding = new Padding(3);
            Size = new Size(460, 264);
            grpDataReceiving.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDataReceiving;
        private RichTextBox rtbReceivedData;
        private Panel panel1;
        private Button btnClearReceived;
        private Label lblActivityStatus;
        private ComboBox cboReceiveMode;
        private CheckBox chkShowTimeStamp;
    }
}


