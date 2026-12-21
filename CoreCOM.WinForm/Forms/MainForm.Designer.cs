namespace CoreCOM.WinForm
{
    partial class MainForm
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
            splitMain = new SplitContainer();
            connectionListView = new CoreCOM.WinForm.Controls.ConnectionListView();
            dataReceivingView = new CoreCOM.WinForm.Controls.DataReceivingView();
            dataSendingView = new CoreCOM.WinForm.Controls.DataSendingView();
            comPortSettingsView = new CoreCOM.WinForm.Controls.ComPortSettingsView();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            SuspendLayout();
            // 
            // splitMain
            // 
            splitMain.BorderStyle = BorderStyle.FixedSingle;
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel1;
            splitMain.Location = new Point(0, 0);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(connectionListView);
            splitMain.Panel1MinSize = 180;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(dataReceivingView);
            splitMain.Panel2.Controls.Add(dataSendingView);
            splitMain.Panel2.Controls.Add(comPortSettingsView);
            splitMain.Panel2MinSize = 450;
            splitMain.Size = new Size(684, 461);
            splitMain.SplitterDistance = 220;
            splitMain.TabIndex = 0;
            // 
            // connectionListView
            // 
            connectionListView.Dock = DockStyle.Fill;
            connectionListView.Location = new Point(0, 0);
            connectionListView.Margin = new Padding(0);
            connectionListView.Name = "connectionListView";
            connectionListView.Size = new Size(218, 459);
            connectionListView.TabIndex = 0;
            connectionListView.SelectionChanged += ConnectionListView_SelectionChanged;
            connectionListView.AddConnectionRequested += ConnectionListView_AddConnectionRequested;
            connectionListView.RemoveConnectionRequested += ConnectionListView_RemoveConnectionRequested;
            // 
            // dataReceivingView
            // 
            dataReceivingView.Dock = DockStyle.Fill;
            dataReceivingView.Location = new Point(0, 288);
            dataReceivingView.Margin = new Padding(0);
            dataReceivingView.Name = "dataReceivingView";
            dataReceivingView.Size = new Size(458, 171);
            dataReceivingView.TabIndex = 2;
            // 
            // dataSendingView
            // 
            dataSendingView.Dock = DockStyle.Top;
            dataSendingView.Location = new Point(0, 180);
            dataSendingView.Margin = new Padding(0);
            dataSendingView.Name = "dataSendingView";
            dataSendingView.Size = new Size(458, 108);
            dataSendingView.TabIndex = 1;
            // 
            // comPortSettingsView
            // 
            comPortSettingsView.Dock = DockStyle.Top;
            comPortSettingsView.Location = new Point(0, 0);
            comPortSettingsView.Margin = new Padding(0);
            comPortSettingsView.Name = "comPortSettingsView";
            comPortSettingsView.Size = new Size(458, 180);
            comPortSettingsView.TabIndex = 0;
            comPortSettingsView.ConnectRequested += ComPortSettingsView_ConnectRequested;
            comPortSettingsView.DisconnectRequested += ComPortSettingsView_DisconnectRequested;
            comPortSettingsView.ApplySettingsRequested += ComPortSettingsView_ApplySettingsRequested;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(684, 461);
            Controls.Add(splitMain);
            MinimumSize = new Size(700, 500);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Test for Port COM - Multi COM";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitMain;
        private Controls.ConnectionListView connectionListView;
        private Controls.ComPortSettingsView comPortSettingsView;
        private Controls.DataSendingView dataSendingView;
        private Controls.DataReceivingView dataReceivingView;
    }
}
