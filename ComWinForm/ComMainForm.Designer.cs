namespace ComWinForm
{
    partial class ComMainForm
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
            connectionListView = new ComWinForm.Controls.ConnectionListView();
            dataReceivingView = new ComWinForm.Controls.DataReceivingView();
            dataSendingView = new ComWinForm.Controls.DataSendingView();
            comPortSettingsView = new ComWinForm.Controls.ComPortSettingsView();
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
            splitMain.Panel1MinSize = 210;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(dataReceivingView);
            splitMain.Panel2.Controls.Add(dataSendingView);
            splitMain.Panel2.Controls.Add(comPortSettingsView);
            splitMain.Panel2MinSize = 450;
            splitMain.Size = new Size(743, 376);
            splitMain.SplitterDistance = 210;
            splitMain.TabIndex = 0;
            // 
            // connectionListView
            // 
            connectionListView.Dock = DockStyle.Fill;
            connectionListView.Location = new Point(0, 0);
            connectionListView.Margin = new Padding(0);
            connectionListView.Name = "connectionListView";
            connectionListView.Padding = new Padding(3);
            connectionListView.Size = new Size(208, 374);
            connectionListView.TabIndex = 0;
            connectionListView.SelectionChanged += ConnectionListView_SelectionChanged;
            connectionListView.AddConnectionRequested += ConnectionListView_AddConnectionRequested;
            connectionListView.RemoveConnectionRequested += ConnectionListView_RemoveConnectionRequested;
            // 
            // dataReceivingView
            // 
            dataReceivingView.Dock = DockStyle.Fill;
            dataReceivingView.Location = new Point(0, 198);
            dataReceivingView.Margin = new Padding(0);
            dataReceivingView.Name = "dataReceivingView";
            dataReceivingView.Padding = new Padding(3);
            dataReceivingView.Size = new Size(527, 176);
            dataReceivingView.TabIndex = 2;
            // 
            // dataSendingView
            // 
            dataSendingView.Dock = DockStyle.Top;
            dataSendingView.Location = new Point(0, 90);
            dataSendingView.Margin = new Padding(0);
            dataSendingView.Name = "dataSendingView";
            dataSendingView.Padding = new Padding(3);
            dataSendingView.Size = new Size(527, 108);
            dataSendingView.TabIndex = 1;
            // 
            // comPortSettingsView
            // 
            comPortSettingsView.AutoSize = true;
            comPortSettingsView.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            comPortSettingsView.Dock = DockStyle.Top;
            comPortSettingsView.Location = new Point(0, 0);
            comPortSettingsView.Margin = new Padding(0);
            comPortSettingsView.Name = "comPortSettingsView";
            comPortSettingsView.Size = new Size(527, 90);
            comPortSettingsView.TabIndex = 0;
            comPortSettingsView.ConnectRequested += ComPortSettingsView_ConnectRequested;
            comPortSettingsView.DisconnectRequested += ComPortSettingsView_DisconnectRequested;
            comPortSettingsView.ApplySettingsRequested += ComPortSettingsView_ApplySettingsRequested;
            comPortSettingsView.SizeChanged += ComPortSettingsView_SizeChanged;
            // 
            // ComMainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(743, 376);
            Controls.Add(splitMain);
            MinimumSize = new Size(710, 390);
            Name = "ComMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Test for Port COM - Multi COM";
            FormClosed += ComMainForm_FormClosed;
            Load += ComMainForm_Load;
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            splitMain.Panel2.PerformLayout();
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


