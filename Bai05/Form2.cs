using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Bai05
{
    public partial class Form2: Form
    {

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public studentDto Student { get; private set; }
        public Form2()
        {
            InitializeComponent();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            errorProvider1.SetError(txt_Id, "");
            errorProvider1.SetError(txt_Name, "");
            errorProvider1.SetError(cb_Faculty, "");
            errorProvider1.SetError(txt_AvScore, "");

            bool valid = true;

            if (string.IsNullOrWhiteSpace(txt_Id.Text))
            {
                errorProvider1.SetError(txt_Id, "Mã số sinh viên không được để trống");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(txt_Name.Text))
            {
                errorProvider1.SetError(txt_Name, "Tên sinh viên không được để trống");
                valid = false;
            }

            if (cb_Faculty.SelectedIndex < 0 || string.IsNullOrWhiteSpace(cb_Faculty.Text))
            {
                errorProvider1.SetError(cb_Faculty, "Vui lòng chọn Khoa");
                valid = false;
            }

            decimal avg;
            if (!decimal.TryParse(txt_AvScore.Text, out avg))
            {
                errorProvider1.SetError(txt_AvScore, "Điểm TB phải là số");
                valid = false;
            }
            else if (avg < 0m || avg > 10m)
            {
                errorProvider1.SetError(txt_AvScore, "Điểm TB phải nằm trong khoảng 0 - 10");
                valid = false;
            }

            if (!valid)
            {
                return;
            }

            Student = new studentDto
            {
                StudentId = txt_Id.Text.Trim(),
                Name = txt_Name.Text.Trim(),
                Faculty = cb_Faculty.SelectedItem?.ToString() ?? cb_Faculty.Text,
                Average = avg
            };
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
