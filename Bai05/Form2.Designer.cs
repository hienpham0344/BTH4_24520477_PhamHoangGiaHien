namespace Bai05
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txt_Name = new TextBox();
            txt_Id = new TextBox();
            txt_AvScore = new TextBox();
            cb_Faculty = new ComboBox();
            Add_btn = new Button();
            Exit_btn = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(60, 67);
            label1.Name = "label1";
            label1.Size = new Size(182, 32);
            label1.TabIndex = 0;
            label1.Text = "Mã số sinh viên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(60, 139);
            label2.Name = "label2";
            label2.Size = new Size(155, 32);
            label2.TabIndex = 0;
            label2.Text = "Tên sinh viên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(60, 204);
            label3.Name = "label3";
            label3.Size = new Size(68, 32);
            label3.TabIndex = 0;
            label3.Text = "Khoa";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(60, 271);
            label4.Name = "label4";
            label4.Size = new Size(191, 32);
            label4.TabIndex = 0;
            label4.Text = "Điểm trung bình";
            // 
            // txt_Name
            // 
            txt_Name.Location = new Point(338, 144);
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(424, 27);
            txt_Name.TabIndex = 1;
            // 
            // txt_Id
            // 
            txt_Id.Location = new Point(338, 73);
            txt_Id.Name = "txt_Id";
            txt_Id.Size = new Size(249, 27);
            txt_Id.TabIndex = 1;
            // 
            // txt_AvScore
            // 
            txt_AvScore.Location = new Point(338, 276);
            txt_AvScore.Name = "txt_AvScore";
            txt_AvScore.Size = new Size(94, 27);
            txt_AvScore.TabIndex = 1;
            // 
            // cb_Faculty
            // 
            cb_Faculty.FormattingEnabled = true;
            cb_Faculty.Items.AddRange(new object[] { "Công nghệ phần mềm", "Kỹ thuật máy tính", "Hệ thống thông tin", "Trí tuệ nhân tạo", "An toàn thông tin", "Mạng máy tính & truyền thông", "Truyền thông đa phương tiện" });
            cb_Faculty.Location = new Point(337, 208);
            cb_Faculty.Name = "cb_Faculty";
            cb_Faculty.Size = new Size(425, 28);
            cb_Faculty.TabIndex = 2;
            // 
            // Add_btn
            // 
            Add_btn.BackColor = Color.FromArgb(192, 255, 192);
            Add_btn.Location = new Point(513, 365);
            Add_btn.Name = "Add_btn";
            Add_btn.Size = new Size(105, 39);
            Add_btn.TabIndex = 3;
            Add_btn.Text = "Thêm mới";
            Add_btn.UseVisualStyleBackColor = false;
            Add_btn.Click += btnAdd_Click;
            // 
            // Exit_btn
            // 
            Exit_btn.BackColor = Color.FromArgb(255, 192, 128);
            Exit_btn.Location = new Point(633, 365);
            Exit_btn.Name = "Exit_btn";
            Exit_btn.Size = new Size(105, 39);
            Exit_btn.TabIndex = 3;
            Exit_btn.Text = "Thoát";
            Exit_btn.UseVisualStyleBackColor = false;
            Exit_btn.Click += btnClose_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Exit_btn);
            Controls.Add(Add_btn);
            Controls.Add(cb_Faculty);
            Controls.Add(txt_Id);
            Controls.Add(txt_AvScore);
            Controls.Add(txt_Name);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txt_Name;
        private TextBox txt_Id;
        private TextBox txt_AvScore;
        private ComboBox cb_Faculty;
        private Button Add_btn;
        private Button Exit_btn;
        private ErrorProvider errorProvider1;
    }
}