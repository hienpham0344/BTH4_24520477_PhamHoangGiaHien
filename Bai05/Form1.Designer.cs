namespace Bai05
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
            chứcNăngToolStripMenuItem = new ToolStripMenuItem();
            thêmMớiToolStripMenuItem = new ToolStripMenuItem();
            thoátToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            toolStrip2 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            txt_Search = new ToolStripTextBox();
            dgv_Students = new DataGridView();
            colNo = new DataGridViewTextBoxColumn();
            colStudentId = new DataGridViewTextBoxColumn();
            colStudentName = new DataGridViewTextBoxColumn();
            colStudentFaculty = new DataGridViewTextBoxColumn();
            colAverageScore = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            toolStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Students).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { chứcNăngToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            chứcNăngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { thêmMớiToolStripMenuItem, thoátToolStripMenuItem });
            chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            chứcNăngToolStripMenuItem.Size = new Size(93, 24);
            chứcNăngToolStripMenuItem.Text = "Chức năng";
            // 
            // thêmMớiToolStripMenuItem
            // 
            thêmMớiToolStripMenuItem.Name = "thêmMớiToolStripMenuItem";
            thêmMớiToolStripMenuItem.Size = new Size(159, 26);
            thêmMớiToolStripMenuItem.Text = "Thêm mới";
            thêmMớiToolStripMenuItem.Click += menuItemAddNew_Click;
            // 
            // thoátToolStripMenuItem
            // 
            thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            thoátToolStripMenuItem.Size = new Size(159, 26);
            thoátToolStripMenuItem.Text = "Thoát";
            thoátToolStripMenuItem.Click += menuItemExit_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.Dock = DockStyle.None;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1 });
            toolStrip1.Location = new Point(9, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(160, 39);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.BackColor = SystemColors.ControlLight;
            toolStripButton1.Font = new Font("Segoe UI", 14F);
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageAlign = ContentAlignment.MiddleLeft;
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(147, 36);
            toolStripButton1.Text = "Thêm mới";
            toolStripButton1.Click += btnAddNew_Click;
            // 
            // toolStrip2
            // 
            toolStrip2.BackColor = SystemColors.ControlLight;
            toolStrip2.Dock = DockStyle.None;
            toolStrip2.ImageScalingSize = new Size(20, 20);
            toolStrip2.Items.AddRange(new ToolStripItem[] { toolStripLabel1, txt_Search });
            toolStrip2.Location = new Point(259, 32);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(538, 35);
            toolStrip2.TabIndex = 2;
            toolStrip2.Text = "toolStrip2";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.BackColor = SystemColors.ControlLight;
            toolStripLabel1.Font = new Font("Segoe UI", 14F);
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(223, 32);
            toolStripLabel1.Text = "Tìm kiếm theo tên: ";
            // 
            // txt_Search
            // 
            txt_Search.Name = "txt_Search";
            txt_Search.Size = new Size(300, 35);
            txt_Search.TextChanged += txtSearch_TextChanged;
            // 
            // dgv_Students
            // 
            dgv_Students.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_Students.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv_Students.ColumnHeadersHeight = 29;
            dgv_Students.Columns.AddRange(new DataGridViewColumn[] { colNo, colStudentId, colStudentName, colStudentFaculty, colAverageScore });
            dgv_Students.Location = new Point(6, 70);
            dgv_Students.Name = "dgv_Students";
            dgv_Students.RowHeadersWidth = 51;
            dgv_Students.Size = new Size(791, 383);
            dgv_Students.TabIndex = 3;
            // 
            // colNo
            // 
            colNo.HeaderText = "STT";
            colNo.MinimumWidth = 6;
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            // 
            // colStudentId
            // 
            colStudentId.HeaderText = "Mã sinh viên";
            colStudentId.MinimumWidth = 6;
            colStudentId.Name = "colStudentId";
            colStudentId.ReadOnly = true;
            // 
            // colStudentName
            // 
            colStudentName.HeaderText = "Tên sinh viên";
            colStudentName.MinimumWidth = 6;
            colStudentName.Name = "colStudentName";
            colStudentName.ReadOnly = true;
            // 
            // colStudentFaculty
            // 
            colStudentFaculty.HeaderText = "Khoa";
            colStudentFaculty.MinimumWidth = 6;
            colStudentFaculty.Name = "colStudentFaculty";
            colStudentFaculty.ReadOnly = true;
            // 
            // colAverageScore
            // 
            colAverageScore.HeaderText = "Điểm trung bình";
            colAverageScore.MinimumWidth = 6;
            colAverageScore.Name = "colAverageScore";
            colAverageScore.ReadOnly = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgv_Students);
            Controls.Add(toolStrip2);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Quản lý sinh viên";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Students).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem chứcNăngToolStripMenuItem;
        private ToolStripMenuItem thêmMớiToolStripMenuItem;
        private ToolStripMenuItem thoátToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStrip toolStrip2;
        private ToolStripLabel toolStripLabel1;
        private ToolStripTextBox txt_Search;
        private DataGridView dgv_Students;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colStudentId;
        private DataGridViewTextBoxColumn colStudentName;
        private DataGridViewTextBoxColumn colStudentFaculty;
        private DataGridViewTextBoxColumn colAverageScore;
    }
}
