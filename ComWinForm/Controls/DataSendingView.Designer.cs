namespace ComWinForm.Controls
{
    partial class DataSendingView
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
            grpDataSending = new GroupBox();
            chkClearSend = new CheckBox();
            cboCommunicationMode = new ComboBox();
            lblCommunicationMode = new Label();
            lblSendData = new Label();
            btnSend = new Button();
            txtSendData = new TextBox();
            cboCommands = new ComboBox();
            lblCommand = new Label();
            grpDataSending.SuspendLayout();
            SuspendLayout();
            // 
            // grpDataSending
            // 
            grpDataSending.Controls.Add(chkClearSend);
            grpDataSending.Controls.Add(cboCommunicationMode);
            grpDataSending.Controls.Add(lblCommunicationMode);
            grpDataSending.Controls.Add(lblSendData);
            grpDataSending.Controls.Add(btnSend);
            grpDataSending.Controls.Add(txtSendData);
            grpDataSending.Controls.Add(cboCommands);
            grpDataSending.Controls.Add(lblCommand);
            grpDataSending.Dock = DockStyle.Fill;
            grpDataSending.Location = new Point(3, 3);
            grpDataSending.Name = "grpDataSending";
            grpDataSending.Size = new Size(454, 98);
            grpDataSending.TabIndex = 17;
            grpDataSending.TabStop = false;
            grpDataSending.Text = " Data Sending ";
            // 
            // chkClearSend
            // 
            chkClearSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkClearSend.AutoSize = true;
            chkClearSend.CheckAlign = ContentAlignment.MiddleRight;
            chkClearSend.Checked = true;
            chkClearSend.CheckState = CheckState.Checked;
            chkClearSend.Cursor = Cursors.Hand;
            chkClearSend.Location = new Point(274, 44);
            chkClearSend.Name = "chkClearSend";
            chkClearSend.Size = new Size(109, 19);
            chkClearSend.TabIndex = 23;
            chkClearSend.Text = "Clear after Send";
            chkClearSend.UseVisualStyleBackColor = true;
            // 
            // cboCommunicationMode
            // 
            cboCommunicationMode.Cursor = Cursors.Hand;
            cboCommunicationMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCommunicationMode.FormattingEnabled = true;
            cboCommunicationMode.Location = new Point(278, 19);
            cboCommunicationMode.Name = "cboCommunicationMode";
            cboCommunicationMode.Size = new Size(111, 23);
            cboCommunicationMode.TabIndex = 22;
            // 
            // lblCommunicationMode
            // 
            lblCommunicationMode.AutoSize = true;
            lblCommunicationMode.Location = new Point(225, 22);
            lblCommunicationMode.Name = "lblCommunicationMode";
            lblCommunicationMode.Size = new Size(47, 15);
            lblCommunicationMode.TabIndex = 21;
            lblCommunicationMode.Text = "Mode  :";
            // 
            // lblSendData
            // 
            lblSendData.AutoSize = true;
            lblSendData.Location = new Point(9, 47);
            lblSendData.Name = "lblSendData";
            lblSendData.Size = new Size(40, 15);
            lblSendData.TabIndex = 20;
            lblSendData.Text = "Data  :";
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSend.BackColor = Color.LightGreen;
            btnSend.Cursor = Cursors.Hand;
            btnSend.Location = new Point(389, 60);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(59, 30);
            btnSend.TabIndex = 19;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            // 
            // txtSendData
            // 
            txtSendData.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSendData.Location = new Point(9, 65);
            txtSendData.Name = "txtSendData";
            txtSendData.Size = new Size(374, 23);
            txtSendData.TabIndex = 18;
            // 
            // cboCommands
            // 
            cboCommands.Cursor = Cursors.Hand;
            cboCommands.FormattingEnabled = true;
            cboCommands.Location = new Point(88, 19);
            cboCommands.Name = "cboCommands";
            cboCommands.Size = new Size(111, 23);
            cboCommands.TabIndex = 17;
            // 
            // lblCommand
            // 
            lblCommand.AutoSize = true;
            lblCommand.Location = new Point(9, 22);
            lblCommand.Name = "lblCommand";
            lblCommand.Size = new Size(73, 15);
            lblCommand.TabIndex = 16;
            lblCommand.Text = "Command  :";
            // 
            // DataSendingView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpDataSending);
            Name = "DataSendingView";
            Padding = new Padding(3);
            Size = new Size(460, 104);
            grpDataSending.ResumeLayout(false);
            grpDataSending.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDataSending;
        private Button btnSend;
        private TextBox txtSendData;
        private ComboBox cboCommands;
        private Label lblCommand;
        private Label lblSendData;
        private ComboBox cboCommunicationMode;
        private Label lblCommunicationMode;
        private CheckBox chkClearSend;
    }
}


