namespace Bai04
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            menuFile = new ToolStripMenuItem();
            menuNew = new ToolStripMenuItem();
            menuOpen = new ToolStripMenuItem();
            menuSave = new ToolStripMenuItem();
            menuExit = new ToolStripMenuItem();
            menuFormat = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            tsbNew = new ToolStripButton();
            tsbSave = new ToolStripButton();
            tscbFont = new ToolStripComboBox();
            tscbSize = new ToolStripComboBox();
            tsbBold = new ToolStripButton();
            tsbItalic = new ToolStripButton();
            tsbUnderline = new ToolStripButton();
            rtbEditor = new RichTextBox();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuFile, menuFormat });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuFile
            // 
            menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuNew, menuOpen, menuSave, menuExit });
            menuFile.Name = "menuFile";
            menuFile.ShortcutKeyDisplayString = "";
            menuFile.Size = new Size(85, 24);
            menuFile.Text = "Hệ thống";
            // 
            // menuNew
            // 
            menuNew.ImageTransparentColor = Color.White;
            menuNew.Name = "menuNew";
            menuNew.ShortcutKeyDisplayString = "Ctrl+N";
            menuNew.Size = new Size(285, 26);
            menuNew.Text = "Tạo văn bản mới ";
            menuNew.Click += menuOpen_Click;
            // 
            // menuOpen
            // 
            menuOpen.Name = "menuOpen";
            menuOpen.Size = new Size(285, 26);
            menuOpen.Text = "Mở tập tin";
            menuOpen.Click += menuOpen_Click;
            // 
            // menuSave
            // 
            menuSave.Name = "menuSave";
            menuSave.ShortcutKeyDisplayString = "Ctrl+S";
            menuSave.Size = new Size(285, 26);
            menuSave.Text = "Lưu nội dung văn bản";
            menuSave.Click += menuSave_Click;
            // 
            // menuExit
            // 
            menuExit.Name = "menuExit";
            menuExit.Size = new Size(285, 26);
            menuExit.Text = "Thoát";
            menuExit.Click += menuExit_Click;
            // 
            // menuFormat
            // 
            menuFormat.Name = "menuFormat";
            menuFormat.Size = new Size(96, 24);
            menuFormat.Text = " Định dạng";
            menuFormat.Click += menuFormat_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbNew, tsbSave, tscbFont, tscbSize, tsbBold, tsbItalic, tsbUnderline });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 28);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbNew
            // 
            tsbNew.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbNew.Image = (Image)resources.GetObject("tsbNew.Image");
            tsbNew.ImageTransparentColor = Color.Magenta;
            tsbNew.Name = "tsbNew";
            tsbNew.Size = new Size(29, 25);
            tsbNew.Text = "toolStripButton1";
            tsbNew.Click += toolStripButton1_Click;
            // 
            // tsbSave
            // 
            tsbSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbSave.Image = (Image)resources.GetObject("tsbSave.Image");
            tsbSave.ImageTransparentColor = Color.Magenta;
            tsbSave.Name = "tsbSave";
            tsbSave.Size = new Size(29, 25);
            tsbSave.Text = "toolStripButton1";
            tsbSave.Click += menuSave_Click;
            // 
            // tscbFont
            // 
            tscbFont.Name = "tscbFont";
            tscbFont.Size = new Size(121, 28);
            tscbFont.Click += toolStripComboBox1_SelectedIndexChanged;
            // 
            // tscbSize
            // 
            tscbSize.Name = "tscbSize";
            tscbSize.Size = new Size(121, 28);
            tscbSize.Click += toolStripComboBox2_SelectedIndexChanged;
            // 
            // tsbBold
            // 
            tsbBold.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbBold.Image = (Image)resources.GetObject("tsbBold.Image");
            tsbBold.ImageTransparentColor = Color.Magenta;
            tsbBold.Name = "tsbBold";
            tsbBold.Size = new Size(29, 25);
            tsbBold.Text = "toolStripButton1";
            tsbBold.Click += toolStripButton3_Click;
            // 
            // tsbItalic
            // 
            tsbItalic.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbItalic.Image = (Image)resources.GetObject("tsbItalic.Image");
            tsbItalic.ImageTransparentColor = Color.Magenta;
            tsbItalic.Name = "tsbItalic";
            tsbItalic.Size = new Size(29, 25);
            tsbItalic.Text = "toolStripButton1";
            tsbItalic.Click += toolStripButton4_Click;
            // 
            // tsbUnderline
            // 
            tsbUnderline.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbUnderline.Image = (Image)resources.GetObject("tsbUnderline.Image");
            tsbUnderline.ImageTransparentColor = Color.Magenta;
            tsbUnderline.Name = "tsbUnderline";
            tsbUnderline.Size = new Size(29, 25);
            tsbUnderline.Text = "toolStripButton1";
            tsbUnderline.Click += toolStripButton5_Click;
            // 
            // rtbEditor
            // 
            rtbEditor.Location = new Point(1, 60);
            rtbEditor.Name = "rtbEditor";
            rtbEditor.Size = new Size(801, 391);
            rtbEditor.TabIndex = 2;
            rtbEditor.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rtbEditor);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuFile;
        private ToolStripMenuItem menuNew;
        private ToolStripMenuItem menuOpen;
        private ToolStripMenuItem menuSave;
        private ToolStripMenuItem menuExit;
        private ToolStripMenuItem menuFormat;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbNew;
        private ToolStripButton tsbSave;
        private ToolStripComboBox tscbFont;
        private ToolStripComboBox tscbSize;
        private ToolStripButton tsbBold;
        private ToolStripButton tsbItalic;
        private ToolStripButton tsbUnderline;
        private RichTextBox rtbEditor;
    }
}
