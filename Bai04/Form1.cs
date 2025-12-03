using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Text;
using System.IO;

namespace Bai04
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var fonts = new InstalledFontCollection();
            foreach (var ff in fonts.Families)
            {
                tscbFont.Items.Add(ff.Name);
            }

            int[] sizes = new int[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (var s in sizes)
            {
                tscbSize.Items.Add(s.ToString());
            }

            if (tscbFont.Items.Contains("Tahoma"))
                tscbFont.SelectedItem = "Tahoma";
            else if (tscbFont.Items.Count > 0)
                tscbFont.SelectedIndex = 0;

            var defaultSize = "14";
            if (tscbSize.Items.Contains(defaultSize))
                tscbSize.SelectedItem = defaultSize;
            else if (tscbSize.Items.Count > 0)
                tscbSize.SelectedIndex = 0;

            ApplyCurrentFontToEditor();
        }
        private void ApplyCurrentFontToEditor()
        {
            string family = tscbFont.SelectedItem as string;
            float size = 14f;
            if (tscbSize.SelectedItem != null)
                float.TryParse(tscbSize.SelectedItem.ToString(), out size);

            try
            {
                if (!string.IsNullOrEmpty(family))
                    rtbEditor.Font = new Font(family, size, rtbEditor.Font.Style);
                else
                    rtbEditor.Font = new Font(rtbEditor.Font.FontFamily, size, rtbEditor.Font.Style);
            }
            catch
            {
            }
        }

        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string family = tscbFont.SelectedItem as string;
            if (string.IsNullOrEmpty(family)) return;

            ApplyFontFamilyToSelection(family);
        }

        private void toolStripComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tscbSize.SelectedItem == null) return;
            if (!float.TryParse(tscbSize.SelectedItem.ToString(), out float size)) return;

            ApplyFontSizeToSelection(size);
        }

        private void ApplyFontFamilyToSelection(string family)
        {
            int selStart = rtbEditor.SelectionStart;
            int selLength = rtbEditor.SelectionLength;
            if (selLength == 0)
            {
                try { rtbEditor.Font = new Font(family, rtbEditor.Font.Size, rtbEditor.Font.Style); } catch { }
                return;
            }

            for (int i = 0; i < selLength; i++)
            {
                rtbEditor.Select(selStart + i, 1);
                var f = rtbEditor.SelectionFont ?? rtbEditor.Font;
                try { rtbEditor.SelectionFont = new Font(family, f.Size, f.Style); } catch { }
            }
            rtbEditor.Select(selStart, selLength);
        }

        private void ApplyFontSizeToSelection(float size)
        {
            int selStart = rtbEditor.SelectionStart;
            int selLength = rtbEditor.SelectionLength;
            if (selLength == 0)
            {
                try { rtbEditor.Font = new Font(rtbEditor.Font.FontFamily, size, rtbEditor.Font.Style); } catch { }
                return;
            }

            for (int i = 0; i < selLength; i++)
            {
                rtbEditor.Select(selStart + i, 1);
                var f = rtbEditor.SelectionFont ?? rtbEditor.Font;
                try { rtbEditor.SelectionFont = new Font(f.FontFamily, size, f.Style); } catch { }
            }
            rtbEditor.Select(selStart, selLength);
        }

        private void ToggleSelectionStyle(FontStyle toggleStyle)
        {
            int selStart = rtbEditor.SelectionStart;
            int selLength = rtbEditor.SelectionLength;
            if (selLength == 0)
            {
                var f = rtbEditor.Font;
                var newStyle = f.Style ^ toggleStyle;
                rtbEditor.Font = new Font(f.FontFamily, f.Size, newStyle);
                return;
            }

            for (int i = 0; i < selLength; i++)
            {
                rtbEditor.Select(selStart + i, 1);
                var f = rtbEditor.SelectionFont ?? rtbEditor.Font;
                var newStyle = f.Style ^ toggleStyle;
                try { rtbEditor.SelectionFont = new Font(f.FontFamily, f.Size, newStyle); } catch { }
            }
            rtbEditor.Select(selStart, selLength);
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            ToggleSelectionStyle(FontStyle.Bold);
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            ToggleSelectionStyle(FontStyle.Italic);
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            ToggleSelectionStyle(FontStyle.Underline);
        }

        private void menuNew_Click(object sender, EventArgs e)
        {
            rtbEditor.Clear();
            currentFilePath = null;
            if (tscbFont.Items.Contains("Tahoma"))
                tscbFont.SelectedItem = "Tahoma";
            if (tscbSize.Items.Contains("14"))
                tscbSize.SelectedItem = "14";
            ApplyCurrentFontToEditor();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            menuNew_Click(sender, e);
        }

        private void menuOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Rich Text Format (*.rtf)|*.rtf|Text files (*.txt)|*.txt";
                ofd.Title = "Mở tập tin";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var ext = Path.GetExtension(ofd.FileName).ToLower();
                        if (ext == ".rtf")
                            rtbEditor.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                        else
                            rtbEditor.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);
                        currentFilePath = ofd.FileName;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể mở tập tin: " + ex.Message);
                    }
                }
            }
        }

        private void menuSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Rich Text Format (*.rtf)|*.rtf";
                    sfd.DefaultExt = "rtf";
                    sfd.Title = "Lưu tập tin";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            rtbEditor.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                            currentFilePath = sfd.FileName;
                            MessageBox.Show("Lưu thành công.");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Không thể lưu tập tin: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                try
                {
                    var ext = Path.GetExtension(currentFilePath).ToLower();
                    if (ext == ".rtf")
                        rtbEditor.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    else
                        rtbEditor.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                    MessageBox.Show("Lưu thành công.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể lưu tập tin: " + ex.Message);
                }
            }
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuFormat_Click(object sender, EventArgs e)
        {
            var fontDialog = new FontDialog();

            fontDialog.ShowColor = true;
            fontDialog.ShowEffects = true; 

            fontDialog.Font = rtbEditor.Font;
            fontDialog.Color = rtbEditor.ForeColor;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                rtbEditor.Font = fontDialog.Font;
                rtbEditor.ForeColor = fontDialog.Color;
            }
        }
    }
}