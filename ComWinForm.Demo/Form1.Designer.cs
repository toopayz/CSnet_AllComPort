namespace ComWinForm.Demo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            connectionListView = new ComWinForm.Controls.ConnectionListView();
            comPortSettingsView = new ComWinForm.Controls.ComPortSettingsView();
            dataSendingView = new ComWinForm.Controls.DataSendingView();
            dataReceivingView = new ComWinForm.Controls.DataReceivingView();
            SuspendLayout();
            // 
            // connectionListView
            // 
            connectionListView.Location = new Point(12, 3);
            connectionListView.Name = "connectionListView";
            connectionListView.Size = new Size(324, 592);
            connectionListView.TabIndex = 0;
            // 
            // comPortSettingsView
            // 
            comPortSettingsView.Location = new Point(352, 12);
            comPortSettingsView.Name = "comPortSettingsView";
            comPortSettingsView.Size = new Size(620, 190);
            comPortSettingsView.TabIndex = 1;
            // 
            // dataSendingView
            // 
            dataSendingView.Location = new Point(352, 208);
            dataSendingView.Name = "dataSendingView";
            dataSendingView.Size = new Size(578, 111);
            dataSendingView.TabIndex = 2;
            // 
            // dataReceivingView
            // 
            dataReceivingView.Location = new Point(352, 325);
            dataReceivingView.Name = "dataReceivingView";
            dataReceivingView.Size = new Size(573, 264);
            dataReceivingView.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(986, 611);
            Controls.Add(dataReceivingView);
            Controls.Add(dataSendingView);
            Controls.Add(comPortSettingsView);
            Controls.Add(connectionListView);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Controls.ConnectionListView connectionListView;
        private Controls.ComPortSettingsView comPortSettingsView;
        private Controls.DataSendingView dataSendingView;
        private Controls.DataReceivingView dataReceivingView;
    }
}
