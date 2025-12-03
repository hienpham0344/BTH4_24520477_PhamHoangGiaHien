namespace Bai05
{
    public partial class Form1 : Form
    {
        private List<studentDto> students = new List<studentDto>();
        public Form1()
        {
            InitializeComponent();

            RefreshGrid(students);
        }
        private void menuItemAddNew_Click(object sender, EventArgs e)
        {
            using (var f = new Form2())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    var prop = f.GetType().GetProperty("Student");
                    if (prop != null)
                    {
                        var s = prop.GetValue(f) as studentDto;
                        if (s != null)
                        {
                            s.No = students.Count + 1;
                            students.Add(s);
                            RefreshGrid(students);
                        }
                    }
                }
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            menuItemAddNew_Click(sender, e);
        }

        private void menuItemExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var text = txt_Search.Text ?? string.Empty;
            var filtered = students.Where(st => st.Name != null && st.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            RefreshGrid(filtered);
        }

        private void RefreshGrid(List<studentDto> list)
        {
            dgv_Students.Rows.Clear();
            foreach (var s in list)
            {
                dgv_Students.Rows.Add(s.No, s.StudentId, s.Name, s.Faculty, s.Average);
            }
        }

    }
}
