namespace Bai06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Copy_btn.Click += async (s, e) => await Copy_btn_Click(s, e);

            this.statusStrip1.ShowItemToolTips = true;
        }



        private void Brows_btn1_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn tập tin nguồn";
                ofd.Filter = "All files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txt_sourcePath.Text = ofd.FileName;
                }
            }
        }

        private void Browse_btn2_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Chọn thư mục đích";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txt_desPath.Text = fbd.SelectedPath;
                }
            }
        }

        private async Task Copy_btn_Click(object sender, EventArgs e)
        {
            var sourcePath = txt_sourcePath.Text.Trim();
            var destFolder = txt_desPath.Text.Trim();

            if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
            {
                MessageBox.Show("Vui lòng chọn tập tin nguồn hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(destFolder) || !Directory.Exists(destFolder))
            {
                MessageBox.Show("Vui lòng chọn thư mục đích hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var destFilePath = Path.Combine(destFolder, Path.GetFileName(sourcePath));

            SetUiEnabled(false);

            progressBar1.Value = 0;
            toolStripStatusLabel1.Text = "Đang sao chép: 0%";

            toolStripStatusLabel1.ToolTipText = sourcePath;

            try
            {
                double fileSizeMB = 0.0;
                try
                {
                    var fi = new FileInfo(sourcePath);
                    fileSizeMB = fi.Length / (1024.0 * 1024.0);
                }
                catch { }

                var tooltipText = $"Nguồn: {sourcePath}\nĐích: {destFilePath}\nKích thước: {fileSizeMB:F2} MB";
                var tooltipX = statusStrip1.Left + toolStripStatusLabel1.Bounds.Left;
                var tooltipY = statusStrip1.Top - 60;
                toolTip1.Show(tooltipText, this, new Point(tooltipX, tooltipY), 30000);
            }
            catch { }

            try
            {
                await CopyFileWithProgressAsync(sourcePath, destFilePath, new Progress<long>(bytesCopied =>
                {
                    try
                    {
                        var total = new FileInfo(sourcePath).Length;
                        if (total == 0) return;
                        var percent = (int)(bytesCopied * 100 / total);
                        if (percent < 0) percent = 0;
                        if (percent > 100) percent = 100;

                        var fileName = Path.GetFileName(sourcePath);
                        progressBar1.Value = percent;
                        toolStripStatusLabel1.Text = $"Đang sao chép: {fileName} - {percent}%";
                        toolStripStatusLabel1.ToolTipText = sourcePath;
                    }
                    catch { }
                }));

                progressBar1.Value = 100;
                try { toolTip1.Hide(this); } catch { }
                MessageBox.Show("Sao chép hoàn tất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                toolTip1.Hide(this);
                MessageBox.Show($"Lỗi khi sao chép: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                toolStripStatusLabel1.Text = "Lỗi";
            }
            finally
            {
                SetUiEnabled(true);
            }
        }

        private void SetUiEnabled(bool enabled)
        {
            Brows_btn1.Enabled = enabled;
            Browse_btn2.Enabled = enabled;
            Copy_btn.Enabled = enabled;
            txt_sourcePath.Enabled = enabled;
            txt_desPath.Enabled = enabled;
        }

        private async Task CopyFileWithProgressAsync(string sourceFile, string destFile, IProgress<long> progress = null, int bufferSize = 81920, CancellationToken cancellationToken = default)
        {
            using (var sourceStream = new FileStream(sourceFile, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize, useAsync: true))
            using (var destStream = new FileStream(destFile, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize, useAsync: true))
            {
                var buffer = new byte[bufferSize];
                long totalRead = 0;
                int read;
                while ((read = await sourceStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken).ConfigureAwait(false)) > 0)
                {
                    await destStream.WriteAsync(buffer, 0, read, cancellationToken).ConfigureAwait(false);
                    totalRead += read;
                    progress?.Report(totalRead);
                }
            }
        }
    }
}
