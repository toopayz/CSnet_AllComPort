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
            connectionListView1 = new CoreCOM.WinForm.Controls.ConnectionListView();
            comPortSettingsView1 = new CoreCOM.WinForm.Controls.ComPortSettingsView();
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
            splitMain.Panel1.Controls.Add(connectionListView1);
            splitMain.Panel1MinSize = 180;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(comPortSettingsView1);
            splitMain.Panel2MinSize = 450;
            splitMain.Size = new Size(799, 528);
            splitMain.SplitterDistance = 220;
            splitMain.TabIndex = 0;
            // 
            // connectionListView1
            // 
            connectionListView1.Dock = DockStyle.Fill;
            connectionListView1.Location = new Point(0, 0);
            connectionListView1.Margin = new Padding(0);
            connectionListView1.Name = "connectionListView1";
            connectionListView1.Size = new Size(218, 526);
            connectionListView1.TabIndex = 0;
            // 
            // comPortSettingsView1
            // 
            comPortSettingsView1.BackColor = SystemColors.Control;
            comPortSettingsView1.Dock = DockStyle.Top;
            comPortSettingsView1.Location = new Point(0, 0);
            comPortSettingsView1.Name = "comPortSettingsView1";
            comPortSettingsView1.Size = new Size(573, 342);
            comPortSettingsView1.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(799, 528);
            Controls.Add(splitMain);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimumSize = new Size(650, 350);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Test for Port COM - Multi COM";
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitMain;
        private Controls.ConnectionListView connectionListView1;
        private Controls.ComPortSettingsView comPortSettingsView1;
    }
}
