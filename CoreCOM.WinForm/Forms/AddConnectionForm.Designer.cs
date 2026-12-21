namespace CoreCOM.WinForm.Forms
{
    partial class AddConnectionForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtConnectionId = new TextBox();
            cmbComPort = new ComboBox();
            btnAdd = new Button();
            btnCancel = new Button();
            cmbBaudRate = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 11);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 0;
            label1.Text = "Connection ID";
            // 
            // txtConnectionId
            // 
            txtConnectionId.Location = new Point(27, 28);
            txtConnectionId.Name = "txtConnectionId";
            txtConnectionId.Size = new Size(350, 23);
            txtConnectionId.TabIndex = 1;
            // 
            // cmbComPort
            // 
            cmbComPort.Cursor = Cursors.Hand;
            cmbComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComPort.FormattingEnabled = true;
            cmbComPort.Location = new Point(27, 73);
            cmbComPort.Name = "cmbComPort";
            cmbComPort.Size = new Size(350, 23);
            cmbComPort.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Location = new Point(301, 163);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnCancel
            // 
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Location = new Point(208, 163);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // cmbBaudRate
            // 
            cmbBaudRate.Cursor = Cursors.Hand;
            cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaudRate.FormattingEnabled = true;
            cmbBaudRate.Location = new Point(27, 118);
            cmbBaudRate.Name = "cmbBaudRate";
            cmbBaudRate.Size = new Size(350, 23);
            cmbBaudRate.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 56);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 6;
            label2.Text = "COM Port";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 101);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 7;
            label3.Text = "Baud Rate";
            // 
            // AddConnectionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 197);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbBaudRate);
            Controls.Add(btnCancel);
            Controls.Add(btnAdd);
            Controls.Add(cmbComPort);
            Controls.Add(txtConnectionId);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddConnectionForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add COM Connection";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtConnectionId;
        private ComboBox cmbComPort;
        private Button btnAdd;
        private Button btnCancel;
        private ComboBox cmbBaudRate;
        private Label label2;
        private Label label3;
    }
}