namespace LBMultiDiskLauncher
{
    partial class ConfigForm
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
            ListViewItem listViewItem1 = new ListViewItem("QUASI88");
            ListViewItem listViewItem2 = new ListViewItem("Very long retroarch title");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigForm));
            splitContainer1 = new SplitContainer();
            lbEmulators = new ListView();
            tabExamples = new TabControl();
            tabPage1 = new TabPage();
            txtExample = new TextBox();
            tabPage2 = new TabPage();
            txtTapeExample = new TextBox();
            chkEnabled = new CheckBox();
            btnClose = new Button();
            btnSave = new Button();
            grpSettings = new GroupBox();
            label2 = new Label();
            txtExe = new TextBox();
            groupBox1 = new GroupBox();
            txtPrefix2 = new TextBox();
            label5 = new Label();
            label6 = new Label();
            txtPrefix1 = new TextBox();
            txtCommandLine = new TextBox();
            groupBox2 = new GroupBox();
            txtTapePrefix = new TextBox();
            label4 = new Label();
            label7 = new Label();
            txtTapeExt = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tabExamples.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            grpSettings.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.IsSplitterFixed = true;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(lbEmulators);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tabExamples);
            splitContainer1.Panel2.Controls.Add(chkEnabled);
            splitContainer1.Panel2.Controls.Add(btnClose);
            splitContainer1.Panel2.Controls.Add(btnSave);
            splitContainer1.Panel2.Controls.Add(grpSettings);
            splitContainer1.Panel2.Padding = new Padding(10);
            splitContainer1.Size = new Size(506, 483);
            splitContainer1.SplitterDistance = 145;
            splitContainer1.TabIndex = 0;
            // 
            // lbEmulators
            // 
            lbEmulators.Dock = DockStyle.Fill;
            listViewItem1.StateImageIndex = 0;
            listViewItem2.StateImageIndex = 0;
            lbEmulators.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2 });
            lbEmulators.Location = new Point(0, 0);
            lbEmulators.MultiSelect = false;
            lbEmulators.Name = "lbEmulators";
            lbEmulators.Size = new Size(145, 483);
            lbEmulators.TabIndex = 0;
            lbEmulators.UseCompatibleStateImageBehavior = false;
            lbEmulators.View = View.List;
            lbEmulators.ItemSelectionChanged += lbEmulators_ItemSelectionChanged;
            // 
            // tabExamples
            // 
            tabExamples.Controls.Add(tabPage1);
            tabExamples.Controls.Add(tabPage2);
            tabExamples.Location = new Point(13, 326);
            tabExamples.Name = "tabExamples";
            tabExamples.SelectedIndex = 0;
            tabExamples.Size = new Size(334, 108);
            tabExamples.TabIndex = 22;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(txtExample);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(326, 80);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Disk example";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // txtExample
            // 
            txtExample.Location = new Point(5, 6);
            txtExample.Multiline = true;
            txtExample.Name = "txtExample";
            txtExample.ReadOnly = true;
            txtExample.ScrollBars = ScrollBars.Vertical;
            txtExample.Size = new Size(315, 68);
            txtExample.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(txtTapeExample);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(326, 80);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Tape example";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtTapeExample
            // 
            txtTapeExample.Location = new Point(6, 6);
            txtTapeExample.Multiline = true;
            txtTapeExample.Name = "txtTapeExample";
            txtTapeExample.ReadOnly = true;
            txtTapeExample.ScrollBars = ScrollBars.Vertical;
            txtTapeExample.Size = new Size(315, 68);
            txtTapeExample.TabIndex = 1;
            // 
            // chkEnabled
            // 
            chkEnabled.AutoSize = true;
            chkEnabled.Location = new Point(270, 12);
            chkEnabled.Name = "chkEnabled";
            chkEnabled.Size = new Size(68, 19);
            chkEnabled.TabIndex = 20;
            chkEnabled.Text = "Enabled";
            chkEnabled.UseVisualStyleBackColor = true;
            chkEnabled.CheckedChanged += chkEnabled_CheckedChanged;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(115, 440);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(111, 30);
            btnClose.TabIndex = 19;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnSave
            // 
            btnSave.Enabled = false;
            btnSave.Location = new Point(232, 441);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(111, 30);
            btnSave.TabIndex = 18;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // grpSettings
            // 
            grpSettings.Controls.Add(label2);
            grpSettings.Controls.Add(txtExe);
            grpSettings.Controls.Add(groupBox1);
            grpSettings.Controls.Add(txtCommandLine);
            grpSettings.Controls.Add(groupBox2);
            grpSettings.Controls.Add(label3);
            grpSettings.Enabled = false;
            grpSettings.Location = new Point(13, 27);
            grpSettings.Name = "grpSettings";
            grpSettings.Size = new Size(331, 297);
            grpSettings.TabIndex = 21;
            grpSettings.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 19);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 7;
            label2.Text = "Executable name:";
            // 
            // txtExe
            // 
            txtExe.Location = new Point(9, 35);
            txtExe.Name = "txtExe";
            txtExe.ReadOnly = true;
            txtExe.Size = new Size(316, 23);
            txtExe.TabIndex = 6;
            txtExe.TextChanged += txtExe_TextChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtPrefix2);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtPrefix1);
            groupBox1.Location = new Point(12, 108);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(325, 92);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Per-disk prefixes";
            // 
            // txtPrefix2
            // 
            txtPrefix2.Location = new Point(174, 51);
            txtPrefix2.Name = "txtPrefix2";
            txtPrefix2.Size = new Size(126, 23);
            txtPrefix2.TabIndex = 16;
            txtPrefix2.TextChanged += txtPrefix2_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 30);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 11;
            label5.Text = "Disk prefix 1:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 59);
            label6.Name = "label6";
            label6.Size = new Size(73, 15);
            label6.TabIndex = 15;
            label6.Text = "Disk prefix 2:";
            // 
            // txtPrefix1
            // 
            txtPrefix1.Location = new Point(174, 22);
            txtPrefix1.Name = "txtPrefix1";
            txtPrefix1.Size = new Size(126, 23);
            txtPrefix1.TabIndex = 14;
            txtPrefix1.TextChanged += txtPrefix1_TextChanged;
            // 
            // txtCommandLine
            // 
            txtCommandLine.Location = new Point(9, 79);
            txtCommandLine.Name = "txtCommandLine";
            txtCommandLine.ReadOnly = true;
            txtCommandLine.Size = new Size(316, 23);
            txtCommandLine.TabIndex = 12;
            txtCommandLine.TextChanged += txtCommandLine_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtTapePrefix);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtTapeExt);
            groupBox2.Location = new Point(9, 206);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(325, 87);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tape prefix";
            // 
            // txtTapePrefix
            // 
            txtTapePrefix.Location = new Point(177, 51);
            txtTapePrefix.Name = "txtTapePrefix";
            txtTapePrefix.Size = new Size(126, 23);
            txtTapePrefix.TabIndex = 16;
            txtTapePrefix.TextChanged += txtTapePrefix_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 22);
            label4.Name = "label4";
            label4.Size = new Size(112, 15);
            label4.TabIndex = 11;
            label4.Text = "Tape file extensions:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(17, 51);
            label7.Name = "label7";
            label7.Size = new Size(67, 15);
            label7.TabIndex = 15;
            label7.Text = "Tape prefix:";
            // 
            // txtTapeExt
            // 
            txtTapeExt.Location = new Point(177, 22);
            txtTapeExt.Name = "txtTapeExt";
            txtTapeExt.Size = new Size(126, 23);
            txtTapeExt.TabIndex = 14;
            txtTapeExt.TextChanged += txtTapeExt_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 61);
            label3.Name = "label3";
            label3.Size = new Size(186, 15);
            label3.TabIndex = 13;
            label3.Text = "Global command line parameters:";
            // 
            // ConfigForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(506, 483);
            Controls.Add(splitContainer1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ConfigForm";
            Text = "Multi-Disk Launcher";
            FormClosing += ConfigForm_FormClosing;
            Load += ConfigForm_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tabExamples.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            grpSettings.ResumeLayout(false);
            grpSettings.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TextBox txtExample;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtExe;
        private System.Windows.Forms.GroupBox groupBox1;
        private ListView lbEmulators;
        private Label label3;
        private TextBox txtCommandLine;
        private GroupBox groupBox2;
        private TextBox txtTapePrefix;
        private Label label4;
        private Label label7;
        private TextBox txtTapeExt;
        private TextBox txtPrefix2;
        private Label label5;
        private Label label6;
        private TextBox txtPrefix1;
        private Button btnSave;
        private Button btnClose;
        private GroupBox grpSettings;
        private CheckBox chkEnabled;
        private TabControl tabExamples;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TextBox txtTapeExample;
    }
}