namespace ComWinForm.Controls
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
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)nudReadTimeout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWriteTimeout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxReceiveMessageSize).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblDataBits
            // 
            lblDataBits.AutoSize = true;
            lblDataBits.Font = new Font("Consolas", 9F);
            lblDataBits.Location = new Point(11, 22);
            lblDataBits.Name = "lblDataBits";
            lblDataBits.Size = new Size(77, 14);
            lblDataBits.TabIndex = 17;
            lblDataBits.Text = "Data Bits:";
            // 
            // cboDataBits
            // 
            cboDataBits.Cursor = Cursors.Hand;
            cboDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDataBits.FormattingEnabled = true;
            cboDataBits.Location = new Point(10, 38);
            cboDataBits.Name = "cboDataBits";
            cboDataBits.Size = new Size(126, 23);
            cboDataBits.TabIndex = 18;
            // 
            // lblHandshake
            // 
            lblHandshake.AutoSize = true;
            lblHandshake.Font = new Font("Consolas", 9F);
            lblHandshake.Location = new Point(11, 70);
            lblHandshake.Name = "lblHandshake";
            lblHandshake.Size = new Size(77, 14);
            lblHandshake.TabIndex = 22;
            lblHandshake.Text = "Handshake:";
            // 
            // lblParity
            // 
            lblParity.AutoSize = true;
            lblParity.Font = new Font("Consolas", 9F);
            lblParity.Location = new Point(151, 21);
            lblParity.Name = "lblParity";
            lblParity.Size = new Size(56, 14);
            lblParity.TabIndex = 19;
            lblParity.Text = "Parity:";
            // 
            // cboHandshake
            // 
            cboHandshake.Cursor = Cursors.Hand;
            cboHandshake.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHandshake.FormattingEnabled = true;
            cboHandshake.Location = new Point(10, 86);
            cboHandshake.Name = "cboHandshake";
            cboHandshake.Size = new Size(126, 23);
            cboHandshake.TabIndex = 23;
            // 
            // cboParity
            // 
            cboParity.Cursor = Cursors.Hand;
            cboParity.DropDownStyle = ComboBoxStyle.DropDownList;
            cboParity.FormattingEnabled = true;
            cboParity.Location = new Point(152, 38);
            cboParity.Name = "cboParity";
            cboParity.Size = new Size(126, 23);
            cboParity.TabIndex = 24;
            // 
            // lblStopBits
            // 
            lblStopBits.AutoSize = true;
            lblStopBits.Font = new Font("Consolas", 9F);
            lblStopBits.Location = new Point(295, 22);
            lblStopBits.Name = "lblStopBits";
            lblStopBits.Size = new Size(77, 14);
            lblStopBits.TabIndex = 20;
            lblStopBits.Text = "Stop Bits:";
            // 
            // cboStopBits
            // 
            cboStopBits.Cursor = Cursors.Hand;
            cboStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStopBits.FormattingEnabled = true;
            cboStopBits.Location = new Point(294, 38);
            cboStopBits.Name = "cboStopBits";
            cboStopBits.Size = new Size(126, 23);
            cboStopBits.TabIndex = 21;
            // 
            // nudReadTimeout
            // 
            nudReadTimeout.Cursor = Cursors.Hand;
            nudReadTimeout.Location = new Point(152, 86);
            nudReadTimeout.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudReadTimeout.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudReadTimeout.Name = "nudReadTimeout";
            nudReadTimeout.Size = new Size(126, 23);
            nudReadTimeout.TabIndex = 25;
            nudReadTimeout.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblReadTimeout
            // 
            lblReadTimeout.AutoSize = true;
            lblReadTimeout.Font = new Font("Consolas", 9F);
            lblReadTimeout.Location = new Point(151, 70);
            lblReadTimeout.Name = "lblReadTimeout";
            lblReadTimeout.Size = new Size(126, 14);
            lblReadTimeout.TabIndex = 26;
            lblReadTimeout.Text = "Read Timeout(ms):";
            // 
            // lblWriteTimeout
            // 
            lblWriteTimeout.AutoSize = true;
            lblWriteTimeout.Font = new Font("Consolas", 9F);
            lblWriteTimeout.Location = new Point(294, 70);
            lblWriteTimeout.Name = "lblWriteTimeout";
            lblWriteTimeout.Size = new Size(133, 14);
            lblWriteTimeout.TabIndex = 28;
            lblWriteTimeout.Text = "Write Timeout(ms):";
            // 
            // nudWriteTimeout
            // 
            nudWriteTimeout.Cursor = Cursors.Hand;
            nudWriteTimeout.Location = new Point(294, 86);
            nudWriteTimeout.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudWriteTimeout.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudWriteTimeout.Name = "nudWriteTimeout";
            nudWriteTimeout.Size = new Size(126, 23);
            nudWriteTimeout.TabIndex = 27;
            nudWriteTimeout.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cboCommunicationMode
            // 
            cboCommunicationMode.Cursor = Cursors.Hand;
            cboCommunicationMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCommunicationMode.FormattingEnabled = true;
            cboCommunicationMode.Location = new Point(10, 182);
            cboCommunicationMode.Name = "cboCommunicationMode";
            cboCommunicationMode.Size = new Size(126, 23);
            cboCommunicationMode.TabIndex = 30;
            // 
            // lblCommunicationMode
            // 
            lblCommunicationMode.AutoSize = true;
            lblCommunicationMode.Font = new Font("Consolas", 9F);
            lblCommunicationMode.Location = new Point(11, 166);
            lblCommunicationMode.Name = "lblCommunicationMode";
            lblCommunicationMode.Size = new Size(105, 14);
            lblCommunicationMode.TabIndex = 29;
            lblCommunicationMode.Text = "Communication:";
            // 
            // cboEncoding
            // 
            cboEncoding.Cursor = Cursors.Hand;
            cboEncoding.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEncoding.FormattingEnabled = true;
            cboEncoding.Location = new Point(152, 182);
            cboEncoding.Name = "cboEncoding";
            cboEncoding.Size = new Size(126, 23);
            cboEncoding.TabIndex = 32;
            // 
            // lblEncoding
            // 
            lblEncoding.AutoSize = true;
            lblEncoding.Font = new Font("Consolas", 9F);
            lblEncoding.Location = new Point(151, 165);
            lblEncoding.Name = "lblEncoding";
            lblEncoding.Size = new Size(70, 14);
            lblEncoding.TabIndex = 31;
            lblEncoding.Text = "Encoding:";
            // 
            // cboTerminator
            // 
            cboTerminator.Cursor = Cursors.Hand;
            cboTerminator.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTerminator.FormattingEnabled = true;
            cboTerminator.Location = new Point(10, 134);
            cboTerminator.Name = "cboTerminator";
            cboTerminator.Size = new Size(126, 23);
            cboTerminator.TabIndex = 34;
            // 
            // lblTerminator
            // 
            lblTerminator.AutoSize = true;
            lblTerminator.Font = new Font("Consolas", 9F);
            lblTerminator.Location = new Point(11, 118);
            lblTerminator.Name = "lblTerminator";
            lblTerminator.Size = new Size(119, 14);
            lblTerminator.TabIndex = 33;
            lblTerminator.Text = "Send Terminator:";
            // 
            // cboReceiveTerminator
            // 
            cboReceiveTerminator.Cursor = Cursors.Hand;
            cboReceiveTerminator.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReceiveTerminator.FormattingEnabled = true;
            cboReceiveTerminator.Location = new Point(152, 134);
            cboReceiveTerminator.Name = "cboReceiveTerminator";
            cboReceiveTerminator.Size = new Size(126, 23);
            cboReceiveTerminator.TabIndex = 36;
            // 
            // lblReceiveTerminator
            // 
            lblReceiveTerminator.AutoSize = true;
            lblReceiveTerminator.Font = new Font("Consolas", 9F);
            lblReceiveTerminator.Location = new Point(151, 117);
            lblReceiveTerminator.Name = "lblReceiveTerminator";
            lblReceiveTerminator.Size = new Size(119, 14);
            lblReceiveTerminator.TabIndex = 35;
            lblReceiveTerminator.Text = "Recv Terminator:";
            // 
            // lblMaxReceiveMessageSize
            // 
            lblMaxReceiveMessageSize.AutoSize = true;
            lblMaxReceiveMessageSize.Font = new Font("Consolas", 9F);
            lblMaxReceiveMessageSize.Location = new Point(294, 118);
            lblMaxReceiveMessageSize.Name = "lblMaxReceiveMessageSize";
            lblMaxReceiveMessageSize.Size = new Size(126, 14);
            lblMaxReceiveMessageSize.TabIndex = 37;
            lblMaxReceiveMessageSize.Text = "Max Message Size:";
            // 
            // nudMaxReceiveMessageSize
            // 
            nudMaxReceiveMessageSize.Cursor = Cursors.Hand;
            nudMaxReceiveMessageSize.Location = new Point(294, 134);
            nudMaxReceiveMessageSize.Maximum = new decimal(new int[] { 1048576, 0, 0, 0 });
            nudMaxReceiveMessageSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMaxReceiveMessageSize.Name = "nudMaxReceiveMessageSize";
            nudMaxReceiveMessageSize.Size = new Size(126, 23);
            nudMaxReceiveMessageSize.TabIndex = 38;
            nudMaxReceiveMessageSize.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblDataBits);
            groupBox1.Controls.Add(nudMaxReceiveMessageSize);
            groupBox1.Controls.Add(cboStopBits);
            groupBox1.Controls.Add(lblMaxReceiveMessageSize);
            groupBox1.Controls.Add(lblStopBits);
            groupBox1.Controls.Add(cboReceiveTerminator);
            groupBox1.Controls.Add(cboParity);
            groupBox1.Controls.Add(lblReceiveTerminator);
            groupBox1.Controls.Add(cboHandshake);
            groupBox1.Controls.Add(cboTerminator);
            groupBox1.Controls.Add(lblParity);
            groupBox1.Controls.Add(lblTerminator);
            groupBox1.Controls.Add(lblHandshake);
            groupBox1.Controls.Add(cboEncoding);
            groupBox1.Controls.Add(cboDataBits);
            groupBox1.Controls.Add(lblEncoding);
            groupBox1.Controls.Add(nudReadTimeout);
            groupBox1.Controls.Add(cboCommunicationMode);
            groupBox1.Controls.Add(lblReadTimeout);
            groupBox1.Controls.Add(lblCommunicationMode);
            groupBox1.Controls.Add(nudWriteTimeout);
            groupBox1.Controls.Add(lblWriteTimeout);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(558, 218);
            groupBox1.TabIndex = 39;
            groupBox1.TabStop = false;
            groupBox1.Text = "  Detail View  ";
            // 
            // ComPortDetailedView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(groupBox1);
            Name = "ComPortDetailedView";
            Padding = new Padding(3);
            Size = new Size(564, 298);
            ((System.ComponentModel.ISupportInitialize)nudReadTimeout).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWriteTimeout).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxReceiveMessageSize).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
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
        private GroupBox groupBox1;
    }
}


