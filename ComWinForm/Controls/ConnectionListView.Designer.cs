namespace ComWinForm.Controls
{
    partial class ConnectionListView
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
            grpConnections = new GroupBox();
            btnRemoveConnection = new Button();
            btnAddConnection = new Button();
            lstConnections = new ListBox();
            grpConnections.SuspendLayout();
            SuspendLayout();
            // 
            // grpConnections
            // 
            grpConnections.Controls.Add(btnRemoveConnection);
            grpConnections.Controls.Add(btnAddConnection);
            grpConnections.Controls.Add(lstConnections);
            grpConnections.Dock = DockStyle.Fill;
            grpConnections.Location = new Point(3, 3);
            grpConnections.Name = "grpConnections";
            grpConnections.Padding = new Padding(8);
            grpConnections.Size = new Size(318, 586);
            grpConnections.TabIndex = 1;
            grpConnections.TabStop = false;
            grpConnections.Text = " COM Port List ";
            // 
            // btnRemoveConnection
            // 
            btnRemoveConnection.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRemoveConnection.Cursor = Cursors.Hand;
            btnRemoveConnection.Location = new Point(217, 548);
            btnRemoveConnection.Name = "btnRemoveConnection";
            btnRemoveConnection.Size = new Size(85, 30);
            btnRemoveConnection.TabIndex = 2;
            btnRemoveConnection.Text = "- Remove";
            btnRemoveConnection.UseVisualStyleBackColor = true;
            // 
            // btnAddConnection
            // 
            btnAddConnection.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddConnection.Cursor = Cursors.Hand;
            btnAddConnection.Location = new Point(17, 548);
            btnAddConnection.Name = "btnAddConnection";
            btnAddConnection.Size = new Size(85, 30);
            btnAddConnection.TabIndex = 1;
            btnAddConnection.Text = "+ Add";
            btnAddConnection.UseVisualStyleBackColor = true;
            // 
            // lstConnections
            // 
            lstConnections.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstConnections.BorderStyle = BorderStyle.FixedSingle;
            lstConnections.Cursor = Cursors.Hand;
            lstConnections.FormattingEnabled = true;
            lstConnections.IntegralHeight = false;
            lstConnections.Location = new Point(9, 20);
            lstConnections.Name = "lstConnections";
            lstConnections.Size = new Size(299, 520);
            lstConnections.TabIndex = 0;
            // 
            // ConnectionListView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpConnections);
            Name = "ConnectionListView";
            Padding = new Padding(3);
            Size = new Size(324, 592);
            grpConnections.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpConnections;
        private Button btnRemoveConnection;
        private Button btnAddConnection;
        private ListBox lstConnections;
    }
}


