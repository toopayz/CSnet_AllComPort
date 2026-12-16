namespace CoreCOM.WinForm.Controls
{
    partial class ComPortDetailedView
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
            lblDataBits = new Label();
            cboDataBits = new ComboBox();
            lblHandshake = new Label();
            lblParity = new Label();
            cboHandshake = new ComboBox();
            cboParity = new ComboBox();
            lblStopBits = new Label();
            cboStopBits = new ComboBox();
            nudReadTimeout = new NumericUpDown();
            lblReadTimeout = new Label();
            lblWriteTimeout = new Label();
            nudWriteTimeout = new NumericUpDown();
            cboCommunicationMode = new ComboBox();
            lblCommunicationMode = new Label();
            cboEncoding = new ComboBox();
            lblEncoding = new Label();
            cboTerminator = new ComboBox();
            lblTerminator = new Label();
            cboReceiveTerminator = new ComboBox();
            lblReceiveTerminator = new Label();
            lblMaxReceiveMessageSize = new Label();
            nudMaxReceiveMessageSize = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudReadTimeout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWriteTimeout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxReceiveMessageSize).BeginInit();
            SuspendLayout();
            // 
            // lblDataBits
            // 
            lblDataBits.AutoSize = true;
            lblDataBits.Font = new Font("Consolas", 9F);
            lblDataBits.Location = new Point(12, 10);
            lblDataBits.Name = "lblDataBits";
            lblDataBits.Size = new Size(84, 14);
            lblDataBits.TabIndex = 17;
            lblDataBits.Text = "Data Bits :";
            // 
            // cboDataBits
            // 
            cboDataBits.Cursor = Cursors.Hand;
            cboDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDataBits.FormattingEnabled = true;
            cboDataBits.Location = new Point(12, 26);
            cboDataBits.Name = "cboDataBits";
            cboDataBits.Size = new Size(148, 23);
            cboDataBits.TabIndex = 18;
            // 
            // lblHandshake
            // 
            lblHandshake.AutoSize = true;
            lblHandshake.Font = new Font("Consolas", 9F);
            lblHandshake.Location = new Point(196, 58);
            lblHandshake.Name = "lblHandshake";
            lblHandshake.Size = new Size(84, 14);
            lblHandshake.TabIndex = 22;
            lblHandshake.Text = "Handshake :";
            // 
            // lblParity
            // 
            lblParity.AutoSize = true;
            lblParity.Font = new Font("Consolas", 9F);
            lblParity.Location = new Point(196, 10);
            lblParity.Name = "lblParity";
            lblParity.Size = new Size(63, 14);
            lblParity.TabIndex = 19;
            lblParity.Text = "Parity :";
            // 
            // cboHandshake
            // 
            cboHandshake.Cursor = Cursors.Hand;
            cboHandshake.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHandshake.FormattingEnabled = true;
            cboHandshake.Location = new Point(196, 74);
            cboHandshake.Name = "cboHandshake";
            cboHandshake.Size = new Size(148, 23);
            cboHandshake.TabIndex = 23;
            // 
            // cboParity
            // 
            cboParity.Cursor = Cursors.Hand;
            cboParity.DropDownStyle = ComboBoxStyle.DropDownList;
            cboParity.FormattingEnabled = true;
            cboParity.Location = new Point(196, 26);
            cboParity.Name = "cboParity";
            cboParity.Size = new Size(148, 23);
            cboParity.TabIndex = 24;
            // 
            // lblStopBits
            // 
            lblStopBits.AutoSize = true;
            lblStopBits.Font = new Font("Consolas", 9F);
            lblStopBits.Location = new Point(12, 58);
            lblStopBits.Name = "lblStopBits";
            lblStopBits.Size = new Size(84, 14);
            lblStopBits.TabIndex = 20;
            lblStopBits.Text = "Stop Bits :";
            // 
            // cboStopBits
            // 
            cboStopBits.Cursor = Cursors.Hand;
            cboStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStopBits.FormattingEnabled = true;
            cboStopBits.Location = new Point(12, 74);
            cboStopBits.Name = "cboStopBits";
            cboStopBits.Size = new Size(148, 23);
            cboStopBits.TabIndex = 21;
            // 
            // nudReadTimeout
            // 
            nudReadTimeout.Cursor = Cursors.Hand;
            nudReadTimeout.Location = new Point(12, 122);
            nudReadTimeout.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudReadTimeout.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudReadTimeout.Name = "nudReadTimeout";
            nudReadTimeout.Size = new Size(148, 23);
            nudReadTimeout.TabIndex = 25;
            nudReadTimeout.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblReadTimeout
            // 
            lblReadTimeout.AutoSize = true;
            lblReadTimeout.Font = new Font("Consolas", 9F);
            lblReadTimeout.Location = new Point(12, 106);
            lblReadTimeout.Name = "lblReadTimeout";
            lblReadTimeout.Size = new Size(140, 14);
            lblReadTimeout.TabIndex = 26;
            lblReadTimeout.Text = "Read Timeout (ms) :";
            // 
            // lblWriteTimeout
            // 
            lblWriteTimeout.AutoSize = true;
            lblWriteTimeout.Font = new Font("Consolas", 9F);
            lblWriteTimeout.Location = new Point(196, 106);
            lblWriteTimeout.Name = "lblWriteTimeout";
            lblWriteTimeout.Size = new Size(147, 14);
            lblWriteTimeout.TabIndex = 28;
            lblWriteTimeout.Text = "Write Timeout (ms) :";
            // 
            // nudWriteTimeout
            // 
            nudWriteTimeout.Cursor = Cursors.Hand;
            nudWriteTimeout.Location = new Point(196, 122);
            nudWriteTimeout.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudWriteTimeout.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudWriteTimeout.Name = "nudWriteTimeout";
            nudWriteTimeout.Size = new Size(148, 23);
            nudWriteTimeout.TabIndex = 27;
            nudWriteTimeout.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cboCommunicationMode
            // 
            cboCommunicationMode.Cursor = Cursors.Hand;
            cboCommunicationMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCommunicationMode.FormattingEnabled = true;
            cboCommunicationMode.Location = new Point(12, 170);
            cboCommunicationMode.Name = "cboCommunicationMode";
            cboCommunicationMode.Size = new Size(148, 23);
            cboCommunicationMode.TabIndex = 30;
            // 
            // lblCommunicationMode
            // 
            lblCommunicationMode.AutoSize = true;
            lblCommunicationMode.Font = new Font("Consolas", 9F);
            lblCommunicationMode.Location = new Point(12, 154);
            lblCommunicationMode.Name = "lblCommunicationMode";
            lblCommunicationMode.Size = new Size(147, 14);
            lblCommunicationMode.TabIndex = 29;
            lblCommunicationMode.Text = "Communication Mode :";
            // 
            // cboEncoding
            // 
            cboEncoding.Cursor = Cursors.Hand;
            cboEncoding.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEncoding.FormattingEnabled = true;
            cboEncoding.Location = new Point(196, 170);
            cboEncoding.Name = "cboEncoding";
            cboEncoding.Size = new Size(148, 23);
            cboEncoding.TabIndex = 32;
            // 
            // lblEncoding
            // 
            lblEncoding.AutoSize = true;
            lblEncoding.Font = new Font("Consolas", 9F);
            lblEncoding.Location = new Point(196, 154);
            lblEncoding.Name = "lblEncoding";
            lblEncoding.Size = new Size(77, 14);
            lblEncoding.TabIndex = 31;
            lblEncoding.Text = "Encoding :";
            // 
            // cboTerminator
            // 
            cboTerminator.Cursor = Cursors.Hand;
            cboTerminator.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTerminator.FormattingEnabled = true;
            cboTerminator.Location = new Point(12, 218);
            cboTerminator.Name = "cboTerminator";
            cboTerminator.Size = new Size(148, 23);
            cboTerminator.TabIndex = 34;
            // 
            // lblTerminator
            // 
            lblTerminator.AutoSize = true;
            lblTerminator.Font = new Font("Consolas", 9F);
            lblTerminator.Location = new Point(12, 202);
            lblTerminator.Name = "lblTerminator";
            lblTerminator.Size = new Size(126, 14);
            lblTerminator.TabIndex = 33;
            lblTerminator.Text = "Send Terminator :";
            lblTerminator.Click += lblTerminator_Click;
            // 
            // cboReceiveTerminator
            // 
            cboReceiveTerminator.Cursor = Cursors.Hand;
            cboReceiveTerminator.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReceiveTerminator.FormattingEnabled = true;
            cboReceiveTerminator.Location = new Point(196, 218);
            cboReceiveTerminator.Name = "cboReceiveTerminator";
            cboReceiveTerminator.Size = new Size(148, 23);
            cboReceiveTerminator.TabIndex = 36;
            // 
            // lblReceiveTerminator
            // 
            lblReceiveTerminator.AutoSize = true;
            lblReceiveTerminator.Font = new Font("Consolas", 9F);
            lblReceiveTerminator.Location = new Point(196, 202);
            lblReceiveTerminator.Name = "lblReceiveTerminator";
            lblReceiveTerminator.Size = new Size(147, 14);
            lblReceiveTerminator.TabIndex = 35;
            lblReceiveTerminator.Text = "Receive Terminator :";
            // 
            // lblMaxReceiveMessageSize
            // 
            lblMaxReceiveMessageSize.AutoSize = true;
            lblMaxReceiveMessageSize.Font = new Font("Consolas", 9F);
            lblMaxReceiveMessageSize.Location = new Point(12, 250);
            lblMaxReceiveMessageSize.Name = "lblMaxReceiveMessageSize";
            lblMaxReceiveMessageSize.Size = new Size(133, 14);
            lblMaxReceiveMessageSize.TabIndex = 37;
            lblMaxReceiveMessageSize.Text = "Max Message Size :";
            // 
            // nudMaxReceiveMessageSize
            // 
            nudMaxReceiveMessageSize.Cursor = Cursors.Hand;
            nudMaxReceiveMessageSize.Location = new Point(12, 266);
            nudMaxReceiveMessageSize.Maximum = new decimal(new int[] { 1048576, 0, 0, 0 });
            nudMaxReceiveMessageSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMaxReceiveMessageSize.Name = "nudMaxReceiveMessageSize";
            nudMaxReceiveMessageSize.Size = new Size(148, 23);
            nudMaxReceiveMessageSize.TabIndex = 38;
            nudMaxReceiveMessageSize.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // ComPortDetailedView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(nudMaxReceiveMessageSize);
            Controls.Add(lblMaxReceiveMessageSize);
            Controls.Add(cboReceiveTerminator);
            Controls.Add(lblReceiveTerminator);
            Controls.Add(cboTerminator);
            Controls.Add(lblTerminator);
            Controls.Add(cboEncoding);
            Controls.Add(lblEncoding);
            Controls.Add(cboCommunicationMode);
            Controls.Add(lblCommunicationMode);
            Controls.Add(lblWriteTimeout);
            Controls.Add(nudWriteTimeout);
            Controls.Add(lblReadTimeout);
            Controls.Add(nudReadTimeout);
            Controls.Add(lblDataBits);
            Controls.Add(cboDataBits);
            Controls.Add(lblHandshake);
            Controls.Add(lblParity);
            Controls.Add(cboHandshake);
            Controls.Add(cboParity);
            Controls.Add(lblStopBits);
            Controls.Add(cboStopBits);
            Name = "ComPortDetailedView";
            Size = new Size(500, 365);
            ((System.ComponentModel.ISupportInitialize)nudReadTimeout).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWriteTimeout).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxReceiveMessageSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDataBits;
        private ComboBox cboDataBits;
        private Label lblHandshake;
        private Label lblParity;
        private ComboBox cboHandshake;
        private ComboBox cboParity;
        private Label lblStopBits;
        private ComboBox cboStopBits;
        private NumericUpDown nudReadTimeout;
        private Label lblReadTimeout;
        private Label lblWriteTimeout;
        private NumericUpDown nudWriteTimeout;
        private ComboBox cboCommunicationMode;
        private Label lblCommunicationMode;
        private ComboBox cboEncoding;
        private Label lblEncoding;
        private ComboBox cboTerminator;
        private Label lblTerminator;
        private ComboBox cboReceiveTerminator;
        private Label lblReceiveTerminator;
        private Label lblMaxReceiveMessageSize;
        private NumericUpDown nudMaxReceiveMessageSize;
    }
}
