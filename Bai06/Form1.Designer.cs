namespace Bai06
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
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            Copy_btn = new Button();
            Browse_btn2 = new Button();
            Brows_btn1 = new Button();
            txt_desPath = new TextBox();
            txt_sourcePath = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            progressBar1 = new ProgressBar();
            toolTip1 = new ToolTip(components);
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Copy_btn);
            groupBox1.Controls.Add(Browse_btn2);
            groupBox1.Controls.Add(Brows_btn1);
            groupBox1.Controls.Add(txt_desPath);
            groupBox1.Controls.Add(txt_sourcePath);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(50, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(707, 266);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sao chép tập tin";
            // 
            // Copy_btn
            // 
            Copy_btn.Location = new Point(275, 205);
            Copy_btn.Name = "Copy_btn";
            Copy_btn.Size = new Size(142, 27);
            Copy_btn.TabIndex = 3;
            Copy_btn.Text = "Sao chép";
            Copy_btn.UseVisualStyleBackColor = true;
            // 
            // Browse_btn2
            // 
            Browse_btn2.BackColor = SystemColors.ControlLight;
            Browse_btn2.Location = new Point(628, 129);
            Browse_btn2.Name = "Browse_btn2";
            Browse_btn2.Size = new Size(45, 34);
            Browse_btn2.TabIndex = 2;
            Browse_btn2.Text = "...";
            Browse_btn2.TextAlign = ContentAlignment.TopCenter;
            Browse_btn2.UseVisualStyleBackColor = false;
            Browse_btn2.Click += Browse_btn2_Click;
            // 
            // Brows_btn1
            // 
            Brows_btn1.BackColor = SystemColors.ControlLight;
            Brows_btn1.Location = new Point(628, 69);
            Brows_btn1.Name = "Brows_btn1";
            Brows_btn1.Size = new Size(45, 32);
            Brows_btn1.TabIndex = 2;
            Brows_btn1.Text = "...";
            Brows_btn1.UseVisualStyleBackColor = false;
            Brows_btn1.Click += Brows_btn1_Click;
            // 
            // txt_desPath
            // 
            txt_desPath.Location = new Point(305, 130);
            txt_desPath.Name = "txt_desPath";
            txt_desPath.Size = new Size(305, 27);
            txt_desPath.TabIndex = 1;
            // 
            // txt_sourcePath
            // 
            txt_sourcePath.Location = new Point(305, 72);
            txt_sourcePath.Name = "txt_sourcePath";
            txt_sourcePath.Size = new Size(305, 27);
            txt_sourcePath.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 133);
            label2.Name = "label2";
            label2.Size = new Size(174, 20);
            label2.TabIndex = 0;
            label2.Text = "Đường dẫn thư mục dích";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 75);
            label1.Name = "label1";
            label1.Size = new Size(188, 20);
            label1.TabIndex = 0;
            label1.Text = "Đường dẫn thư mục nguồn";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(progressBar1);
            groupBox2.Location = new Point(52, 300);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(704, 118);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tiến trình sao chép";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(70, 50);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(575, 35);
            progressBar1.TabIndex = 0;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 424);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 26);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(115, 20);
            toolStripStatusLabel1.Text = "Đang sao chép: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Sao chép tập tin";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txt_desPath;
        private TextBox txt_sourcePath;
        private Label label2;
        private Label label1;
        private Button Copy_btn;
        private Button Browse_btn2;
        private Button Brows_btn1;
        private GroupBox groupBox2;
        private ProgressBar progressBar1;
        private ToolTip toolTip1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
    }
}
